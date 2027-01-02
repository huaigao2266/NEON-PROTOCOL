using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// 中文注释：真模型物化器。
// 模型来源：Broadside 2037「Free Anime VRChat Avatars: Cyberpunk Pack」CC0 1.0，
// 玩家 = Ramz #112（蓝发面罩），敌人 = Komodo #4372（红发面罩），均为带骨骼 FBX。
// GitHub 文本快照通道不能提交二进制 FBX/贴图，所以模型以 base64 文本存放在
// Assets/ModelData，编辑器加载/构建前由本脚本解码还原为真正的 FBX 与贴图文件，
// Unity 随后正常导入，GameBootstrap 通过 Resources/Characters/PlayerVisual 加载。
[InitializeOnLoad]
public static class NeonModelMaterializer
{
    // 中文注释：数据文件 -> 还原目标路径（相对项目根目录）。
    private static readonly string[,] Files =
    {
        { "Assets/ModelData/PlayerVisual.fbx.b64.txt",
          "Assets/Resources/Characters/PlayerVisual.fbx" },
        { "Assets/ModelData/PlayerVisual_Model_112_Mat1_Albedo_png.png.b64.txt",
          "Assets/Resources/Characters/PlayerVisual.fbm/Model_112_Mat1_Albedo_png.png" },
        { "Assets/ModelData/PlayerVisual_Model_112_Mat1_Emissive_png.png.b64.txt",
          "Assets/Resources/Characters/PlayerVisual.fbm/Model_112_Mat1_Emissive_png.png" },
        { "Assets/ModelData/PlayerVisual_Model_112_Mat2_Albedo_png.png.b64.txt",
          "Assets/Resources/Characters/PlayerVisual.fbm/Model_112_Mat2_Albedo_png.png" },
        { "Assets/ModelData/PlayerVisual_Model_112_Mat2_Emissive_png.png.b64.txt",
          "Assets/Resources/Characters/PlayerVisual.fbm/Model_112_Mat2_Emissive_png.png" },
        { "Assets/ModelData/EnemyVisual.fbx.b64.txt",
          "Assets/Resources/Characters/EnemyVisual.fbx" },
        { "Assets/ModelData/EnemyVisual_Model_4372_Mat1_Albedo_png.png.b64.txt",
          "Assets/Resources/Characters/EnemyVisual.fbm/Model_4372_Mat1_Albedo_png.png" },
        { "Assets/ModelData/EnemyVisual_Model_4372_Mat1_Emissive_png.png.b64.txt",
          "Assets/Resources/Characters/EnemyVisual.fbm/Model_4372_Emissive_png.png" },
        { "Assets/ModelData/EnemyVisual_Model_4372_Mat2_Albedo_png.png.b64.txt",
          "Assets/Resources/Characters/EnemyVisual.fbm/Model_4372_Mat2_Albedo_png.png" },
        { "Assets/ModelData/EnemyVisual_Model_4372_Mat2_Emissive_png.png.b64.txt",
          "Assets/Resources/Characters/EnemyVisual.fbm/Model_4372_Mat2_Emissive_png.png" },
    };

    static NeonModelMaterializer()
    {
        // 中文注释：编辑器加载时立即物化（云端批处理不保证 delayCall 执行）；
        // 已存在且大小一致则跳过，避免导入循环。delayCall 再补一次兜底。
        try { Materialize(); }
        catch (Exception e) { Debug.LogError("NEON MODEL MATERIALIZE ERROR: " + e.Message); }
        EditorApplication.delayCall += () => Materialize();
    }

    [MenuItem("NEON/物化真模型 FBX")]
    public static void MaterializeMenu()
    {
        Materialize();
    }

    public static void Materialize()
    {
        bool changed = false;
        for (int i = 0; i < Files.GetLength(0); i++)
        {
            string dataPath = Files[i, 0];
            string targetPath = Files[i, 1];
            if (!File.Exists(dataPath))
            {
                Debug.LogError("NEON MODEL DATA MISSING: " + dataPath);
                continue;
            }

            string base64 = File.ReadAllText(dataPath)
                .Replace("\r", string.Empty)
                .Replace("\n", string.Empty)
                .Replace(" ", string.Empty);
            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(base64);
            }
            catch (Exception e)
            {
                Debug.LogError("NEON MODEL DECODE FAILED: " + dataPath + " " + e.Message);
                continue;
            }

            if (File.Exists(targetPath) &&
                new FileInfo(targetPath).Length == bytes.Length)
            {
                continue; // 中文注释：已物化且大小一致，跳过。
            }

            string dir = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllBytes(targetPath, bytes);
            changed = true;
            Debug.Log("NEON MODEL MATERIALIZED: " + targetPath +
                      " (" + bytes.Length + " bytes)");
        }

        if (changed)
        {
            // 中文注释：刷新资产数据库，让 Unity 导入刚还原的 FBX 与贴图。
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("NEON MODEL MATERIALIZE DONE");
        }
    }
}

// 中文注释：构建前再物化一次，确保云端构建包含真模型。
public class NeonModelBuildPreprocessor : IPreprocessBuildWithReport
{
    public int callbackOrder => -100;

    public void OnPreprocessBuild(BuildReport report)
    {
        NeonModelMaterializer.Materialize();
    }
}
