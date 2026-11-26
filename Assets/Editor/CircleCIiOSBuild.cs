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

        SetIosSdkVersion(iOSSdkVersion.DeviceSDK);
        BuildAndCheck(options, "iOS device");

        options.locationPathName = "Builds/iOS/Simulator";
        SetIosSdkVersion(iOSSdkVersion.SimulatorSDK);
        BuildAndCheck(options, "iOS Simulator");

        Directory.CreateDirectory("Builds/iOS/CircleCI");
        File.Copy("scripts/ci/package-ios.sh", "Builds/iOS/CircleCI/package-ios.sh", true);
    }

    internal static void SetIosSdkVersion(iOSSdkVersion sdkVersion)
    {
#pragma warning disable CS0618
        PlayerSettings.SetPropertyInt("iPhoneSdkVersion", (int)sdkVersion, BuildTargetGroup.iOS);
#pragma warning restore CS0618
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
