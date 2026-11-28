using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ShaderErrors
{
    // Imports Assets/Shader and reports every shader compile message (error or warning).
    public static string Check()
    {
        AssetDatabase.ImportAsset("Assets/Shader", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        var sb = new StringBuilder();
        int bad = 0, total = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Shader", new[] { "Assets/Shader" }))
        {
            var sh = AssetDatabase.LoadAssetAtPath<Shader>(AssetDatabase.GUIDToAssetPath(guid));
            if (sh == null || !sh.name.StartsWith("Shader Graphs/") && !sh.name.StartsWith("TextMeshPro")) continue;
            total++;
            var msgs = ShaderUtil.GetShaderMessages(sh);
            var errs = msgs.Where(m => m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error).ToArray();
            if (errs.Length > 0 || !sh.isSupported)
            {
                bad++;
                sb.AppendLine($"{sh.name}: supported={sh.isSupported} errors={errs.Length} first={(errs.Length > 0 ? errs[0].message + " line " + errs[0].line : "-")}");
            }
        }
        return $"checked={total} bad={bad}\n{sb}";
    }
}
