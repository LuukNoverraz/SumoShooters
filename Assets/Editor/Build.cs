using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

// Command line builds: Unity -batchmode -quit -executeMethod Build.Web (or Windows, Mac, Linux, Android)
public static class Build
{
    public static void Web() { Make(BuildTarget.WebGL, "web"); }
    public static void Windows() { Make(BuildTarget.StandaloneWindows64, "windows/SumoShooters.exe"); }
    public static void Mac() { Make(BuildTarget.StandaloneOSX, "mac/SumoShooters.app"); }
    public static void Linux() { Make(BuildTarget.StandaloneLinux64, "linux/SumoShooters.x86_64"); }

    // Newer phones only run 64-bit apps, and those need IL2CPP
    public static void Android()
    {
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel19;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)29;
        PlayerSettings.Android.bundleVersionCode = 2;
        PlayerSettings.Android.maxAspectRatio = 2.4f;
        PlayerSettings.Android.renderOutsideSafeArea = false;
        PlayerSettings.Android.androidIsGame = true;
        PlayerSettings.Android.androidTVCompatibility = false;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        EditorUserBuildSettings.buildAppBundle = false;
        Make(BuildTarget.Android, "android/SumoShooters.apk");
    }

    static void Make(BuildTarget target, string path)
    {
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        BuildReport report = BuildPipeline.BuildPlayer(scenes, "Build/" + path, target, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Build failed: " + report.summary.result);
    }
}
