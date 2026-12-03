using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Materials whose file still lists keywords under m_InvalidKeywords (left from the AssetRipper
// placeholder shaders): re-store them as valid keywords of the real shader, so the player build
// compiles the variant the material actually uses at runtime.
public static class FixStaleKeywords
{
    public static string Run(bool apply)
    {
        var sb = new StringBuilder();
        int n = 0;
        foreach (string file in Directory.GetFiles("Assets", "*.mat", SearchOption.AllDirectories))
        {
            string text = File.ReadAllText(file);
            int i = text.IndexOf("m_InvalidKeywords:");
            if (i < 0 || !text.Substring(i).Split('\n').Skip(1).FirstOrDefault()?.StartsWith("  - ") == true) continue;
            string path = file.Replace('\\', '/');
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null || m.shader == null) continue;
            var space = m.shader.keywordSpace;
            var stale = text.Substring(i).Split('\n').Skip(1).TakeWhile(l => l.StartsWith("  - ")).Select(l => l.Trim().Substring(2)).ToList();
            var valid = stale.Where(k => space.FindKeyword(k).isValid).ToList();
            if (valid.Count == 0) continue;  // nothing the real shader knows: leave the file alone
            n++;
            sb.AppendLine($"{Path.GetFileNameWithoutExtension(path)} [{m.shader.name}] stale: {string.Join(",", stale)} -> keep valid: {string.Join(",", valid)}");
            if (!apply) continue;
            foreach (var k in stale)
            {
                var lk = space.FindKeyword(k);
                if (lk.isValid) m.SetKeyword(lk, true);
            }
            // Drop the stale list by forcing a re-serialisation of the keyword state.
            var so = new SerializedObject(m);
            var inv = so.FindProperty("m_InvalidKeywords");
            if (inv != null) inv.ClearArray();
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssetIfDirty(m);
        }
        return $"{n} materials\n" + sb;
    }

    public static string DryRun() => Run(false);
    public static string Apply() => Run(true);
}
