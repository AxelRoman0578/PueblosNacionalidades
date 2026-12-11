#if UNITY_EDITOR_WIN
using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

// Vuforia 10.25 requests "UnityDriver.dll" by basename in Windows Play Mode.
// Unity 6 can defer loading this plugin, leaving the native engine unable to
// resolve it. Load the installed package's DLL before starting Play Mode.
[InitializeOnLoad]
public static class VuforiaWindowsWebcamCompatibility
{
    [DllImport("kernel32", CharSet = CharSet.Unicode)]
    static extern IntPtr GetModuleHandle(string name);

    [DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr LoadLibrary(string path);

    static VuforiaWindowsWebcamCompatibility()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.ExitingEditMode) LoadWebcamDriver();
        };
    }

    static void LoadWebcamDriver()
    {
        if (GetModuleHandle("UnityDriver.dll") != IntPtr.Zero) return;
        var package = PackageInfo.FindForAssetPath("Packages/com.ptc.vuforia.engine");
        if (package == null || !package.version.StartsWith("10.")) return;
        string path = Path.Combine(package.resolvedPath, "Vuforia/Plugins/Windows/x64/UnityDriver.dll");
        if (!File.Exists(path)) return;
        if (LoadLibrary(path) == IntPtr.Zero)
            Debug.LogError("No se pudo cargar el controlador de webcam de Vuforia. Error de Windows: " + Marshal.GetLastWin32Error());
    }
}
#endif
