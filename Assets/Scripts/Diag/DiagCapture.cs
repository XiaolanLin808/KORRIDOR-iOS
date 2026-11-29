#if KORRIDOR_DIAG
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Diagnostic-only (compiled when KORRIDOR_DIAG is defined): logs scene loads and
// camera/UI/render state, and saves screenshots at fixed times so a headless test
// run leaves evidence of what the player actually showed.
// Switches: -diagNoUI hides every Canvas; -diagNoPost disables camera post-processing.
public class DiagCapture : MonoBehaviour
{
    private static readonly float[] ShotTimes = { 3f, 8f, 15f, 25f, 35f, 45f, 60f };
    private string outDir;
    private bool noUI, noPost;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        var go = new GameObject("[DiagCapture]");
        DontDestroyOnLoad(go);
        go.AddComponent<DiagCapture>();
    }

    private void Awake()
    {
        string[] args = Environment.GetCommandLineArgs();
        noUI = args.Contains("-diagNoUI");
        noPost = args.Contains("-diagNoPost");
        string tag = (noUI ? "_noui" : "") + (noPost ? "_nopost" : "");
        outDir = Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? ".", "diag" + tag);
        Directory.CreateDirectory(outDir);
        SceneManager.sceneLoaded += (scene, mode) => Debug.Log($"[Diag] sceneLoaded {scene.name} ({mode}) t={Time.realtimeSinceStartup:F1}");
        Debug.Log($"[Diag] boot pipeline={UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline?.name ?? "built-in"} gfx={SystemInfo.graphicsDeviceType} noUI={noUI} noPost={noPost}");
        StartCoroutine(Shots());
    }

    private bool clickedIntro, openedSettings;

    private void LateUpdate()
    {
        // The intro waits on a click at birthStage 0; press it once so headless runs see the cutscene.
        if (!clickedIntro && MainManager.I && MainManager.I.birthStage == 0 && Time.realtimeSinceStartup > 10f)
        {
            clickedIntro = true;
            Debug.Log($"[Diag] auto-click intro book t={Time.realtimeSinceStartup:F1}");
            MainManager.I.ClickIntroBook();
        }
        // -diagSettings: open the settings screen at ~40 s so a screenshot shows it.
        if (!openedSettings && Time.realtimeSinceStartup > 40f && SettingsUI.I != null &&
            Array.IndexOf(Environment.GetCommandLineArgs(), "-diagSettings") >= 0)
        {
            openedSettings = true;
            Debug.Log("[Diag] opening settings");
            SettingsUI.I.Display(animate: false);
        }
        if (noUI)
        {
            foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) c.enabled = false;
        }
        if (noPost)
        {
            foreach (Camera cam in Camera.allCameras)
            {
                var data = cam.GetComponent<UniversalAdditionalCameraData>();
                if (data) data.renderPostProcessing = false;
            }
        }
    }

    private void Inventory(float t)
    {
        foreach (Camera cam in Camera.allCameras)
        {
            var data = cam.GetComponent<UniversalAdditionalCameraData>();
            Debug.Log($"[Diag] t={t} camera={cam.name} depth={cam.depth} clear={cam.clearFlags} bg={cam.backgroundColor} mask={cam.cullingMask} pos={cam.transform.position} " +
                      $"urpData={(data ? $"post={data.renderPostProcessing} type={data.renderType} renderer={data.scriptableRenderer?.GetType().Name}" : "NONE")}");
        }
        if (MainManager.I)
        {
            Debug.Log($"[Diag] t={t} gameState={MainManager.I.gameState} birthStage={MainManager.I.birthStage} gameMode={R.gs.gameMode} doLoading={R.gs.doLoadingScreen}");
        }
        Renderer[] all = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        int visible = all.Count(r => r.isVisible);
        Debug.Log($"[Diag] t={t} renderers={all.Length} enabledActive={all.Count(r => r.enabled && r.gameObject.activeInHierarchy)} visibleRenderers={visible}");
        // Shader census of active renderers: name, isSupported, count. Unsupported or
        // placeholder shaders render nothing in a URP player.
        var census = all.Where(r => r.enabled && r.gameObject.activeInHierarchy)
            .SelectMany(r => r.sharedMaterials)
            .Where(m => m)
            .GroupBy(m => m.shader ? $"{m.shader.name} supported={m.shader.isSupported} passes={m.shader.passCount}" : "NULL")
            .OrderByDescending(g => g.Count());
        foreach (var g in census.Take(40)) Debug.Log($"[Diag] t={t} shader x{g.Count()} {g.Key} e.g. mat={g.First().name}");
        // Nearest active renderers to each camera, with frustum test and shader.
        foreach (Camera cam in Camera.allCameras)
        {
            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);
            foreach (Renderer r in all.Where(r => r.enabled && r.gameObject.activeInHierarchy)
                         .OrderBy(r => (r.bounds.center - cam.transform.position).sqrMagnitude).Take(15))
            {
                Debug.Log($"[Diag] t={t} near {cam.name}: {PathOf(r.transform)} {r.GetType().Name} inFrustum={GeometryUtility.TestPlanesAABB(planes, r.bounds)} layerInMask={((cam.cullingMask >> r.gameObject.layer) & 1) == 1} visible={r.isVisible} shader={r.sharedMaterial?.shader?.name}");
            }
        }
        foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.isActiveAndEnabled && c.isRootCanvas))
        {
            Debug.Log($"[Diag] t={t} canvas={c.name} mode={c.renderMode} order={c.sortingOrder} cam={(c.worldCamera ? c.worldCamera.name : "-")}");
        }
        foreach (Graphic g in FindObjectsByType<Graphic>(FindObjectsSortMode.None).Where(g => g.isActiveAndEnabled && g.canvas))
        {
            Rect r = RectTransformUtility.PixelAdjustRect(g.rectTransform, g.canvas);
            Vector2 size = r.size * g.canvas.scaleFactor;
            var group = g.GetComponentInParent<CanvasGroup>();
            float alpha = g.color.a * (group ? group.alpha : 1f);
            if (size.x >= Screen.width * 0.9f && size.y >= Screen.height * 0.9f && alpha > 0.01f)
            {
                Debug.Log($"[Diag] t={t} FULLSCREEN {g.GetType().Name} path={PathOf(g.transform)} color={g.color} effAlpha={alpha:F2} shader={g.materialForRendering?.shader?.name}");
            }
        }
    }

    private static string PathOf(Transform t) => t.parent ? PathOf(t.parent) + "/" + t.name : t.name;

    private IEnumerator Shots()
    {
        foreach (float t in ShotTimes)
        {
            while (Time.realtimeSinceStartup < t)
            {
                yield return null;
            }
            yield return new WaitForEndOfFrame();
            string scene = SceneManager.GetActiveScene().name;
            if ((t >= 8f && t < 9f) || (t >= 35f && t < 36f)) Inventory(t);
            string file = System.IO.Path.Combine(outDir, $"shot_{t:00}s_{scene}.png");
            ScreenCapture.CaptureScreenshot(file);
            Debug.Log($"[Diag] screenshot {file}");
        }
        Debug.Log("[Diag] capture done");
    }
}
#endif
