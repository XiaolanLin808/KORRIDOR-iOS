using UnityEngine;
using UnityEngine.VFX;

// Every game call that drives a VisualEffect goes through here. Effects whose dead asset was
// replaced by a VfxFallback play the particle stand-in; anything that still has a valid VFX
// asset behaves exactly as before.
public static class VfxCompat
{
    private static VfxFallback Fallback(VisualEffect v)
    {
        if (v == null || v.visualEffectAsset != null) return null;
        return v.GetComponent<VfxFallback>();
    }

    public static void Play(VisualEffect v)
    {
        if (v == null) return;
        var f = Fallback(v);
        if (f != null) f.Play(); else if (v.visualEffectAsset != null) v.Play();
    }

    public static void Stop(VisualEffect v)
    {
        if (v == null) return;
        var f = Fallback(v);
        if (f != null) f.Stop(); else if (v.visualEffectAsset != null) v.Stop();
    }

    public static void SendEvent(VisualEffect v, int eventId)
    {
        if (v == null) return;
        var f = Fallback(v);
        if (f != null) f.Play(); else if (v.visualEffectAsset != null) v.SendEvent(eventId);
    }

    public static void SetVector4(VisualEffect v, string name, Vector4 value)
    {
        if (v == null) return;
        var f = Fallback(v);
        if (f != null)
        {
            if (name.IndexOf("Color", System.StringComparison.OrdinalIgnoreCase) >= 0) f.SetColor(value);
        }
        else if (v.visualEffectAsset != null && v.HasVector4(name)) v.SetVector4(name, value);
    }

    public static void SetFloat(VisualEffect v, int id, float value)
    {
        if (v != null && v.visualEffectAsset != null && v.HasFloat(id)) v.SetFloat(id, value);
    }

    public static void SetFloat(VisualEffect v, string name, float value)
    {
        if (v != null && v.visualEffectAsset != null && v.HasFloat(name)) v.SetFloat(name, value);
    }

    public static void SetBool(VisualEffect v, string name, bool value)
    {
        if (v != null && v.visualEffectAsset != null && v.HasBool(name)) v.SetBool(name, value);
    }

    public static void SetTexture(VisualEffect v, string name, Texture value)
    {
        if (v != null && v.visualEffectAsset != null && v.HasTexture(name)) v.SetTexture(name, value);
    }

    public static void SetGraphicsBuffer(VisualEffect v, int id, GraphicsBuffer value)
    {
        if (v != null && v.visualEffectAsset != null && v.HasGraphicsBuffer(id)) v.SetGraphicsBuffer(id, value);
    }

    // Blood splats: the VFX graph consumed a buffer of positions; the stand-in bursts at each.
    public static bool EmitAt(VisualEffect v, Vector3 position, Color color, float scale)
    {
        var f = Fallback(v);
        if (f == null) return false;
        f.EmitAt(position, color, scale);
        return true;
    }
}
