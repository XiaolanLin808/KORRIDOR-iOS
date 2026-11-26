using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class CIiOSSimulatorBuild
{
    public static void Build()
    {
        UnityEditor.PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;
        var scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "build/iOS-Simulator",
            target = BuildTarget.iOS,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new System.Exception($"iOS Simulator build failed: {report.summary.result}");
        }
    }
}
