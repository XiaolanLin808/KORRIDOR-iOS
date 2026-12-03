using UnityEngine;
using UnityEngine.VFX;

// Red ground box for an attack's telegraph. The original warnings were VFX Graph effects whose
// compiled assets did not survive decompilation, so attacks whose telegraph has nothing else to
// draw showed only the particle stand-in. The box covers the real hit area of FX_InstantAttack:
// |x - origin.x| < size/2 and origin.z - z < length. It lives under telegraphParent, so it hides
// with it when the hit lands.
public sealed class TelegraphBox : MonoBehaviour
{
    private static Material sharedMat;
    private static Mesh quad;

    private Material mat;
    private float duration, t;

    public static void Show(GameObject telegraphParent, Transform origin, float size, float length, float duration)
    {
        if (telegraphParent == null || size <= 0f || length <= 0f) return;
        var box = telegraphParent.GetComponentInChildren<TelegraphBox>(true);
        if (box == null)
        {
            if (HasOwnVisual(telegraphParent)) return;  // sprites/meshes already show the warning
            box = Create(telegraphParent.transform);
        }
        box.Place(origin, size, length);
        box.duration = Mathf.Max(0.05f, duration);
        box.t = 0f;
        box.gameObject.SetActive(true);
        box.Tint(0f);
    }

    private static bool HasOwnVisual(GameObject root)
    {
        foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            if (!(r is VFXRenderer) && !(r is ParticleSystemRenderer)) return true;
        return false;
    }

    private static TelegraphBox Create(Transform parent)
    {
        var go = new GameObject("TelegraphBox");
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = Quad();
        var r = go.AddComponent<MeshRenderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        var box = go.AddComponent<TelegraphBox>();
        box.mat = new Material(SharedMat());
        r.sharedMaterial = box.mat;
        return box;
    }

    private void Place(Transform origin, float size, float length)
    {
        // Ground height under the strike point; the attack object itself may float.
        Vector3 o = origin.position;
        float y = o.y;
        // Lowest solid hit = the floor (a higher one would be the boss or the player).
        float lowest = float.MaxValue;
        foreach (var hit in Physics.RaycastAll(o + Vector3.up * 3f, Vector3.down, 20f, ~0, QueryTriggerInteraction.Ignore))
            lowest = Mathf.Min(lowest, hit.point.y);
        if (lowest != float.MaxValue) y = lowest;
        transform.position = new Vector3(o.x, y + 0.03f, o.z - length * 0.5f);
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Vector3 ps = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
        transform.localScale = new Vector3(size / Mathf.Max(0.0001f, ps.x), length / Mathf.Max(0.0001f, ps.z), 1f);
    }

    private void Update()
    {
        t += Time.deltaTime;
        Tint(Mathf.Clamp01(t / duration));
    }

    private void Tint(float p)
    {
        // Fills in as the hit approaches, with a quick pulse in the last third.
        float pulse = p > 0.66f ? 0.15f * Mathf.Sin(t * 30f) : 0f;
        mat.color = new Color(1f, 0.08f, 0.05f, Mathf.Clamp01(0.35f + 0.5f * p + pulse));
    }

    private static Material SharedMat()
    {
        if (sharedMat != null) return sharedMat;
        var basis = Resources.Load<Material>("VfxFallback/VfxFallbackAlpha");  // Sprites/Default, kept in the build
        sharedMat = basis != null ? new Material(basis) : new Material(Shader.Find("Sprites/Default"));
        sharedMat.mainTexture = BoxTexture();
        sharedMat.renderQueue = 3000;
        return sharedMat;
    }

    // Faint fill with a solid border.
    private static Texture2D BoxTexture()
    {
        const int n = 64, border = 4;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "TelegraphBox" };
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                bool edge = x < border || y < border || x >= n - border || y >= n - border;
                px[y * n + x] = new Color32(255, 255, 255, (byte)(edge ? 255 : 110));
            }
        tex.SetPixels32(px);
        tex.Apply(false, true);
        return tex;
    }

    private static Mesh Quad()
    {
        if (quad != null) return quad;
        quad = new Mesh { name = "TelegraphQuad" };
        quad.vertices = new[] { new Vector3(-0.5f, -0.5f, 0), new Vector3(0.5f, -0.5f, 0), new Vector3(-0.5f, 0.5f, 0), new Vector3(0.5f, 0.5f, 0) };
        quad.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
        quad.triangles = new[] { 0, 2, 1, 2, 3, 1, 0, 1, 2, 2, 1, 3 };  // both sides
        quad.RecalculateNormals();
        quad.RecalculateBounds();
        return quad;
    }
}
