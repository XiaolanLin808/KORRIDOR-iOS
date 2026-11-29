using System.IO;
using UnityEngine;
using UnityEditor.SceneManagement;

// Renders the VfxFallback stand-ins at a few moments into a PNG strip (edit mode, temp scene).
public static class VfxPreview
{
    public static string Run(string outPath, string shaderOverride = null)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        var root = new GameObject("VfxPreviewRoot"); root.transform.position = new Vector3(0, 50000, 0);
        string[] names = { "BloodSplat", "FireBurst", "HolyBash" };
        float[] times = { 0.08f, 0.2f, 0.45f };
        var camGo = new GameObject("Cam"); camGo.transform.SetParent(root.transform);
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.12f, 0.04f, 0.03f);
        cam.transform.localPosition = new Vector3(0, 1.2f, -3.2f); cam.transform.LookAt(root.transform.position + new Vector3(0, 0.3f, 0)); cam.farClipPlane = 50;
        const int w = 320, h = 240;
        var sheet = new Texture2D(w * times.Length, h * names.Length, TextureFormat.RGB24, false);
        var rt = new RenderTexture(w, h, 24); cam.targetTexture = rt;
        for (int i = 0; i < names.Length; i++)
        {
            var go = new GameObject(names[i]); go.transform.SetParent(root.transform, false);
            var f = go.AddComponent<VfxFallback>(); f.effectName = names[i];
            f.Play();
            var ps = go.GetComponentInChildren<ParticleSystem>();
            if (!string.IsNullOrEmpty(shaderOverride))
                foreach (var r in go.GetComponentsInChildren<ParticleSystemRenderer>())
                {
                    var add = r.sharedMaterial.name.Contains("Add");
                    var m = new Material(Shader.Find(add ? "Legacy Shaders/Particles/Additive" : shaderOverride));
                    m.mainTexture = r.sharedMaterial.mainTexture;
                    r.sharedMaterial = m;
                }
            for (int t = 0; t < times.Length; t++)
            {
                ps.Simulate(times[t], true, true, true);
                cam.Render();
                RenderTexture.active = rt;
                sheet.ReadPixels(new Rect(0, 0, w, h), t * w, (names.Length - 1 - i) * h);
            }
            go.SetActive(false);
        }
        RenderTexture.active = null; cam.targetTexture = null;
        sheet.Apply();
        File.WriteAllBytes(outPath, sheet.EncodeToPNG());
        Object.DestroyImmediate(root); Object.DestroyImmediate(rt);
        EditorSceneManager.CloseScene(EditorSceneManager.GetSceneAt(EditorSceneManager.sceneCount - 1), true);
        return outPath;
    }
}
