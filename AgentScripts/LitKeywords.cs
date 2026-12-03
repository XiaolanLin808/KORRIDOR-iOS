using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// URP Lit materials: keywords as stored in the file vs. what is enabled after (re)import.
public static class LitKeywords
{
    const string LitGuid = "933532a4fcc9baf4fa0491de14d08ed7";

    public static string Run(bool reimport)
    {
        var sb = new StringBuilder();
        foreach (string path in Directory.GetFiles("Assets/Material", "*.mat"))
        {
            string text = File.ReadAllText(path);
            if (!text.Contains("guid: " + LitGuid)) continue;
            string p = path.Replace('\\', '/');
            if (reimport) AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            int inv = text.IndexOf("m_InvalidKeywords:");
            string invalid = inv < 0 ? "" : string.Join(",", text.Substring(inv).Split('\n').Skip(1)
                .TakeWhile(l => l.StartsWith("  - ")).Select(l => l.Trim().Substring(2)));
            string enabled = string.Join(",", m.shaderKeywords);
            if (invalid.Length == 0 && enabled.Length == 0) continue;
            sb.AppendLine($"{Path.GetFileNameWithoutExtension(p)} | invalid: {invalid} | enabled: {enabled}");
        }
        return sb.ToString();
    }

    public static string Before() => Run(false);
    public static string After() => Run(true);
}
