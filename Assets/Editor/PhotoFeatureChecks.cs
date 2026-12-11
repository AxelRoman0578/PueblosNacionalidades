using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Vuforia;

[InitializeOnLoad]
public static class PhotoFeatureChecks
{
    const string Key = "Pueblos.PhotoTest.";
    static double phaseStart;
    static PhotoFeatureChecks()
    {
        EditorApplication.update += Tick;
        Application.logMessageReceived += OnLog;
    }

    static void OnLog(string message, string stack, LogType type)
    {
        if (SessionState.GetBool(Key + "running", false) &&
            (type == LogType.Error || type == LogType.Exception || type == LogType.Assert ||
             message.Contains("referenced script on this Behaviour")))
            End("FAIL: error durante la prueba: " + message + "\n" + stack);
    }

    public static void ApplyAndVerify()
    {
        ApplyPhotoMenuChanges.Run();
        VerifyScenes();
        ValidateUnity6Migration.CompileAndroidScripts();
    }

    [MenuItem("Tools/Pueblos y Nacionalidades/Verificar escenas de foto")]
    public static void VerifyScenes()
    {
        foreach (string name in new[] { "ImageReco", "SurfaceReco" })
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/" + name + ".unity");
            try
            {
                var roots = scene.GetRootGameObjects();
                if (roots.SelectMany(r => r.GetComponentsInChildren<ArPhotoController>(true)).Count() != 1)
                    throw new InvalidOperationException(name + ": debe existir un controlador de foto.");
                foreach (var button in roots.SelectMany(r => r.GetComponentsInChildren<Button>(true)))
                    for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
                        if (new[] { "Go_Perfil", "Go_Home", "LogOut" }.Contains(button.onClick.GetPersistentMethodName(i)))
                            throw new InvalidOperationException(name + ": conserva un botón de navegación anterior.");
                foreach (var root in roots)
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0)
                        throw new InvalidOperationException(name + ": script faltante en " + t.name);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
        var indicator = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SurfaceRecognition/MyPlaneIndicator.prefab");
        if (!indicator || indicator.GetComponentsInChildren<Transform>(true)
            .Any(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0))
            throw new InvalidOperationException("El indicador de suelo contiene un script faltante.");
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/PhotoScenes-Check.txt", "PASS: ImageReco y SurfaceReco tienen foto/selfie y ya no contienen los tres botones de navegación anteriores.");
    }

    [MenuItem("Tools/Pueblos y Nacionalidades/Probar foto y selfie en Play")]
    public static void RunPlayTest() => StartPlayTest("ImageReco");

    [MenuItem("Tools/Pueblos y Nacionalidades/Probar foto y selfie en superficies")]
    public static void RunSurfaceTest() => StartPlayTest("SurfaceReco");

    static void StartPlayTest(string sceneName)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/Scenes/" + sceneName + ".unity");
        EditorSceneManager.playModeStartScene = null;
        SessionState.SetString(Key + "scene", sceneName);
        SessionState.SetBool(Key + "running", true);
        SessionState.SetInt(Key + "phase", 0);
        SessionState.SetString(Key + "first", "");
        SessionState.SetString(Key + "second", "");
        phaseStart = 0;
        EditorApplication.isPlaying = true;
    }

    static void Next(int phase) { SessionState.SetInt(Key + "phase", phase); phaseStart = EditorApplication.timeSinceStartup; }
    static void Tick()
    {
        if (!SessionState.GetBool(Key + "running", false) || !EditorApplication.isPlaying) return;
        if (phaseStart == 0) phaseStart = EditorApplication.timeSinceStartup;
        if (EditorApplication.timeSinceStartup - phaseStart > 50) { End("FAIL: se agotó el tiempo de la fase " + SessionState.GetInt(Key + "phase", 0)); return; }
        var controller = UnityEngine.Object.FindFirstObjectByType<ArPhotoController>();
        if (!controller) return;
        int phase = SessionState.GetInt(Key + "phase", 0);
        try
        {
            if (phase == 0 && VuforiaApplication.Instance.IsRunning && EditorApplication.timeSinceStartup - phaseStart > 5)
            {
                foreach (var icon in UnityEngine.Object.FindObjectsByType<ArPhotoIcon>(FindObjectsSortMode.None))
                    if (!icon.GetComponent<CanvasRenderer>()) throw new Exception("Un icono no tiene CanvasRenderer.");
                // A fixture selects an existing model without pretending to test physical marker recognition.
                var actor = Resources.FindObjectsOfTypeAll<Animator>()
                    .First(a => a.gameObject.scene == SceneManager.GetActiveScene() &&
                        a.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length > 0);
                typeof(ArPhotoController).GetField("lastCharacter", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(controller, actor.transform);
                controller.CapturePhoto(); Next(1);
            }
            else if (phase == 1 && !string.IsNullOrEmpty(controller.LastPhotoPath))
            {
                if (!File.Exists(controller.LastPhotoPath)) throw new IOException("No se guardó la foto AR.");
                SessionState.SetString(Key + "first", controller.LastPhotoPath);
                controller.ClosePreview(); controller.ToggleSelfie(); Next(2);
            }
            else if (phase == 2 && controller.IsSelfie && !controller.IsBusy && EditorApplication.timeSinceStartup - phaseStart > 5)
            {
                if (controller.SnapshotMeshCount == 0) throw new Exception("La selfie no tiene mallas de personaje.");
                SessionState.SetInt(Key + "meshes", controller.SnapshotMeshCount);
                controller.CapturePhoto(); Next(3);
            }
            else if (phase == 3 && !string.IsNullOrEmpty(controller.LastPhotoPath) && controller.LastPhotoPath != SessionState.GetString(Key + "first", ""))
            {
                if (!File.Exists(controller.LastPhotoPath)) throw new IOException("No se guardó la selfie.");
                SessionState.SetString(Key + "second", controller.LastPhotoPath);
                controller.ClosePreview(); controller.ToggleSelfie(); Next(4);
            }
            else if (phase == 4 && !controller.IsSelfie && VuforiaApplication.Instance.IsRunning && EditorApplication.timeSinceStartup - phaseStart > 5)
            {
                End("PASS: foto AR guardada, selfie con personaje guardada y cámara AR restaurada después de la selfie.\n" +
                    "Mallas del personaje: " + SessionState.GetInt(Key + "meshes", 0) + "\n" +
                    "Foto AR: " + SessionState.GetString(Key + "first", "") + "\nSelfie: " + SessionState.GetString(Key + "second", "") +
                    "\nSe utilizó un personaje de prueba; no se probó el reconocimiento físico del libro ni la galería Android.");
            }
        }
        catch (Exception e) { End("FAIL: " + e); }
    }
    static void End(string result)
    {
        SessionState.SetBool(Key + "running", false);
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/PhotoPlayMode-" + SessionState.GetString(Key + "scene", "ImageReco") + ".txt", result);
        if (result.StartsWith("PASS")) Debug.Log(result); else Debug.LogError(result);
    }
}
