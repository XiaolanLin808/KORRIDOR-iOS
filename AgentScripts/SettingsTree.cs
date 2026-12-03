using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class SettingsTree
{
    public static string Run(string scenePath)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
        var sb = new StringBuilder();
        try
        {
            var ui = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SettingsUI>(true)).First();
            var t = (Toggle)new SerializedObject(ui).FindProperty("toggle_inventory").objectReferenceValue;
            Transform row = t.transform;
            sb.AppendLine("toggle path: " + Path(t.transform));
            Transform p = t.transform.parent;
            for (int up = 0; up < 3 && p != null; up++, p = p.parent)
            {
                sb.AppendLine($"-- parent {Path(p)} layout={(p.GetComponent<LayoutGroup>()?.GetType().Name ?? "none")} children={p.childCount}");
                foreach (Transform c in p)
                {
                    var rt = (RectTransform)c;
                    var txt = c.GetComponentInChildren<TMPro.TextMeshProUGUI>(true);
                    sb.AppendLine($"   {c.name} active={c.gameObject.activeSelf} pos={rt.anchoredPosition} size={rt.sizeDelta} text='{txt?.text}'");
                }
            }
        }
        finally { EditorSceneManager.CloseScene(scene, true); }
        return sb.ToString();
    }
    static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
}
