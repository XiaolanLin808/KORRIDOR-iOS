#if KORRIDOR_DIAG
using UnityEngine;

// Test builds only: with -vfxtest, fires the blood / fire / holy stand-ins in front of the camera
// every 0.4 s during play, so the diag screenshots show the effects as the player renders them.
public sealed class VfxDiagTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-vfxtest") < 0) return;
        var go = new GameObject("VfxDiagTest");
        DontDestroyOnLoad(go);
        go.AddComponent<VfxDiagTest>();
    }

    private readonly VfxFallback[] fx = new VfxFallback[3];
    private float next;

    private void Update()
    {
        Camera cam = Camera.main;
        if (cam == null)
            foreach (Camera c in Camera.allCameras)
                if (cam == null || c.depth > cam.depth) cam = c;
        if (cam == null || Time.time < next) return;
        next = Time.time + 0.4f;   // short cycle: a screenshot always catches a burst in flight
        if (fx[0] == null) Debug.Log($"[VfxDiagTest] firing in front of camera '{cam.name}'");
        string[] names = { "BloodSplat", "FireBurst", "HolyBash" };
        for (int i = 0; i < 3; i++)
        {
            if (fx[i] == null)
            {
                var go = new GameObject("VfxDiag_" + names[i]);
                fx[i] = go.AddComponent<VfxFallback>();
                fx[i].effectName = names[i];
            }
            fx[i].transform.position = cam.transform.position + cam.transform.forward * 3f
                + cam.transform.right * ((i - 1) * 1.1f) - cam.transform.up * 0.3f;
            fx[i].Play();
        }
    }
}
#endif
