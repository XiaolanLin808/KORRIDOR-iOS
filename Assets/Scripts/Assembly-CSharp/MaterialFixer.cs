using System.Collections.Generic;
using UnityEngine;

// Runtime fix for black/magenta terrain textures caused by incompatible shaders.
// Scans all renderers at startup and replaces any material using a null or
// non-URP shader with a URP-compatible fallback so terrain renders correctly.
[DefaultExecutionOrder(-1000)]
public class MaterialFixer : MonoBehaviour
{
    private static bool hasRun;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        // Hook into scene load so we can fix materials after objects exist
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (hasRun) return;
        hasRun = true;

        FixAllRenderers();
    }

    private static void FixAllRenderers()
    {
        var renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        int fixedCount = 0;
        int checkedCount = 0;

        foreach (var r in renderers)
        {
            if (!r.enabled) continue;

            Material[] materials = r.sharedMaterials;
            bool changed = false;

            for (int i = 0; i < materials.Length; i++)
            {
                Material mat = materials[i];
                if (mat == null) continue;

                Shader shader = mat.shader;
                if (shader == null || !shader.isSupported)
                {
                    // Try to find a URP-compatible replacement
                    Shader replacement = FindReplacementShader(shader);
                    if (replacement != null)
                    {
                        mat.shader = replacement;
                        changed = true;
                        fixedCount++;
                    }
                }
                checkedCount++;
            }

            if (changed)
            {
                r.sharedMaterials = materials;
            }
        }

        if (fixedCount > 0)
        {
            Debug.Log($"[MaterialFixer] Fixed {fixedCount} material(s) with missing/unsupported shaders out of {checkedCount} checked.");
        }
    }

    private static Shader FindReplacementShader(Shader original)
    {
        // If original shader name hints at what type of material it is, pick a
        // suitable URP replacement.
        string name = original != null ? original.name : "";

        if (name.Contains("Lit") || name.Contains("Standard"))
        {
            return Shader.Find("Universal Render Pipeline/Lit");
        }
        if (name.Contains("Unlit") || name.Contains("Sprites/Default") || name.Contains("UI/Default"))
        {
            return Shader.Find("Universal Render Pipeline/Unlit");
        }
        if (name.Contains("Particle") || name.Contains("Additive"))
        {
            return Shader.Find("Universal Render Pipeline/Particles/Unlit");
        }
        if (name.Contains("UI"))
        {
            return Shader.Find("Universal Render Pipeline/UI/Default");
        }

        // Generic fallback: try URP Lit first, then URP Unlit
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s != null) return s;
        return Shader.Find("Universal Render Pipeline/Unlit");
    }
}
