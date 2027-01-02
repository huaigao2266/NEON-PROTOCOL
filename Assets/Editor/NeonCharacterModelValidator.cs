using UnityEditor;
using UnityEngine;

// 构建前校验真模型资源：确认玩家/敌人模型已导入且带骨骼蒙皮。
// 模型缺失时只警告并保留程序化外观兜底，不把概念图冒充模型。
[InitializeOnLoad]
public static class NeonCharacterModelValidator
{
    static NeonCharacterModelValidator()
    {
        EditorApplication.delayCall += Validate;
    }

    private static void Validate()
    {
        ValidateOne("Characters/PlayerVisual", "玩家");
        ValidateOne("Characters/EnemyVisual", "敌人");
    }

    private static void ValidateOne(string resourcePath, string label)
    {
        GameObject model = Resources.Load<GameObject>(resourcePath);
        if (model == null)
        {
            Debug.LogWarning("NEON MODEL MISSING: " + label + "模型未导入 Resources/" +
                resourcePath + "，当前使用程序化外观兜底。");
            return;
        }

        SkinnedMeshRenderer[] skinned =
            model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        int boneCount = 0;
        for (int i = 0; i < skinned.Length; i++)
            boneCount += skinned[i].bones != null ? skinned[i].bones.Length : 0;

        if (skinned.Length == 0 || boneCount == 0)
        {
            Debug.LogError("NEON MODEL INVALID: " + label + "模型没有骨骼蒙皮，不能作为可动画角色。");
            return;
        }

        Debug.Log("NEON MODEL OK: " + label + "模型已导入，蒙皮网格 " +
            skinned.Length + " 个，骨骼引用 " + boneCount + " 根。");
    }
}
