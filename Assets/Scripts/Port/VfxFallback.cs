using UnityEngine;

// Stand-in for a VFX Graph effect whose compiled asset did not survive decompilation
// ("Invalid VFX Particle System"). An editor pass (AgentScripts/VfxStrip.cs) cleared the dead
// VisualEffectAsset reference and stored its name here; this builds a ParticleSystem that
// approximates the effect from that name. Driven through VfxCompat.
[DisallowMultipleComponent]
public sealed class VfxFallback : MonoBehaviour
{
    public string effectName;
    // The VFX graph's initial event (usually OnPlay) started it as soon as it was enabled.
    public bool autoPlay;

    private ParticleSystem ps;
    private ParticleSystemRenderer psr;
    private ParticleSystem layer;   // second layer (blood mist, holy ring) also driven by EmitAt
    private Preset preset;
    private Color tint = Color.white;
    private bool hasTint;

    private static Material alphaMat, addMat;
    private static Texture2D dot;

    private enum Style { Plain, Blood, Fire, Holy }

    private struct Preset
    {
        public Style style;
        public Color color;
        public bool loop, additive, ring, world;
        public float rate, burst, speed, size, life, gravity, radius;
    }

    private void OnEnable()
    {
        if (autoPlay) Play();
    }

    public void Play()
    {
        Ensure();
        ps.Clear(true);
        ps.Play(true);
    }

    public void Stop()
    {
        if (ps != null) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    public void SetColor(Color c)
    {
        tint = c;
        hasTint = true;
        if (ps != null)
        {
            var main = ps.main;
            main.startColor = Mix(preset.color, c);
        }
    }

    // One-shot burst at a world position (blood splats arrive batched with positions).
    public void EmitAt(Vector3 position, Color color, float scale)
    {
        Ensure();
        var ep = new ParticleSystem.EmitParams
        {
            position = position,
            applyShapeToPosition = true,
            startColor = color,
            startSize = preset.size * Mathf.Max(0.5f, scale),
        };
        ps.Emit(ep, Mathf.Max(1, Mathf.RoundToInt(preset.burst * Mathf.Clamp(scale, 0.5f, 2f))));
        if (layer != null)
        {
            var lp = new ParticleSystem.EmitParams { position = position, applyShapeToPosition = true };
            layer.Emit(lp, Mathf.Max(1, Mathf.RoundToInt(layer.emission.GetBurst(0).count.constant * Mathf.Clamp(scale, 0.5f, 2f))));
        }
    }

    private static Color Mix(Color basis, Color c) => new Color(c.r, c.g, c.b, basis.a);

    private void Ensure()
    {
        if (ps != null) return;
        preset = PresetFor(effectName ?? name);
        var go = new GameObject("VfxFallback_" + effectName);
        go.transform.SetParent(transform, false);
        ps = go.AddComponent<ParticleSystem>();
        psr = go.GetComponent<ParticleSystemRenderer>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.playOnAwake = false;
        main.loop = preset.loop;
        main.duration = preset.loop ? 1f : 0.5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(preset.life * 0.6f, preset.life);
        main.startSpeed = new ParticleSystem.MinMaxCurve(preset.speed * 0.4f, preset.speed);
        main.startSize = new ParticleSystem.MinMaxCurve(preset.size * 0.6f, preset.size);
        main.startColor = hasTint ? Mix(preset.color, tint) : preset.color;
        main.gravityModifier = preset.gravity;
        main.simulationSpace = preset.world ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;
        main.maxParticles = 400;

        var emission = ps.emission;
        emission.rateOverTime = preset.loop ? preset.rate : 0f;
        emission.SetBursts(preset.loop ? new ParticleSystem.Burst[0] : new[] { new ParticleSystem.Burst(0f, (short)preset.burst) });

        var shape = ps.shape;
        if (preset.ring)
        {
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = preset.radius;
            shape.radiusThickness = 0f;            // emit from the rim: reads as a warning ring
            shape.rotation = new Vector3(-90f, 0f, 0f); // flat on the ground
        }
        else
        {
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = preset.radius;
        }

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                     new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        col.color = grad;

        psr.sharedMaterial = preset.additive ? AddMat() : AlphaMat();
        psr.renderMode = ParticleSystemRenderMode.Billboard;
        Decorate();
    }

    // Extra shaping for the effects seen most often. Only plain ParticleSystem modules:
    // safe on every platform, no assets.
    private void Decorate()
    {
        switch (preset.style)
        {
        case Style.Blood:
        {
            // droplets streak along their velocity and shrink; a dark mist puff underneath
            psr.renderMode = ParticleSystemRenderMode.Stretch;
            psr.velocityScale = 0.06f;
            psr.lengthScale = 1.2f;
            Shrink(ps, 1f, 0.3f);
            layer = Layer("Mist", false, new Color(0.30f, 0.01f, 0.01f, 0.55f), 5, 0.7f, 0.55f, 0.8f, 0.2f, 0.15f);
            Grow(layer, 0.5f, 1.4f);
            break;
        }
        case Style.Fire:
        {
            // hot core fading to smoke, shrinking, with a little turbulence
            var main = ps.main;
            if (!hasTint) main.startColor = new Color(1f, 0.95f, 0.75f, 0.95f);
            var col = ps.colorOverLifetime;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.9f, 0.5f), 0f), new GradientColorKey(new Color(1f, 0.45f, 0.08f), 0.35f),
                              new GradientColorKey(new Color(0.6f, 0.1f, 0.03f), 0.7f), new GradientColorKey(new Color(0.15f, 0.12f, 0.12f), 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.1f), new GradientAlphaKey(0.7f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            Shrink(ps, 1f, 0.35f);
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.35f;
            noise.frequency = 1.2f;
            noise.scrollSpeed = 0.6f;
            break;
        }
        case Style.Holy:
        {
            // bright flash, a fast ring of sparks along the floor, then the rising motes (main)
            var main = ps.main;
            main.gravityModifier = -0.35f;
            Shrink(ps, 1f, 0f);
            var flash = Layer("Flash", true, new Color(1f, 0.95f, 0.75f, 0.9f), 1, 1.8f, 0.2f, 0f, 0f, 0f);
            Grow(flash, 0.4f, 1.3f);
            layer = Layer("Ring", true, new Color(1f, 0.85f, 0.45f, 1f), 40, 0.14f, 0.35f, 7f, 0f, 0.05f);
            var shape = layer.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.radiusThickness = 0f;
            var r = layer.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = 0.04f;
            r.lengthScale = 1f;
            break;
        }
        }
    }

    // One-shot child system; plays and stops with the parent.
    private ParticleSystem Layer(string n, bool additive, Color c, int burst, float size, float life, float speed, float gravity, float radius)
    {
        var go = new GameObject(n);
        go.transform.SetParent(ps.transform, false);
        var child = go.AddComponent<ParticleSystem>();
        child.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = child.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 0.5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.7f, life);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.6f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.7f, size);
        main.startColor = c;
        main.gravityModifier = gravity;
        main.simulationSpace = preset.world ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;
        main.maxParticles = 200;
        var emission = child.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burst) });
        var shape = child.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = Mathf.Max(0.01f, radius);
        var col = child.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = additive ? AddMat() : AlphaMat();
        r.renderMode = ParticleSystemRenderMode.Billboard;
        return child;
    }

    private static void Shrink(ParticleSystem s, float from, float to)
    {
        var sol = s.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, from, 1f, to));
    }

    private static void Grow(ParticleSystem s, float from, float to) => Shrink(s, from, to);

    private static Texture2D Dot()
    {
        if (dot != null) return dot;
        const int n = 64;
        dot = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "VfxFallbackDot" };
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
            float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
            px[y * n + x] = new Color32(255, 255, 255, (byte)(a * a * 255));
        }
        dot.SetPixels32(px);
        dot.Apply();
        return dot;
    }

    private static Material MakeMat(bool additive)
    {
        string matName = additive ? "VfxFallbackAdd" : "VfxFallbackAlpha";
        // Saved copies in Resources/VfxFallback guarantee the build ships this shader with its
        // transparent variants (nothing else in the game uses them, so they could be stripped).
        var saved = Resources.Load<Material>("VfxFallback/" + matName);
        if (saved != null)
        {
            var copy = new Material(saved) { name = matName };
            copy.mainTexture = Dot();
            return copy;
        }
        // Built-in unlit particle shaders: URP draws them as-is (vertex colour x soft dot).
        // URP's own Particles/Unlit built at runtime rendered as opaque untextured squares.
        Shader sh = Shader.Find(additive ? "Legacy Shaders/Particles/Additive" : "Sprites/Default");
        var m = new Material(sh) { name = matName };
        m.mainTexture = Dot();
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        return m;
    }

    private static Material AlphaMat() => alphaMat != null ? alphaMat : (alphaMat = MakeMat(false));
    private static Material AddMat() => addMat != null ? addMat : (addMat = MakeMat(true));

    private static bool Has(string s, params string[] keys)
    {
        foreach (string k in keys) if (s.IndexOf(k, System.StringComparison.OrdinalIgnoreCase) >= 0) return true;
        return false;
    }

    // Name-driven approximation. Loop = runs until Stop (persistent pools, auras, telegraphs, fog).
    private static Preset PresetFor(string n)
    {
        var p = new Preset { color = Color.white, burst = 20, speed = 2f, size = 0.25f, life = 0.6f, radius = 0.2f, world = true, additive = true };
        bool persistent = Has(n, "Persistent", "Pool", "Ground", "Aura", "Fog", "Telegraph", "KillZone_Alert", "Range", "Shield", "Black_Hole", "Charge", "Portal");
        if (Has(n, "Blood", "Splat", "Gibblet", "Chunks", "Splurt", "MarkImp", "Bloodbat"))
        { p.style = Style.Blood; p.color = new Color(0.45f, 0.02f, 0.02f, 1f); p.additive = false; p.burst = 30; p.speed = 4f; p.size = 0.18f; p.gravity = 1.2f; p.life = 0.7f; }
        else if (Has(n, "Fire", "Flame", "Ember", "Spit"))
        { p.style = Style.Fire; p.color = new Color(1f, 0.45f, 0.1f, 0.9f); p.speed = 1.5f; p.size = 0.4f; p.gravity = -0.3f; p.life = 0.8f; p.rate = 30; }
        else if (Has(n, "Holy", "Divine", "Cross", "Hammer", "Echo", "Revenge", "Collapse"))
        { p.style = Style.Holy; p.color = new Color(1f, 0.85f, 0.45f, 0.9f); p.burst = 35; p.speed = 3f; p.size = 0.3f; p.radius = 0.4f; }
        else if (Has(n, "Plague", "Bile", "Vomit"))
        { p.color = new Color(0.35f, 0.6f, 0.1f, 0.85f); p.additive = false; p.speed = 0.8f; p.size = 0.35f; p.rate = 15; p.radius = 0.6f; }
        else if (Has(n, "Oil"))
        { p.color = new Color(0.08f, 0.07f, 0.06f, 0.9f); p.additive = false; p.speed = 0.6f; p.size = 0.35f; p.rate = 12; p.radius = 0.6f; }
        else if (Has(n, "Gold", "Coin", "Sell"))
        { p.color = new Color(1f, 0.8f, 0.25f, 1f); p.burst = 25; p.speed = 3.5f; p.size = 0.15f; p.gravity = 1f; }
        else if (Has(n, "Lightning"))
        { p.color = new Color(0.6f, 0.75f, 1f, 1f); p.burst = 25; p.speed = 6f; p.size = 0.12f; p.life = 0.25f; }
        else if (Has(n, "Priest", "Shadow", "Teleport", "Portal", "Sloth", "Black_Hole", "TutorialBoss"))
        { p.color = new Color(0.45f, 0.15f, 0.7f, 0.9f); p.speed = 1.5f; p.size = 0.35f; p.rate = 25; p.radius = 0.5f; }
        else if (Has(n, "Smoke", "Cloud", "Puff", "MobSpawn", "Dust", "Stones", "Wall", "Gargoyle", "Pot_Chunks"))
        { p.color = new Color(0.45f, 0.42f, 0.4f, 0.6f); p.additive = false; p.speed = 1f; p.size = 0.6f; p.life = 1.1f; p.burst = 15; }
        else if (Has(n, "Fog"))
        { p.color = new Color(0.5f, 0.5f, 0.55f, 0.1f); p.additive = false; p.speed = 0.15f; p.size = 3f; p.life = 5f; p.rate = 1; p.radius = 5f; }
        else if (Has(n, "Muzzle", "Impact", "Spark", "Bullet", "Focus", "Silver", "Explosion"))
        { p.color = new Color(1f, 0.9f, 0.6f, 1f); p.burst = 14; p.speed = 4f; p.size = 0.15f; p.life = 0.25f; }
        else if (Has(n, "Gem", "Rune", "Pickup", "Wisp", "Intro_Book", "Mercenary"))
        { p.color = new Color(0.8f, 0.9f, 1f, 0.9f); p.burst = 20; p.speed = 1.2f; p.size = 0.2f; p.gravity = -0.4f; p.life = 1f; p.radius = 0.3f; }

        if (Has(n, "Telegraph", "KillZone", "Range", "DamoclesSword_GroundCircle", "Circle"))
        {   // attack warnings: a red ring on the ground, kept until the game stops it
            p.style = Style.Plain; p.ring = true; p.radius = 1.2f; p.color = new Color(1f, 0.15f, 0.1f, 0.9f); p.speed = 0.05f; p.size = 0.25f; p.rate = 60; p.life = 0.5f; persistent = true;
        }
        if (Has(n, "Aura", "Overlays")) { p.style = Style.Plain; p.world = false; p.radius = 0.15f; p.rate = 30; p.size = 0.2f; p.life = 0.3f; persistent = true; }
        p.loop = persistent;
        if (p.loop && p.rate <= 0) p.rate = Mathf.Max(10, p.burst);
        return p;
    }
}
