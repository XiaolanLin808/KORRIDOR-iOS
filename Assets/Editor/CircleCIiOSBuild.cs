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
        // PlayerSettings.iOS only exists when the iOS module is installed and iOS is the
        // active target (CI runs with -buildTarget iOS). Guarding it lets editors without
        // the iOS module (the Windows test machine) still compile the editor scripts.
#if UNITY_IOS
        // Fully qualified: the game defines its own global PlayerSettings class.
        UnityEditor.PlayerSettings.iOS.sdkVersion = sdkVersion;
#else
        throw new InvalidOperationException("iOS builds need the iOS module and -buildTarget iOS.");
#endif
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
