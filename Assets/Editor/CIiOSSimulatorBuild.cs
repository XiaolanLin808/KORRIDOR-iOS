using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Callbacks;

public sealed class CIiOSSimulatorBuild : IPostprocessBuildWithReport
{
    private static bool simulatorBuildInProgress;

    public int callbackOrder => 1000;

    public void OnPostprocessBuild(BuildReport report)
    {
        var markerPath = Path.Combine(Directory.GetCurrentDirectory(), "Library", "ios-simulator-build-in-progress");
        if (simulatorBuildInProgress ||
            File.Exists(markerPath) ||
            report.summary.platform != BuildTarget.iOS ||
            report.summary.outputPath.Replace('\\', '/').Contains("build/iOS-Simulator"))
        {
            return;
        }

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

        simulatorBuildInProgress = true;
        File.WriteAllText(markerPath, "simulator build in progress");
        try
        {
            var simulatorReport = BuildPipeline.BuildPlayer(options);
            if (simulatorReport.summary.result != BuildResult.Succeeded)
            {
                throw new System.Exception($"iOS Simulator build failed: {simulatorReport.summary.result}");
            }
        }
        finally
        {
            File.Delete(markerPath);
            simulatorBuildInProgress = false;
        }
    }
}
