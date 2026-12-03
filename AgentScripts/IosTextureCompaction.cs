using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Sets iPhone-only texture import overrides to shrink the IPA. Desktop settings are untouched.
//  - ASTC 6x6 everywhere (was Automatic HQ = ASTC 4x4): ~2.25x smaller, hard to tell apart on a phone.
//  - Resolution is kept as-is (no size caps), so no texture loses detail beyond the format change.
//  - Font/SDF atlases are skipped: block compression damages distance fields (blurry text).
public static class IosTextureCompaction
{
    public static string Apply(bool dryRun)
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" });
        int changed = 0, skipped = 0, capped = 0;
        var touched = new List<string>();
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) continue;
                if (path.Contains("Atlas") || path.Contains("SDF")) { skipped++; continue; }

                TextureImporterPlatformSettings ios = ti.GetPlatformTextureSettings("iPhone");
                int max = ti.maxTextureSize;

                ios.overridden = true;
                ios.maxTextureSize = max;
                ios.format = TextureImporterFormat.ASTC_6x6;
                ios.compressionQuality = 50;
                if (!dryRun)
                {
                    ti.SetPlatformTextureSettings(ios);
                    touched.Add(path);
                }
                changed++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        if (!dryRun)
        {
            foreach (string p in touched) AssetDatabase.WriteImportSettingsIfDirty(p);
            AssetDatabase.SaveAssets();
        }
        return $"dryRun={dryRun} textures={guids.Length} overridden={changed} cappedTo1024={capped} skippedAtlases={skipped}";
    }
}
