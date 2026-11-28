using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.VFX;

// Replace every VisualEffect's dead (decompiled, invalid) VisualEffectAsset with a VfxFallback
// that remembers the effect's name, then clear the reference. The invalid assets then no longer
// ship (no "Invalid VFX Particle System" load errors, smaller build) and VfxCompat plays the
// particle stand-in instead.
public static class VfxStrip
{
    public static string Apply(bool dryRun)
    {
        var log = new StringBuilder();
        int prefabs = 0, sceneObjs = 0;
        var names = new SortedDictionary<string, int>();

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null || asset.GetComponentsInChildren<VisualEffect>(true).All(v => v.visualEffectAsset == null)) continue;
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                int n = Convert(root.GetComponentsInChildren<VisualEffect>(true), names, dryRun, skipPrefabInstances: true);
                if (n > 0 && !dryRun) PrefabUtility.SaveAsPrefabAsset(root, path);
                prefabs += n;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        foreach (var s in EditorBuildSettings.scenes.Where(s => s.enabled))
        {
            Scene scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
            var vfx = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<VisualEffect>(true)).ToArray();
            int n = Convert(vfx, names, dryRun, skipPrefabInstances: true);
            if (n > 0 && !dryRun) EditorSceneManager.SaveScene(scene);
            sceneObjs += n;
            log.AppendLine($"{s.path}: {n}");
        }

        log.Insert(0, $"dryRun={dryRun} prefabComponents={prefabs} sceneComponents={sceneObjs} distinctEffects={names.Count}\n");
        log.AppendLine(string.Join(", ", names.Select(kv => $"{kv.Key}x{kv.Value}")));
        return log.ToString();
    }

    // Effective initial event: the component's override if set, else the asset's m_InitialEventName.
    private static bool StartsOnEnable(VisualEffect v)
    {
        var so = new SerializedObject(v);
        var overridden = so.FindProperty("m_InitialEventNameOverriden");
        if (overridden != null && overridden.boolValue)
            return !string.IsNullOrEmpty(so.FindProperty("m_InitialEventName")?.stringValue);
        var aso = new SerializedObject(v.visualEffectAsset);
        var ev = aso.FindProperty("m_Infos.m_InitialEventName");
        return ev == null || !string.IsNullOrEmpty(ev.stringValue);
    }

    private static int Convert(IEnumerable<VisualEffect> effects, SortedDictionary<string, int> names, bool dryRun, bool skipPrefabInstances)
    {
        int n = 0;
        foreach (VisualEffect v in effects)
        {
            if (v.visualEffectAsset == null) continue;
            // Components inside a nested prefab instance are converted in that prefab's own asset.
            if (skipPrefabInstances && PrefabUtility.IsPartOfPrefabInstance(v) && !PrefabUtility.IsAddedComponentOverride(v)) continue;
            string effect = v.visualEffectAsset.name;
            names[effect] = names.TryGetValue(effect, out int c) ? c + 1 : 1;
            n++;
            if (dryRun) continue;
            var fb = v.GetComponent<VfxFallback>() ?? v.gameObject.AddComponent<VfxFallback>();
            fb.effectName = effect;
            fb.autoPlay = StartsOnEnable(v);
            v.visualEffectAsset = null;
            EditorUtility.SetDirty(v);
            EditorUtility.SetDirty(fb);
        }
        return n;
    }
}
