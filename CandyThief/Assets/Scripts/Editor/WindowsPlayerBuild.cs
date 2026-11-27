using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WindowsPlayerBuild
{
    const string Version = "0.1.0";

    public static void Build()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string repoRoot = Directory.GetParent(projectRoot).FullName;
        string outDir = Path.Combine(repoRoot, "Dist", "Windows");
        string exePath = Path.Combine(outDir, "CandyThief.exe");
        string resultPath = Path.Combine(repoRoot, "Dist", "build-result.txt");
        Directory.CreateDirectory(outDir);

        PlayerSettings.bundleVersion = Version;
        PlayerSettings.defaultScreenWidth = 608;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.defaultIsNativeResolution = false;
        PlayerSettings.allowFullscreenSwitch = false;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        EditorUserBuildSettings.development = false;
        EditorUserBuildSettings.allowDebugging = false;
        EditorUserBuildSettings.connectProfiler = false;
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);

        var scenes = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled)
                scenes.Add(scene.path);
        }

        var options = new BuildPlayerOptions
        {
            scenes = scenes.ToArray(),
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        bool ok = report.summary.result == BuildResult.Succeeded;
        File.WriteAllText(
            resultPath,
            (ok ? "Succeeded" : "Failed")
            + " result=" + report.summary.result
            + " errors=" + report.summary.totalErrors
            + " size=" + report.summary.totalSize
            + Environment.NewLine
            + exePath);
        EditorApplication.Exit(ok ? 0 : 1);
    }
}
