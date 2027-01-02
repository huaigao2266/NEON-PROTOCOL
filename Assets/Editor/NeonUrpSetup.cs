#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// 中文注释：URP 正式配置器。
// 仓库此前只安装了 URP 包，没有 Pipeline Asset / Renderer Data，也没有写入
// GraphicsSettings 与 QualitySettings，实际仍走内置管线，材质状态不确定。
// 本脚本在编辑器加载和构建前生成真实资产并完成绑定；构建时校验失败直接报错，
// 不再生成粉色或过暗的异常 APK。
[InitializeOnLoad]
public static class NeonUrpSetup
{
    private const string SettingsFolder = "Assets/Settings";
    private const string RendererPath = SettingsFolder + "/NeonRenderer.asset";
    private const string PipelinePath = SettingsFolder + "/NeonURP.asset";
    private const string ArenaMaterialPath = "Assets/Resources/NeonArenaMaterial.mat";

    static NeonUrpSetup()
    {
        try { Ensure(false); }
        catch (Exception e) { Debug.LogError("NEON URP SETUP ERROR: " + e.Message); }
    }

    [MenuItem("NEON/配置 URP 管线")]
    public static void EnsureFromMenu()
    {
        Ensure(true);
    }

    public static void Ensure(bool failBuild)
    {
        Directory.CreateDirectory(SettingsFolder);

        UniversalRendererData rendererData =
            AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
        if (rendererData == null)
        {
            rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            rendererData.name = "NeonRenderer";
            AssetDatabase.CreateAsset(rendererData, RendererPath);
        }

        UniversalRenderPipelineAsset pipeline =
            AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
        if (pipeline == null)
        {
            // 中文注释：使用 URP 官方 Create API 生成带默认 Renderer 的管线资产。
            pipeline = UniversalRenderPipelineAsset.Create(rendererData);
            pipeline.name = "NeonURP";
            AssetDatabase.CreateAsset(pipeline, PipelinePath);
        }

        // 中文注释：移动端关闭 HDR、保留 SRP Batcher，阴影距离覆盖战斗场地。
        pipeline.supportsHDR = false;
        pipeline.shadowDistance = 60f;
        EditorUtility.SetDirty(rendererData);
        EditorUtility.SetDirty(pipeline);

        // 中文注释：Graphics 默认管线与每个 Quality 等级都绑定同一 URP 资产，
        // 避免某个质量等级回退到内置管线。
        GraphicsSettings.defaultRenderPipeline = pipeline;
        int originalQuality = QualitySettings.GetQualityLevel();
        try
        {
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }
        }
        finally
        {
            QualitySettings.SetQualityLevel(originalQuality, false);
        }

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        Shader urpUnlit = Shader.Find("Universal Render Pipeline/Unlit");
        if (urpLit == null || urpUnlit == null)
        {
            string message = "NEON URP ERROR: URP Lit/Unlit shader missing.";
            if (failBuild) throw new BuildFailedException(message);
            Debug.LogError(message);
            return;
        }

        // 中文注释：把 Resources 模板材质正式切到 URP Lit，构建时 Shader 随资产保留。
        Material arenaMaterial =
            AssetDatabase.LoadAssetAtPath<Material>(ArenaMaterialPath);
        if (arenaMaterial != null && arenaMaterial.shader != urpLit)
        {
            arenaMaterial.shader = urpLit;
            if (arenaMaterial.HasProperty("_BaseColor"))
                arenaMaterial.SetColor("_BaseColor", new Color(0.10f, 0.17f, 0.25f));
            if (arenaMaterial.HasProperty("_Smoothness"))
                arenaMaterial.SetFloat("_Smoothness", 0.38f);
            EditorUtility.SetDirty(arenaMaterial);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("NEON URP OK: Pipeline=" + PipelinePath +
                  ", Renderer=" + RendererPath +
                  ", Graphics/Quality 已绑定。");
    }
}

// 中文注释：构建前再次确保 URP 配置完整；失败时阻止异常包继续生成。
public class NeonUrpBuildPreprocessor : IPreprocessBuildWithReport
{
    public int callbackOrder => -90;

    public void OnPreprocessBuild(BuildReport report)
    {
        NeonUrpSetup.Ensure(true);
    }
}
#endif
