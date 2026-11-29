using System.Reflection;
using UnityEditor;
using UnityEngine;

// Saves VfxFallback's two runtime particle materials under Assets/Resources/VfxFallback.
public static class VfxMaterials
{
    public static string Save()
    {
        System.IO.Directory.CreateDirectory("Assets/Resources/VfxFallback");
        var make = typeof(VfxFallback).GetMethod("MakeMat", BindingFlags.NonPublic | BindingFlags.Static);
        string result = "";
        foreach (bool add in new[] { true, false })
        {
            string path = $"Assets/Resources/VfxFallback/{(add ? "VfxFallbackAdd" : "VfxFallbackAlpha")}.mat";
            AssetDatabase.DeleteAsset(path);
            var m = new Material((Material)make.Invoke(null, new object[] { add }));
            m.mainTexture = null;                                       // runtime texture: set on load

            AssetDatabase.CreateAsset(m, path);
            result += $"{path} queue={m.renderQueue} shader={m.shader.name} ";
        }
        AssetDatabase.SaveAssets();
        return result;
    }
}
