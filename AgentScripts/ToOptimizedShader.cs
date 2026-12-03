using System.Text;
using UnityEditor;
using UnityEngine;

// Move materials that draw black on iPhone (URP Lit) onto the generated URPLitOptimized shaders that
// render correctly there, carrying over base colour, MAOS, normal map and PBR strengths.
public static class ToOptimizedShader
{
    static readonly string[] Mobs = { "Mat_Opponent_Imp", "Mat_Opponent_GoldenImp", "Mat_Opponent_MarkImp" };
    static readonly string[] Props = { "Mat_AbelardGrate", "MetalBars", "MetalBars_0", "MAT_DungeonBar" };

    public static string Run()
    {
        var mob = Shader.Find("Shader Graphs/Mob_URPLitOptimizedMaterialShader");
        var prop = Shader.Find("Shader Graphs/URPLitOptimizedMaterialShader");
        if (mob == null || prop == null) return "target shader missing";
        var sb = new StringBuilder();
        foreach (var n in Mobs) sb.AppendLine(Convert(n, mob));
        foreach (var n in Props) sb.AppendLine(Convert(n, prop));
        AssetDatabase.SaveAssets();
        return sb.ToString();
    }

    static string Convert(string name, Shader target)
    {
        string path = $"Assets/Material/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) return name + ": not found";
        if (m.shader == target) return name + ": already converted";
        if (m.shader.name != "Universal Render Pipeline/Lit") return $"{name}: skipped ({m.shader.name})";

        Texture baseMap = m.GetTexture("_BaseMap") ?? m.GetTexture("_MainTex");
        Texture maos = m.GetTexture("_MetallicGlossMap");
        Texture normal = m.GetTexture("_BumpMap");
        Texture emission = m.IsKeywordEnabled("_EMISSION") ? m.GetTexture("_EmissionMap") : null;
        Vector2 scale = m.GetTextureScale("_BaseMap"), offset = m.GetTextureOffset("_BaseMap");
        Color tint = m.GetColor("_BaseColor");
        float smooth = m.GetFloat("_Smoothness"), metal = m.GetFloat("_Metallic");
        float occ = m.GetFloat("_OcclusionStrength"), bump = m.GetFloat("_BumpScale");
        float parallax = m.GetFloat("_Parallax");
        int queue = m.renderQueue;

        m.shader = target;
        m.shaderKeywords = new string[0];
        m.SetTexture("_ColorMap", baseMap);
        m.SetVector("_TintColor", tint);
        m.SetVector("_Tiling", new Vector4(scale.x, scale.y, 0, 0));
        m.SetVector("_Offset", new Vector4(offset.x, offset.y, 0, 0));
        // URP Lit with a metallic map reads metallic from the map (R) and scales smoothness (A);
        // without one it uses the plain _Metallic value: a white map times that value matches.
        m.SetTexture("_MAOSMap", maos);
        m.SetFloat("_Metallic_Strength", maos != null ? 1f : metal);
        m.SetFloat("_Smoothness_Strength", smooth);
        m.SetFloat("_Occlusion_Strength", maos != null ? occ : 0f);
        m.SetTexture("_NormalMap", normal);
        m.SetFloat("_BumpScale", normal != null ? bump : 0f);
        m.SetFloat("_Height_Parallax", Mathf.Clamp(parallax, 0.005f, 0.08f));
        m.SetTexture("_EmissionMap", emission);
        if (emission == null) m.SetColor("_EmissionColor", Color.black);
        m.renderQueue = queue;
        EditorUtility.SetDirty(m);
        return $"{name}: -> {target.name} (color={(baseMap ? baseMap.name : "-")}, maos={(maos ? maos.name : "-")}, normal={(normal ? normal.name : "-")})";
    }
}
