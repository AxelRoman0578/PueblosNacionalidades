using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Player;
using UnityEngine;
using UnityEngine.Rendering;
using Vuforia;

public static class ValidateUnity6Migration
{
    [MenuItem("Tools/Pueblos y Nacionalidades/Validar migración Unity 6")]
    public static void Validate()
    {
        var errors = new List<string>();
        var warnings = new List<string>();
        string[] expected = { "SC", "Start", "main", "Home", "ImageReco", "SurfaceReco", "User_panel" };
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
        if (!scenes.Select(s => Path.GetFileNameWithoutExtension(s.path)).SequenceEqual(expected))
            errors.Add("La lista de escenas no coincide con los índices de navegación.");
        if (PlayerSettings.GetGraphicsAPIs(BuildTarget.Android).Any(api => api != GraphicsDeviceType.OpenGLES3))
            errors.Add("Android debe usar OpenGL ES 3 para Vuforia.");
        var previousSetup = EditorSceneManager.GetSceneManagerSetup();
        try
        {
        foreach (var scene in scenes)
        {
            var existing = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(scene.path);
            bool alreadyLoaded = existing.IsValid() && existing.isLoaded;
            var opened = alreadyLoaded ? existing : EditorSceneManager.OpenScene(scene.path, OpenSceneMode.Additive);
            foreach (var root in opened.GetRootGameObjects())
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            {
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(transform.gameObject) > 0)
                    errors.Add(scene.path + ": scripts faltantes en " + transform.name + " [" +
                        GlobalObjectId.GetGlobalObjectIdSlow(transform.gameObject) + "] " +
                        string.Join(", ", transform.GetComponents<Component>().Select((c, i) => i + ":" + (c ? c.GetType().FullName : "MISSING"))));
                var observers = transform.GetComponents<ObserverBehaviour>();
                if (observers.Length > 1)
                    errors.Add(scene.path + ": observadores de Vuforia duplicados en " + transform.name);
                foreach (var component in transform.GetComponents<MonoBehaviour>())
                {
                    if (!component) continue;
                    var serialized = new SerializedObject(component);
                    var property = serialized.GetIterator();
                    while (property.Next(true))
                    {
                        if (property.name != "m_MethodName" || string.IsNullOrEmpty(property.stringValue)) continue;
                        var parent = property.propertyPath.Substring(0, property.propertyPath.LastIndexOf('.'));
                        var target = serialized.FindProperty(parent + ".m_Target");
                        if (target == null) continue;
                        if (!target.objectReferenceValue)
                            errors.Add(scene.path + ": evento sin destino: " + property.stringValue);
                        else if (!target.objectReferenceValue.GetType().GetMethods(System.Reflection.BindingFlags.Instance |
                            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
                            .Any(method => method.Name == property.stringValue))
                            errors.Add(scene.path + ": método de evento inexistente: " + property.stringValue);
                    }
                }
            }
            if (!alreadyLoaded) EditorSceneManager.CloseScene(opened, true);
        }
        }
        finally
        {
            if (Application.isBatchMode && !previousSetup.Any(s => !string.IsNullOrEmpty(s.path)))
                EditorSceneManager.OpenScene("Assets/Scenes/SC.unity", OpenSceneMode.Single);
            else
                EditorSceneManager.RestoreSceneManagerSetup(previousSetup);
        }
        var package = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages()
            .FirstOrDefault(p => p.name == "com.ptc.vuforia.engine");
        if (package == null) errors.Add("Vuforia no está instalado.");
        else if (new Version(package.version) < new Version(11, 2, 4))
            warnings.Add("Vuforia " + package.version + " es anterior al soporte oficial de Unity 6. Instala 11.4.4.");
        Directory.CreateDirectory("Logs");
        File.WriteAllLines("Logs/Migration-Validation.txt", new[]
        {
            "Unity: " + Application.unityVersion,
            "Vuforia: " + package?.version,
            "Escenas revisadas: " + scenes.Length,
            "Errores: " + errors.Count,
            "Advertencias: " + warnings.Count
        }.Concat(errors.Select(e => "ERROR: " + e)).Concat(warnings.Select(w => "AVISO: " + w)));
        foreach (var error in errors) Debug.LogError(error);
        foreach (var warning in warnings) Debug.LogWarning(warning);
        Debug.Log("Validación de migración: " + errors.Count + " errores; " + warnings.Count + " advertencias.");
        if (Application.isBatchMode) EditorApplication.Exit(errors.Count == 0 ? 0 : 1);
    }

    [MenuItem("Tools/Pueblos y Nacionalidades/Resolver dependencias Android")]
    public static void ResolveAndroid()
    {
        GooglePlayServices.PlayServicesResolver.ResolveSync(true);
        Debug.Log("Resolución de dependencias Android terminada.");
    }

    [MenuItem("Tools/Pueblos y Nacionalidades/Compilar scripts Android")]
    public static void CompileAndroidScripts()
    {
        Directory.CreateDirectory("Logs/AndroidScripts");
        var result = PlayerBuildInterface.CompilePlayerScripts(new ScriptCompilationSettings
        {
            target = BuildTarget.Android,
            group = BuildTargetGroup.Android,
            options = ScriptCompilationOptions.None
        }, "Logs/AndroidScripts");
        if (result.assemblies == null || result.assemblies.Count == 0)
            throw new InvalidOperationException("La compilación de scripts Android no generó ensamblados.");
        File.WriteAllText("Logs/Migration-AndroidScripts.txt", "Compilación Android correcta: " + result.assemblies.Count + " ensamblados.");
        Debug.Log("Compilación de scripts Android correcta.");
    }
}
