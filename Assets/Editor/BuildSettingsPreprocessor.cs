#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>中文注释：构建前设置产品名、横屏与 Android 目标版本，消除兼容弹窗。</summary>
public class BuildSettingsPreprocessor : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;
    public void OnPreprocessBuild(BuildReport report)
    {
        PlayerSettings.companyName = "NEON";
        PlayerSettings.productName = "NEON PROTOCOL";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.neon.protocol");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)33; // 中文注释：Unity 2022.3 无 AndroidApiLevel33 枚举，用数值转换保留 API 33
    }
}
#endif
