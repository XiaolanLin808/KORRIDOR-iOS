using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

// Exports the iOS Xcode project(s) for CI (GitHub Actions, Codemagic, CircleCI) and local Mac builds.
//   Unity -batchmode -quit -buildTarget iOS -executeMethod IosExport.Build
// Always exports the device project (Builds/iOS/Device). The Simulator project (Builds/iOS/Simulator),
// used only for the smoke-test screenshot, is exported when IOS_SIMULATOR=1: it roughly doubles
// export time, which matters on free CI minutes.
public static class IosExport
{
    public static void Build()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/iOS/Device",
            target = BuildTarget.iOS,
            options = BuildOptions.None
        };

        // A new CFBundleVersion per build: iOS can silently ignore an over-the-air install whose
        // version equals the copy already on the phone. IOS_BUILD_NUMBER is set by CI (run number).
        string buildNumber = Environment.GetEnvironmentVariable("IOS_BUILD_NUMBER");
        if (!string.IsNullOrEmpty(buildNumber) && int.TryParse(buildNumber, out _))
            UnityEditor.PlayerSettings.iOS.buildNumber = buildNumber;  // qualified: the game has its own PlayerSettings class

        SetIosSdkVersion(iOSSdkVersion.DeviceSDK);
        BuildAndCheck(options, "iOS device");

        if (Environment.GetEnvironmentVariable("IOS_SIMULATOR") == "1")
        {
            options.locationPathName = "Builds/iOS/Simulator";
            SetIosSdkVersion(iOSSdkVersion.SimulatorSDK);
            BuildAndCheck(options, "iOS Simulator");
        }
        else if (Directory.Exists("Builds/iOS/Simulator"))
        {
            Directory.Delete("Builds/iOS/Simulator", true);  // never package a stale Simulator build
        }
    }

    internal static void SetIosSdkVersion(iOSSdkVersion sdkVersion)
    {
        // PlayerSettings.iOS only compiles when iOS is the active build target (CI passes -buildTarget iOS),
        // so Windows editors without the iOS module still compile this file.
#if UNITY_IOS
        // Fully qualified: the game defines its own global PlayerSettings class.
        UnityEditor.PlayerSettings.iOS.sdkVersion = sdkVersion;
#else
        throw new InvalidOperationException("iOS builds need the iOS module and -buildTarget iOS.");
#endif
    }

    private static void BuildAndCheck(BuildPlayerOptions options, string label)
    {
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new Exception($"{label} project export failed: {report.summary.result}");
        }
        UnityEngine.Debug.Log($"{label} project exported: {report.summary.outputPath}");
    }
}
