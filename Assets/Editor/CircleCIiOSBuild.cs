using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class CircleCIiOSBuild
{
    public static void Build()
    {
        var scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/iOS/Device",
            target = BuildTarget.iOS,
            options = BuildOptions.None
        };

        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        BuildAndCheck(options, "iOS device");

        options.locationPathName = "Builds/iOS/Simulator";
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;
        BuildAndCheck(options, "iOS Simulator");

        Directory.CreateDirectory("Builds/iOS/CircleCI");
        File.Copy("scripts/ci/package-ios.sh", "Builds/iOS/CircleCI/package-ios.sh", true);
    }

    private static void BuildAndCheck(BuildPlayerOptions options, string label)
    {
        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new Exception($"{label} project export failed: {report.summary.result}");
        }
        UnityEngine.Debug.Log($"{label} project exported: {report.summary.outputPath}");
    }
}
