using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

// Command line builds: Unity -batchmode -quit -executeMethod Build.Web (or Windows, Mac, Linux)
public static class Build
{
    public static void Web() { Make(BuildTarget.WebGL, "web"); }
    public static void Windows() { Make(BuildTarget.StandaloneWindows64, "windows/SumoShooters.exe"); }
    public static void Mac() { Make(BuildTarget.StandaloneOSX, "mac/SumoShooters.app"); }
    public static void Linux() { Make(BuildTarget.StandaloneLinux64, "linux/SumoShooters.x86_64"); }

    static void Make(BuildTarget target, string path)
    {
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        BuildReport report = BuildPipeline.BuildPlayer(scenes, "Build/" + path, target, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Build failed: " + report.summary.result);
    }
}
