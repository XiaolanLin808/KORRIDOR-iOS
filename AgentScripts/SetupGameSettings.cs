using UnityEditor;
using UnityEngine;

public static class SetupGameSettings
{
    public static string Run()
    {
        var assets = AssetDatabase.FindAssets("t:GameSettings");
        var result = $"Found {assets.Length} GameSettings asset(s)\n";
        foreach (var guid in assets)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            result += $"  Path: {path}\n";
            var settings = AssetDatabase.LoadAssetAtPath<GameSettings>(path);
            if (settings != null)
            {
                result += $"  Name: {settings.name}\n";
                // Assign rightClickKeys
                settings.rightClickKeys = new[] { KeyCode.Space, KeyCode.R, KeyCode.F, KeyCode.Mouse1 };
                EditorUtility.SetDirty(settings);
                result += $"  Assigned rightClickKeys: Space, R, F, Mouse1\n";
            }
        }
        if (assets.Length == 0)
        {
            result += "No GameSettings asset found. Creating one...\n";
            var newSettings = ScriptableObject.CreateInstance<GameSettings>();
            newSettings.rightClickKeys = new[] { KeyCode.Space, KeyCode.R, KeyCode.F, KeyCode.Mouse1 };
            AssetDatabase.CreateAsset(newSettings, "Assets/Resources/GameSettings.asset");
            result += "Created new GameSettings asset at Assets/Resources/GameSettings.asset\n";
        }
        AssetDatabase.SaveAssets();
        return result;
    }
}