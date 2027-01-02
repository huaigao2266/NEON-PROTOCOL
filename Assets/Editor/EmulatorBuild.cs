#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>中文注释：专供 GitHub Actions 安卓模拟器测试的 x86_64 构建入口，真机包仍走默认架构。</summary>
public static class EmulatorBuild
{
    public static void Build()
    {
        // 中文注释：x86_64 必须使用 IL2CPP 脚本后端。
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.X86_64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)33;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.neon.protocol");
        PlayerSettings.productName = "NEON PROTOCOL";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0) throw new Exception("中文注释：没有启用的构建场景");
        Directory.CreateDirectory("build/Android");
        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "build/Android/NEON_PROTOCOL.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"中文注释：模拟器包构建结果 {report.summary.result}，错误 {report.summary.totalErrors}");
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("中文注释：模拟器包构建失败");
    }
}
#endif
