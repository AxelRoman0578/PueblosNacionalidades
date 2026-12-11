using System;
using System.IO;
using UnityEngine;

public static class ArPhotoStorage
{
    public static string Save(byte[] png)
    {
        string filename = "Pueblos_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
#if UNITY_ANDROID && !UNITY_EDITOR
        // Android 10+ scoped storage: no broad storage/read permissions are requested.
        using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
        using (var resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
        using (var media = new AndroidJavaClass("android.provider.MediaStore$Images$Media"))
        using (var collection = media.CallStatic<AndroidJavaObject>("getContentUri", "external_primary"))
        using (var values = new AndroidJavaObject("android.content.ContentValues"))
        using (var pending = new AndroidJavaObject("java.lang.Integer", 1))
        {
            values.Call("put", "_display_name", filename);
            values.Call("put", "mime_type", "image/png");
            values.Call("put", "relative_path", "Pictures/Pueblos y Nacionalidades");
            values.Call("put", "is_pending", pending);
            using (var uri = resolver.Call<AndroidJavaObject>("insert", collection, values))
            {
                if (uri == null) throw new IOException("No se pudo crear la foto en la galería.");
                try
                {
                    using (var stream = resolver.Call<AndroidJavaObject>("openOutputStream", uri))
                    {
                        if (stream == null) throw new IOException("No se pudo abrir el archivo de la foto.");
                        stream.Call("write", png);
                        stream.Call("flush");
                        stream.Call("close");
                    }
                    values.Call("clear");
                    using (var ready = new AndroidJavaObject("java.lang.Integer", 0)) values.Call("put", "is_pending", ready);
                    if (resolver.Call<int>("update", uri, values, null, null) < 1) throw new IOException("No se pudo publicar la foto.");
                    return uri.Call<string>("toString");
                }
                catch
                {
                    resolver.Call<int>("delete", uri, null, null);
                    throw;
                }
            }
        }
#else
#if UNITY_EDITOR
        string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Capturas"));
#else
        string folder = Path.Combine(Application.persistentDataPath, "Fotos");
#endif
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, filename);
        File.WriteAllBytes(path, png);
        return path;
#endif
    }
}
