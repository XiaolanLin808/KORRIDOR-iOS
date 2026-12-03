using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

// Laptop test build: a Windows development player with the KORRIDOR_DIAG capture
// script compiled in. Used to reproduce and fix rendering/boot problems before
// spending CircleCI credits on an iOS build.
// Usage: Unity.exe -batchmode -quit -projectPath . -buildTarget Win64
//        -executeMethod DiagWindowsBuild.Build -diagOut <dir>\KORRIDOR.exe -logFile <log>
public static class DiagWindowsBuild
{
    public static void Build()
    {
        string[] args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-diagOut");
        string output = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Builds/DiagWindows/KORRIDOR.exe";
        BuildReport report = BuildTo(output);
        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }

    // In-Editor entry (unity command script run / eval): never exits the Editor.
    public static string BuildInEditor(string output)
    {
        BuildReport report = BuildTo(output);
        return $"result={report.summary.result} errors={report.summary.totalErrors} seconds={report.summary.totalTime.TotalSeconds:F0} output={report.summary.outputPath}";
    }

    private static BuildReport BuildTo(string output)
    {
        var options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = output,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development,
            extraScriptingDefines = new[] { "KORRIDOR_DIAG" },
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        UnityEngine.Debug.Log($"[DiagBuild] result={report.summary.result} errors={report.summary.totalErrors} output={report.summary.outputPath}");
        return report;
    }
}
