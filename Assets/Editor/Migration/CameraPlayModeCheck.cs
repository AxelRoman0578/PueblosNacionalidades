using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CameraPlayModeCheck
{
    const string RunningKey = "Pueblos.CameraCheck.Running";
    const string StartKey = "Pueblos.CameraCheck.Start";
    const string FramesKey = "Pueblos.CameraCheck.Frames";
    static CameraPlayModeCheck() { EditorApplication.update += Check; }

    [MenuItem("Tools/Pueblos y Nacionalidades/Abrir reconocimiento de imágenes")]
    public static void OpenRecognition()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/Scenes/ImageReco.unity", OpenSceneMode.Single);
        EditorSceneManager.playModeStartScene = null;
    }

    [MenuItem("Tools/Pueblos y Nacionalidades/Abrir inicio de la aplicación")]
    public static void OpenStart()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/Scenes/SC.unity", OpenSceneMode.Single);
        EditorSceneManager.playModeStartScene = null;
    }

    [MenuItem("Tools/Pueblos y Nacionalidades/Comprobar cámara en Play (40 segundos)")]
    public static void Run()
    {
        OpenRecognition();
        if (SceneManager.GetActiveScene().name != "ImageReco") return;
        SessionState.SetBool(RunningKey, true);
        SessionState.SetFloat(StartKey, -1);
        SessionState.SetInt(FramesKey, 0);
        EditorApplication.isPlaying = true;
    }

    static void Check()
    {
        if (!SessionState.GetBool(RunningKey, false) || !EditorApplication.isPlaying) return;
        float start = SessionState.GetFloat(StartKey, -1);
        if (start < 0)
        {
            start = (float)EditorApplication.timeSinceStartup;
            SessionState.SetFloat(StartKey, start);
        }
        var webcams = Resources.FindObjectsOfTypeAll<WebCamTexture>();
        if (webcams.Any(w => w.isPlaying && w.didUpdateThisFrame && w.width > 16))
            SessionState.SetInt(FramesKey, SessionState.GetInt(FramesKey, 0) + 1);
        float elapsed = (float)EditorApplication.timeSinceStartup - start;
        if (elapsed < 40) return;
        bool live = webcams.Any(w => w.isPlaying && w.width > 16);
        int frames = SessionState.GetInt(FramesKey, 0);
        Directory.CreateDirectory("Logs");
        File.WriteAllLines("Logs/Camera-PlayMode-Check.txt", new[]
        {
            "Scene: " + SceneManager.GetActiveScene().name,
            "Elapsed seconds: " + elapsed.ToString("F1", System.Globalization.CultureInfo.InvariantCulture),
            "Camera still playing: " + live,
            "Editor updates with camera frames: " + frames,
            "Active scene cameras: " + Camera.allCamerasCount,
            "Result: " + (live && frames > 20 ? "PASS" : "FAIL")
        });
        SessionState.SetBool(RunningKey, false);
        Debug.Log("Camera check finished. Camera still running: " + live + "; updates with frames: " + frames);
    }
}
