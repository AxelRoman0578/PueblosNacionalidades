using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class ApplyPhotoMenuChanges
{
    [MenuItem("Tools/Pueblos y Nacionalidades/Aplicar menú y controles de foto")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Detén Play antes de actualizar las escenas.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var setup = EditorSceneManager.GetSceneManagerSetup();
        int removed = 0;
        foreach (var sceneName in new[] { "ImageReco", "SurfaceReco" })
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/" + sceneName + ".unity", OpenSceneMode.Single);
            var menus = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<ToggleSubmenus>(true)).ToArray();
            foreach (var menu in menus)
            {
                if (!menu || !menu.submenus) continue;
                var buttons = menu.submenus.GetComponentsInChildren<Button>(true);
                bool navigationMenu = buttons.Any(b => Enumerable.Range(0, b.onClick.GetPersistentEventCount())
                    .Any(i => b.onClick.GetPersistentMethodName(i) == "Go_Perfil" || b.onClick.GetPersistentMethodName(i) == "LogOut"));
                if (!navigationMenu) continue;
                var container = menu.submenus;
                UnityEngine.Object.DestroyImmediate(menu.gameObject);
                if (container) UnityEngine.Object.DestroyImmediate(container);
                removed++;
            }
            if (!scene.GetRootGameObjects().Any(r => r.GetComponent<ArPhotoController>()))
                new GameObject("AR Photo Controls", typeof(ArPhotoController));
            // Reserve the bottom strip for the shutter without covering the marker guide.
            foreach (var root in scene.GetRootGameObjects())
            foreach (var rect in root.GetComponentsInChildren<RectTransform>(true))
                if (string.Equals(rect.name, "ContenedorEnfoqueMarcador", StringComparison.OrdinalIgnoreCase))
                    rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, 290);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar " + sceneName);
        }
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/PhotoMenuMigration.txt", "Menús de navegación eliminados: " + removed + ". Foto, selfie y regreso conectados en ImageReco y SurfaceReco.");
        if (!Application.isBatchMode && setup.Any(s => !string.IsNullOrEmpty(s.path))) EditorSceneManager.RestoreSceneManagerSetup(setup);
        else EditorSceneManager.OpenScene("Assets/Scenes/ImageReco.unity");
    }
}
