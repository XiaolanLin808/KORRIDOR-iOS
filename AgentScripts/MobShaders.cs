using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class MobShaders
{
    // Shader + material for every skinned renderer in prefabs, grouped by shader.
    public static string Run()
    {
        var byShader = new Dictionary<string, HashSet<string>>();
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null) continue;
            foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                foreach (var m in r.sharedMaterials)
                {
                    string sh = m == null ? "<null material>" : m.shader == null ? "<null shader>" : m.shader.name;
                    if (!byShader.TryGetValue(sh, out var set)) byShader[sh] = set = new HashSet<string>();
                    set.Add(System.IO.Path.GetFileNameWithoutExtension(path) + ":" + (m ? m.name : "-"));
                }
        }
        return string.Join("\n", byShader.OrderByDescending(k => k.Value.Count)
            .Select(k => $"{k.Value.Count,4} {k.Key} | {string.Join(", ", k.Value.Take(6))}"));
    }
}
