#if KORRIDOR_DIAG
using UnityEngine;

// Test builds only: with -telegraphtest, shows a kill-zone-sized TelegraphBox (2.05 x 3, 1.5 s
// fill) a few metres ahead of the player every 2 s, so the diag screenshots show it as rendered.
public sealed class TelegraphDiagTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-telegraphtest") < 0) return;
        var go = new GameObject("TelegraphDiagTest");
        DontDestroyOnLoad(go);
        go.AddComponent<TelegraphDiagTest>();
    }

    private GameObject parent;
    private float next;

    private void Update()
    {
        if (Time.time < next || PlayerMovement.I == null) return;
        next = Time.time + 2f;
        if (parent == null) parent = new GameObject("TelegraphDiag_Parent");
        parent.transform.position = PlayerMovement.I.transform.position + new Vector3(0f, 0f, 5f);
        parent.SetActive(true);
        TelegraphBox.Show(parent, parent.transform, 2.05f, 3f, 1.5f);
    }
}
#endif
