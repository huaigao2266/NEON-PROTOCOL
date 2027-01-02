using System.Collections.Generic;
using UnityEngine;

// 真模型骨骼动画驱动：模型本身带 Humanoid 骨骼但无动画片段时，
// 按根对象速度程序化摆动四肢与躯干，避免人物滑行或僵直。
// 只做小幅摆动并保留模型原始姿势，不冒充骨骼动画片段。
public class NeonRigAnimator : MonoBehaviour
{
    private struct BonePose
    {
        public Transform Bone;
        public Quaternion RestRotation;
        public float SwingAxis;   // 摆动方向符号
        public float SwingAmount; // 摆动幅度（度）
        public float PhaseOffset; // 相位偏移
    }

    private readonly List<BonePose> bones = new List<BonePose>();
    private readonly List<BonePose> armBones = new List<BonePose>();
    private Rigidbody rootBody;
    private Transform hips;
    private Vector3 hipsRestPosition;
    private float phase;
    private bool enemy;

    // 中文注释：由 GameBootstrap 在挂载真模型后调用，enemy 决定敌我色调已在外部处理。
    public void Configure(bool isEnemy)
    {
        enemy = isEnemy;
        rootBody = GetComponentInParent<Rigidbody>();
        phase = Random.Range(0f, Mathf.PI * 2f);
        CollectBones();
    }

    private void CollectBones()
    {
        bones.Clear();
        armBones.Clear();
        Transform[] all = GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < all.Length; i++)
        {
            string n = all[i].name.ToLowerInvariant();
            float amount = 0f;
            float sign = 1f;
            float offset = 0f;

            bool left = n.Contains("_l_") || n.Contains("left") || n.EndsWith("_l");
            bool right = n.Contains("_r_") || n.Contains("right") || n.EndsWith("_r");

            if (n.Contains("upperleg") || n.Contains("upleg") || n.Contains("thigh"))
            {
                amount = 26f;
                sign = left ? 1f : -1f;
            }
            else if (n.Contains("lowerleg") || n.Contains("leg") && !n.Contains("upper"))
            {
                amount = 14f;
                offset = 0.6f;
                sign = left ? -1f : 1f;
            }
            else if (n.Contains("upperarm") || n.Contains("arm") && !n.Contains("fore") && !n.Contains("lower"))
            {
                amount = 20f;
                sign = left ? -1f : 1f; // 手臂与同侧腿反相
            }
            else if (n.Contains("spine") || n.Contains("chest"))
            {
                amount = 4f;
                offset = 1.2f;
            }
            else if (n.Contains("hips") || n.Contains("pelvis"))
            {
                hips = all[i];
                hipsRestPosition = hips.localPosition;
                continue;
            }

            if (amount <= 0f)
                continue;

            BonePose pose = new BonePose
            {
                Bone = all[i],
                RestRotation = all[i].localRotation,
                SwingAxis = sign,
                SwingAmount = amount,
                PhaseOffset = offset
            };
            bones.Add(pose);
            if (n.Contains("upperarm") || (n.Contains("arm") && !n.Contains("fore") && !n.Contains("lower")))
                armBones.Add(pose);
        }

        Debug.Log("NEON RIG: 已绑定骨骼 " + bones.Count + " 根，识别上臂 " + armBones.Count + " 根（" +
            (enemy ? "敌人" : "玩家") + "），模型为带骨骼真模型。", this);
    }

    private void LateUpdate()
    {
        float speed = 0f;
        if (rootBody != null)
        {
            Vector3 v = rootBody.velocity;
            v.y = 0f;
            speed = v.magnitude;
        }

        float blend = Mathf.Clamp01(speed / 3f);
        phase += Time.deltaTime * (2f + speed * 1.6f);

        for (int i = 0; i < bones.Count; i++)
        {
            BonePose pose = bones[i];
            if (pose.Bone == null)
                continue;
            float angle = Mathf.Sin(phase + pose.PhaseOffset) *
                pose.SwingAmount * pose.SwingAxis * blend;
            // 呼吸式待机微动，静止时也不完全僵硬。
            angle += Mathf.Sin(Time.time * 1.7f + pose.PhaseOffset) * 1.2f;
            Quaternion restPose = pose.RestRotation;
            string boneName = pose.Bone.name.ToLowerInvariant();
            if (boneName.Contains("upperarm") ||
                (boneName.Contains("arm") && !boneName.Contains("fore") && !boneName.Contains("lower")))
            {
                // 让双臂从导入资源的 T Pose 向身体两侧自然下垂，再叠加跑步摆臂。
                float side = pose.SwingAxis < 0f ? -1f : 1f;
                restPose = restPose * Quaternion.AngleAxis(48f * side, Vector3.forward);
            }
            pose.Bone.localRotation = restPose *
                Quaternion.AngleAxis(angle, Vector3.right);
        }

        if (hips != null)
        {
            float bob = Mathf.Abs(Mathf.Sin(phase)) * 0.035f * blend;
            hips.localPosition = hipsRestPosition + Vector3.up * bob;
        }
    }
}
