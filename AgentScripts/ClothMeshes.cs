using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Cloth needs CPU-readable meshes; the ripped mesh assets are flagged non-readable.
public static class ClothMeshes
{
    public static string Fix()
    {
        var meshes = new HashSet<Mesh>();
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            if (go == null) continue;
            foreach (var c in go.GetComponentsInChildren<Cloth>(true))
            {
                var smr = c.GetComponent<SkinnedMeshRenderer>();
                if (smr != null && smr.sharedMesh != null) meshes.Add(smr.sharedMesh);
            }
        }
        foreach (var s in EditorBuildSettings.scenes.Where(s => s.enabled))
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(s.path, UnityEditor.SceneManagement.OpenSceneMode.Single);
            foreach (var root in scene.GetRootGameObjects())
            foreach (var c in root.GetComponentsInChildren<Cloth>(true))
            {
                var smr = c.GetComponent<SkinnedMeshRenderer>();
                if (smr != null && smr.sharedMesh != null) meshes.Add(smr.sharedMesh);
            }
        }
        var fixedNames = new List<string>();
        foreach (var m in meshes)
        {
            var so = new SerializedObject(m);
            var p = so.FindProperty("m_IsReadable");
            if (p != null && !p.boolValue)
            {
                p.boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(m);
                fixedNames.Add(m.name);
            }
        }
        AssetDatabase.SaveAssets();
        return $"clothMeshes={meshes.Count} madeReadable={fixedNames.Count}: {string.Join(", ", fixedNames)}";
    }
}
