using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

// 第一阶段程序化美术：按概念图生成分层装甲人物、四类敌人与无人机。
// 全部几何体与材质均由本项目代码生成，不使用付费或来源不明的外部资产。
public enum NeonCharacterKind
{
    Player,
    NormalEnemy,
    HeavyEnemy,
    FastEnemy,
    Drone
}

public class NeonCharacterVisual : MonoBehaviour
{
    private NeonCharacterKind kind;
    private Transform visualRoot;
    private Transform leftArm;
    private Transform rightArm;
    private Transform leftLeg;
    private Transform rightLeg;
    private Transform torso;
    private Transform droneRing;
    private Transform energyCore;
    private Rigidbody body;
    private float phase;
    private Vector3 baseLocalPosition;

    public NeonCharacterKind Kind => kind;

    public void Build(NeonCharacterKind characterKind)
    {
        kind = characterKind;
        body = GetComponent<Rigidbody>();
        phase = Random.Range(0f, Mathf.PI * 2f);

        // 隐藏旧灰盒外观，保留根对象上的碰撞体、生命、AI、武器与技能逻辑。
        Renderer[] oldRenderers = GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < oldRenderers.Length; i++)
            oldRenderers[i].enabled = false;

        GameObject rootObject = new GameObject("NeonVisual_" + kind);
        rootObject.transform.SetParent(transform, false);
        visualRoot = rootObject.transform;
        baseLocalPosition = visualRoot.localPosition;

        if (kind == NeonCharacterKind.Drone)
            BuildDrone();
        else
            BuildHumanoid();
    }

    private void Update()
    {
        if (visualRoot == null)
            return;

        float speed = body != null ? new Vector3(body.velocity.x, 0f, body.velocity.z).magnitude : 0f;
        float movement = Mathf.Clamp01(speed / 4f);
        float time = Time.time * (kind == NeonCharacterKind.FastEnemy ? 11f : 8f) + phase;
        float swing = Mathf.Sin(time) * 34f * movement;

        if (leftArm != null) leftArm.localRotation = Quaternion.Euler(swing, 0f, -7f);
        if (rightArm != null) rightArm.localRotation = Quaternion.Euler(-swing * 0.55f, 0f, 7f);
        if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
        if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
        if (torso != null)
            torso.localRotation = Quaternion.Euler(Mathf.Sin(time * 2f) * 2.5f * movement, Mathf.Sin(time) * 4f * movement, 0f);

        float hover = kind == NeonCharacterKind.Drone
            ? 0.55f + Mathf.Sin(Time.time * 3.2f + phase) * 0.09f
            : Mathf.Abs(Mathf.Sin(time)) * 0.045f * movement;
        visualRoot.localPosition = baseLocalPosition + Vector3.up * hover;

        if (droneRing != null)
            droneRing.Rotate(0f, 130f * Time.deltaTime, 0f, Space.Self);
        if (energyCore != null)
        {
            float pulse = 1f + Mathf.Sin(Time.time * 5f + phase) * 0.08f;
            energyCore.localScale = Vector3.one * pulse;
        }
    }

    private void BuildHumanoid()
    {
        bool player = kind == NeonCharacterKind.Player;
        bool heavy = kind == NeonCharacterKind.HeavyEnemy;
        bool fast = kind == NeonCharacterKind.FastEnemy;

        Color armor = player ? Hex(0x10243d) : Hex(0x2a1118);
        Color armorLight = player ? Hex(0x1d4b73) : Hex(0x5c1722);
        Color dark = Hex(0x080d16);
        Color cloth = player ? Hex(0x17263c) : Hex(0x1c1016);
        Color glow = player ? Hex(0x20e6ff) : Hex(0xff2038);
        Color glowSoft = player ? Hex(0x0b7ea8) : Hex(0xa80f25);
        Color skin = Hex(0xf2c9a4);
        float bulk = heavy ? 1.28f : fast ? 0.82f : 1f;
        float height = heavy ? 1.08f : fast ? 0.96f : 1f;

        visualRoot.localScale = new Vector3(bulk, height, bulk);

        // 躯干枢轴：胸甲、腹甲、腰带与背部能量核心分层制作。
        torso = Pivot(visualRoot, "TorsoPivot", new Vector3(0f, 0.02f, 0f));
        Part(torso, "PelvisArmor", PrimitiveType.Cube, new Vector3(0f, -0.22f, 0f), new Vector3(0.46f, 0.24f, 0.32f), cloth, 0.25f);
        Part(torso, "Belt", PrimitiveType.Cube, new Vector3(0f, -0.08f, 0.01f), new Vector3(0.52f, 0.11f, 0.36f), dark, 0.45f);
        Part(torso, "BeltCore", PrimitiveType.Cube, new Vector3(0f, -0.08f, 0.2f), new Vector3(0.16f, 0.07f, 0.035f), glow, 0.1f, true);
        Part(torso, "Abdomen", PrimitiveType.Cube, new Vector3(0f, 0.08f, 0f), new Vector3(0.44f, 0.28f, 0.3f), cloth, 0.2f);
        Part(torso, "ChestArmor", PrimitiveType.Cube, new Vector3(0f, 0.34f, 0f), new Vector3(0.62f, 0.42f, 0.38f), armor, 0.55f);
        Part(torso, "LeftPectoral", PrimitiveType.Cube, new Vector3(-0.17f, 0.4f, 0.205f), new Vector3(0.27f, 0.27f, 0.055f), armorLight, 0.6f, false, new Vector3(0f, 0f, -7f));
        Part(torso, "RightPectoral", PrimitiveType.Cube, new Vector3(0.17f, 0.4f, 0.205f), new Vector3(0.27f, 0.27f, 0.055f), armorLight, 0.6f, false, new Vector3(0f, 0f, 7f));
        Part(torso, "ChestLight", PrimitiveType.Cube, new Vector3(0f, 0.37f, 0.245f), new Vector3(0.09f, 0.24f, 0.03f), glow, 0.1f, true);
        Part(torso, "Collar", PrimitiveType.Cylinder, new Vector3(0f, 0.58f, -0.02f), new Vector3(0.42f, 0.12f, 0.42f), dark, 0.35f);

        // 背包与发光核心是俯视镜头下最容易识别的概念图特征。
        Part(torso, "Backpack", PrimitiveType.Cube, new Vector3(0f, 0.34f, -0.28f), new Vector3(0.46f, 0.52f, 0.18f), armor, 0.55f);
        GameObject core = Part(torso, "BackEnergyCore", PrimitiveType.Cube, new Vector3(0f, 0.38f, -0.39f), new Vector3(0.24f, 0.3f, 0.045f), glow, 0.1f, true);
        energyCore = core.transform;
        Part(torso, "BackLightLeft", PrimitiveType.Cube, new Vector3(-0.17f, 0.16f, -0.39f), new Vector3(0.05f, 0.2f, 0.04f), glowSoft, 0.1f, true);
        Part(torso, "BackLightRight", PrimitiveType.Cube, new Vector3(0.17f, 0.16f, -0.39f), new Vector3(0.05f, 0.2f, 0.04f), glowSoft, 0.1f, true);

        BuildHead(torso, player, armor, dark, glow, skin);
        leftArm = BuildArm(torso, -1f, armor, armorLight, dark, glow, heavy, fast, player);
        rightArm = BuildArm(torso, 1f, armor, armorLight, dark, glow, heavy, fast, player);
        leftLeg = BuildLeg(visualRoot, -1f, armor, cloth, dark, glow, heavy, fast);
        rightLeg = BuildLeg(visualRoot, 1f, armor, cloth, dark, glow, heavy, fast);

        if (heavy)
            BuildHeavyShield(leftArm, armor, dark, glow);
        else if (fast)
        {
            BuildBlade(leftArm, glow);
            BuildBlade(rightArm, glow);
        }
        else
            BuildGun(rightArm, armor, dark, glow, player);
    }

    private void BuildHead(Transform parent, bool player, Color armor, Color dark, Color glow, Color skin)
    {
        Transform head = Pivot(parent, "HeadPivot", new Vector3(0f, 0.72f, 0.01f));
        Part(head, "Neck", PrimitiveType.Cylinder, new Vector3(0f, -0.1f, 0f), new Vector3(0.18f, 0.14f, 0.18f), dark, 0.2f);
        Part(head, "Face", PrimitiveType.Sphere, new Vector3(0f, 0.08f, 0.01f), new Vector3(0.36f, 0.42f, 0.36f), player ? skin : dark, 0.15f);

        if (player)
        {
            // 玩家：黑色碎发、青蓝发光面罩与兜帽轮廓。
            Part(head, "Mask", PrimitiveType.Cube, new Vector3(0f, -0.015f, 0.17f), new Vector3(0.3f, 0.2f, 0.09f), Hex(0x0a2038), 0.45f, false, new Vector3(-8f, 0f, 0f));
            Part(head, "MaskLight", PrimitiveType.Cube, new Vector3(0f, -0.045f, 0.225f), new Vector3(0.24f, 0.035f, 0.025f), glow, 0.1f, true);
            Part(head, "LeftEye", PrimitiveType.Cube, new Vector3(-0.085f, 0.13f, 0.185f), new Vector3(0.075f, 0.025f, 0.02f), glow, 0.1f, true);
            Part(head, "RightEye", PrimitiveType.Cube, new Vector3(0.085f, 0.13f, 0.185f), new Vector3(0.075f, 0.025f, 0.02f), glow, 0.1f, true);
            Part(head, "HairCap", PrimitiveType.Sphere, new Vector3(0f, 0.22f, -0.025f), new Vector3(0.42f, 0.3f, 0.42f), Hex(0x101827), 0.1f);
            for (int i = 0; i < 9; i++)
            {
                float angle = -70f + i * 17.5f;
                float rad = angle * Mathf.Deg2Rad;
                Vector3 pos = new Vector3(Mathf.Sin(rad) * 0.17f, 0.34f + Mathf.Cos(rad) * 0.035f, Mathf.Cos(rad) * 0.08f);
                Part(head, "HairSpike" + i, PrimitiveType.Cube, pos, new Vector3(0.09f, 0.28f, 0.09f), Hex(0x142238), 0.1f, false,
                    new Vector3(-18f + Mathf.Abs(angle) * 0.12f, 0f, -angle * 0.55f));
            }
            Part(head, "HoodBack", PrimitiveType.Sphere, new Vector3(0f, 0.02f, -0.17f), new Vector3(0.46f, 0.42f, 0.24f), Hex(0x26364d), 0.15f);
        }
        else
        {
            // 敌人：全覆式头盔与红色横向光学眼。
            Part(head, "HelmetShell", PrimitiveType.Sphere, new Vector3(0f, 0.12f, -0.015f), new Vector3(0.43f, 0.45f, 0.43f), armor, 0.65f);
            Part(head, "FacePlate", PrimitiveType.Cube, new Vector3(0f, 0.02f, 0.17f), new Vector3(0.32f, 0.28f, 0.1f), dark, 0.55f, false, new Vector3(-6f, 0f, 0f));
            Part(head, "OpticVisor", PrimitiveType.Cube, new Vector3(0f, 0.13f, 0.235f), new Vector3(0.29f, 0.055f, 0.03f), glow, 0.1f, true);
            Part(head, "HelmetCrest", PrimitiveType.Cube, new Vector3(0f, 0.35f, -0.02f), new Vector3(0.08f, 0.16f, 0.34f), glow, 0.2f, true, new Vector3(-12f, 0f, 0f));
            Part(head, "LeftEarGuard", PrimitiveType.Cube, new Vector3(-0.21f, 0.05f, 0f), new Vector3(0.07f, 0.22f, 0.24f), armor, 0.6f);
            Part(head, "RightEarGuard", PrimitiveType.Cube, new Vector3(0.21f, 0.05f, 0f), new Vector3(0.07f, 0.22f, 0.24f), armor, 0.6f);
        }
    }

    private Transform BuildArm(Transform parent, float side, Color armor, Color armorLight, Color dark, Color glow, bool heavy, bool fast, bool player)
    {
        string prefix = side < 0f ? "Left" : "Right";
        Transform shoulder = Pivot(parent, prefix + "ArmPivot", new Vector3(side * 0.39f, 0.5f, 0f));
        float pauldron = heavy ? 0.42f : fast ? 0.27f : 0.34f;
        Part(shoulder, prefix + "Pauldron", PrimitiveType.Sphere, new Vector3(side * 0.08f, 0.02f, 0f), new Vector3(pauldron, pauldron * 0.82f, pauldron), armorLight, 0.65f);
        Part(shoulder, prefix + "PauldronLight", PrimitiveType.Cube, new Vector3(side * 0.1f, 0.12f, 0.13f), new Vector3(0.2f, 0.035f, 0.04f), glow, 0.1f, true, new Vector3(0f, side * 18f, side * -12f));
        Part(shoulder, prefix + "UpperArm", PrimitiveType.Capsule, new Vector3(side * 0.1f, -0.24f, 0f), new Vector3(0.19f, 0.3f, 0.19f), dark, 0.3f);
        Part(shoulder, prefix + "ElbowGuard", PrimitiveType.Sphere, new Vector3(side * 0.11f, -0.43f, 0.01f), new Vector3(0.19f, 0.19f, 0.19f), armor, 0.55f);

        Transform forearm = Pivot(shoulder, prefix + "ForearmPivot", new Vector3(side * 0.11f, -0.45f, 0.02f));
        forearm.localRotation = Quaternion.Euler(player || !fast ? -58f : -18f, 0f, side * 5f);
        Part(forearm, prefix + "ForearmArmor", PrimitiveType.Cube, new Vector3(0f, -0.17f, 0f), new Vector3(0.22f, 0.36f, 0.24f), armor, 0.6f);
        Part(forearm, prefix + "ForearmLight", PrimitiveType.Cube, new Vector3(side * 0.12f, -0.17f, 0.02f), new Vector3(0.025f, 0.24f, 0.05f), glow, 0.1f, true);
        Part(forearm, prefix + "Hand", PrimitiveType.Cube, new Vector3(0f, -0.4f, 0.02f), new Vector3(0.17f, 0.18f, 0.18f), dark, 0.35f);
        return shoulder;
    }

    private Transform BuildLeg(Transform parent, float side, Color armor, Color cloth, Color dark, Color glow, bool heavy, bool fast)
    {
        string prefix = side < 0f ? "Left" : "Right";
        Transform hip = Pivot(parent, prefix + "LegPivot", new Vector3(side * 0.17f, -0.22f, 0f));
        Part(hip, prefix + "Thigh", PrimitiveType.Capsule, new Vector3(0f, -0.2f, 0f), new Vector3(heavy ? 0.27f : 0.22f, 0.3f, 0.24f), cloth, 0.25f);
        Part(hip, prefix + "ThighPlate", PrimitiveType.Cube, new Vector3(0f, -0.2f, 0.13f), new Vector3(0.2f, 0.32f, 0.045f), armor, 0.55f);
        Part(hip, prefix + "KneePad", PrimitiveType.Sphere, new Vector3(0f, -0.43f, 0.06f), new Vector3(0.2f, 0.2f, 0.16f), armor, 0.6f);
        Part(hip, prefix + "ShinArmor", PrimitiveType.Cube, new Vector3(0f, -0.62f, 0.02f), new Vector3(0.21f, 0.34f, 0.23f), armor, 0.6f);
        Part(hip, prefix + "ShinLight", PrimitiveType.Cube, new Vector3(0f, -0.62f, 0.145f), new Vector3(0.045f, 0.24f, 0.025f), glow, 0.1f, true);
        Part(hip, prefix + "Boot", PrimitiveType.Cube, new Vector3(0f, -0.86f, 0.08f), new Vector3(0.23f, 0.15f, 0.38f), dark, 0.45f);
        Part(hip, prefix + "BootLight", PrimitiveType.Cube, new Vector3(0f, -0.91f, 0.25f), new Vector3(0.18f, 0.035f, 0.035f), glow, 0.1f, true);
        return hip;
    }

    private void BuildGun(Transform rightArm, Color armor, Color dark, Color glow, bool player)
    {
        Transform forearm = rightArm.Find("RightForearmPivot");
        Transform gun = Pivot(forearm, player ? "PlayerEnergyRifle" : "EnemyRifle", new Vector3(0f, -0.42f, 0.08f));
        gun.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Part(gun, "Receiver", PrimitiveType.Cube, new Vector3(0f, 0f, 0.12f), new Vector3(0.13f, 0.18f, 0.58f), dark, 0.65f);
        Part(gun, "Barrel", PrimitiveType.Cylinder, new Vector3(0f, 0.025f, 0.52f), new Vector3(0.07f, 0.34f, 0.07f), armor, 0.75f, false, new Vector3(90f, 0f, 0f));
        Part(gun, "EnergyCell", PrimitiveType.Cube, new Vector3(0f, -0.02f, 0.18f), new Vector3(0.15f, 0.08f, 0.3f), glow, 0.1f, true);
        Part(gun, "Magazine", PrimitiveType.Cube, new Vector3(0f, -0.17f, 0.05f), new Vector3(0.1f, 0.24f, 0.15f), armor, 0.55f, false, new Vector3(12f, 0f, 0f));
        Part(gun, "Sight", PrimitiveType.Cube, new Vector3(0f, 0.15f, 0.08f), new Vector3(0.07f, 0.1f, 0.2f), dark, 0.6f);
        Part(gun, "MuzzleGlow", PrimitiveType.Cube, new Vector3(0f, 0.025f, 0.72f), new Vector3(0.09f, 0.09f, 0.05f), glow, 0.1f, true);
    }

    private void BuildHeavyShield(Transform leftArm, Color armor, Color dark, Color glow)
    {
        Transform forearm = leftArm.Find("LeftForearmPivot");
        Transform shield = Pivot(forearm, "HeavyEnergyShield", new Vector3(-0.18f, -0.35f, 0.22f));
        shield.localRotation = Quaternion.Euler(58f, -8f, 0f);
        Part(shield, "ShieldPlate", PrimitiveType.Cube, Vector3.zero, new Vector3(0.58f, 0.95f, 0.09f), armor, 0.7f);
        Part(shield, "ShieldInner", PrimitiveType.Cube, new Vector3(0f, 0f, 0.055f), new Vector3(0.44f, 0.78f, 0.035f), dark, 0.6f);
        Part(shield, "ShieldLightVertical", PrimitiveType.Cube, new Vector3(0f, 0f, 0.09f), new Vector3(0.07f, 0.68f, 0.03f), glow, 0.1f, true);
        Part(shield, "ShieldLightHorizontal", PrimitiveType.Cube, new Vector3(0f, 0.12f, 0.09f), new Vector3(0.34f, 0.055f, 0.03f), glow, 0.1f, true);
    }

    private void BuildBlade(Transform arm, Color glow)
    {
        bool left = arm.name.StartsWith("Left");
        Transform forearm = arm.Find(left ? "LeftForearmPivot" : "RightForearmPivot");
        Transform blade = Pivot(forearm, left ? "LeftEnergyBlade" : "RightEnergyBlade", new Vector3(0f, -0.46f, 0.03f));
        Part(blade, "BladeHandle", PrimitiveType.Cylinder, new Vector3(0f, -0.05f, 0f), new Vector3(0.07f, 0.16f, 0.07f), Hex(0x160b10), 0.65f);
        Part(blade, "BladeEdge", PrimitiveType.Cube, new Vector3(0f, -0.48f, 0f), new Vector3(0.035f, 0.78f, 0.13f), glow, 0.1f, true, new Vector3(0f, 0f, left ? -7f : 7f));
    }

    private void BuildDrone()
    {
        Color armor = Hex(0x2a1118);
        Color dark = Hex(0x0b0d14);
        Color glow = Hex(0xff2038);
        torso = Pivot(visualRoot, "DroneBody", new Vector3(0f, 0.08f, 0f));
        Part(torso, "DroneShell", PrimitiveType.Sphere, Vector3.zero, new Vector3(0.72f, 0.58f, 0.72f), armor, 0.75f);
        Part(torso, "DroneFace", PrimitiveType.Sphere, new Vector3(0f, 0f, 0.24f), new Vector3(0.52f, 0.44f, 0.3f), dark, 0.65f);
        GameObject core = Part(torso, "DroneEyeCore", PrimitiveType.Sphere, new Vector3(0f, 0f, 0.43f), new Vector3(0.28f, 0.28f, 0.16f), glow, 0.1f, true);
        energyCore = core.transform;
        Part(torso, "DroneEyeRing", PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.4f), new Vector3(0.42f, 0.05f, 0.42f), dark, 0.7f, false, new Vector3(90f, 0f, 0f));

        droneRing = Pivot(torso, "DroneRotatingRing", Vector3.zero);
        for (int i = 0; i < 4; i++)
        {
            float angle = i * 90f + 45f;
            float rad = angle * Mathf.Deg2Rad;
            Vector3 pos = new Vector3(Mathf.Cos(rad) * 0.55f, 0.08f, Mathf.Sin(rad) * 0.55f);
            Part(droneRing, "DroneWing" + i, PrimitiveType.Cube, pos, new Vector3(0.42f, 0.07f, 0.18f), armor, 0.7f, false, new Vector3(0f, -angle, i % 2 == 0 ? 18f : -18f));
            Part(droneRing, "DroneWingLight" + i, PrimitiveType.Cube, pos + Vector3.up * 0.045f, new Vector3(0.3f, 0.025f, 0.045f), glow, 0.1f, true, new Vector3(0f, -angle, 0f));
        }
        Part(torso, "DroneAntenna", PrimitiveType.Cylinder, new Vector3(0f, 0.42f, -0.08f), new Vector3(0.035f, 0.28f, 0.035f), dark, 0.6f, false, new Vector3(-18f, 0f, 0f));
        Part(torso, "DroneAntennaLight", PrimitiveType.Sphere, new Vector3(0f, 0.58f, -0.13f), new Vector3(0.09f, 0.09f, 0.09f), glow, 0.1f, true);
    }

    private Transform Pivot(Transform parent, string pivotName, Vector3 localPosition)
    {
        GameObject pivot = new GameObject(pivotName);
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = localPosition;
        return pivot.transform;
    }

    private GameObject Part(Transform parent, string partName, PrimitiveType type, Vector3 localPosition,
        Vector3 localScale, Color color, float metallic)
    {
        return Part(parent, partName, type, localPosition, localScale, color, metallic, false, Vector3.zero);
    }

    private GameObject Part(Transform parent, string partName, PrimitiveType type, Vector3 localPosition,
        Vector3 localScale, Color color, float metallic, bool emissive)
    {
        return Part(parent, partName, type, localPosition, localScale, color, metallic, emissive, Vector3.zero);
    }

    private GameObject Part(Transform parent, string partName, PrimitiveType type, Vector3 localPosition,
        Vector3 localScale, Color color, float metallic, bool emissive, Vector3 eulerAngles)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = Quaternion.Euler(eulerAngles);
        part.transform.localScale = localScale;

        Collider collider = part.GetComponent<Collider>();
        if (collider != null)
            Destroy(collider);

        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null)
            renderer.sharedMaterial = CreateMaterial(color, metallic, emissive);
        return part;
    }

    private static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();

    private static Material CreateMaterial(Color color, float metallic, bool emissive)
    {
        string key = ColorUtility.ToHtmlStringRGBA(color) + "_" + metallic.ToString("0.00") + "_" + emissive;
        Material cached;
        if (MaterialCache.TryGetValue(key, out cached) && cached != null)
            return cached;

        // 克隆 Resources 中的真实材质资产，避免 Shader.Find 的着色器在构建时被剥离成粉色。
        Material template = Resources.Load<Material>("NeonArenaMaterial");
        Material material;
        if (template != null)
        {
            material = new Material(template);
        }
        else
        {
            GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            material = new Material(probe.GetComponent<Renderer>().sharedMaterial);
            Destroy(probe);
        }

        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", emissive ? 0.35f : 0.62f);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", emissive ? 0.35f : 0.62f);
        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emissive ? color * 2.4f : color * 0.08f);
        }
        material.name = "NeonRuntime_" + key;
        MaterialCache[key] = material;
        return material;
    }

    private static Color Hex(int value)
    {
        return new Color(
            ((value >> 16) & 255) / 255f,
            ((value >> 8) & 255) / 255f,
            (value & 255) / 255f,
            1f);
    }
}

// 自动安装器：不改战斗逻辑，只为玩家和已生成的敌人替换外观并区分敌人类型。
public class NeonCharacterVisualInstaller : MonoBehaviour
{
    private float nextScanTime;
    // 中文注释：记录已配置数值的真模型敌人，避免重复扫描重置其血量。
    private readonly HashSet<int> configuredRigEnemies = new HashSet<int>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateInstaller()
    {
        if (FindObjectOfType<NeonCharacterVisualInstaller>() != null)
            return;
        GameObject installer = new GameObject("NEON_CharacterVisualInstaller");
        DontDestroyOnLoad(installer);
        installer.AddComponent<NeonCharacterVisualInstaller>();
    }

    private void Update()
    {
        if (Time.time < nextScanTime || SceneManager.GetActiveScene().name != "Combat")
            return;
        nextScanTime = Time.time + 0.2f;
        InstallPlayerVisual();
        InstallEnemyVisuals();
    }

    private void InstallPlayerVisual()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || player.GetComponent<NeonCharacterVisual>() != null)
            return;
        // 中文注释：已挂载带骨骼真模型时不再叠加程序化外观，避免遮挡或禁用其渲染器。
        if (player.GetComponentInChildren<SkinnedMeshRenderer>(true) != null)
            return;
        player.AddComponent<NeonCharacterVisual>().Build(NeonCharacterKind.Player);
        Debug.Log("NEON美术第一阶段：玩家装甲模型已生成。", player);
    }

    private void InstallEnemyVisuals()
    {
        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
        for (int i = 0; i < enemies.Length; i++)
        {
            GameObject enemy = enemies[i].gameObject;
            if (enemy.GetComponent<NeonCharacterVisual>() != null)
                continue;
            // 中文注释：敌人已使用带骨骼真模型时跳过程序化外观，只保留数值差异配置。
            if (enemy.GetComponentInChildren<SkinnedMeshRenderer>(true) != null)
            {
                if (configuredRigEnemies.Add(enemy.GetInstanceID()))
                    ConfigureEnemyStats(enemy, KindForSpawn(ParseSpawnIndex(enemy.name)));
                continue;
            }

            int spawnIndex = ParseSpawnIndex(enemy.name);
            NeonCharacterKind kind = KindForSpawn(spawnIndex);
            enemy.AddComponent<NeonCharacterVisual>().Build(kind);
            ConfigureEnemyStats(enemy, kind);
            Debug.Log("NEON美术第一阶段：敌人模型已生成 " + enemy.name + " / " + kind, enemy);
        }
    }

    private static NeonCharacterKind KindForSpawn(int spawnIndex)
    {
        switch (Mathf.Abs(spawnIndex) % 5)
        {
            case 1: return NeonCharacterKind.FastEnemy;
            case 3: return NeonCharacterKind.HeavyEnemy;
            case 4: return NeonCharacterKind.Drone;
            default: return NeonCharacterKind.NormalEnemy;
        }
    }

    private static int ParseSpawnIndex(string objectName)
    {
        int underscore = objectName.LastIndexOf('_');
        int value;
        if (underscore >= 0 && int.TryParse(objectName.Substring(underscore + 1), out value))
            return value;
        return 0;
    }

    private static void ConfigureEnemyStats(GameObject enemy, NeonCharacterKind kind)
    {
        float health = 60f;
        float speed = 3.5f;
        float damage = 10f;
        float stopDistance = 1.8f;
        float attackRange = 2f;

        if (kind == NeonCharacterKind.HeavyEnemy)
        {
            health = 150f;
            speed = 2.15f;
            damage = 18f;
            stopDistance = 2.1f;
            attackRange = 2.35f;
        }
        else if (kind == NeonCharacterKind.FastEnemy)
        {
            health = 42f;
            speed = 5.2f;
            damage = 8f;
            stopDistance = 1.45f;
            attackRange = 1.7f;
        }
        else if (kind == NeonCharacterKind.Drone)
        {
            health = 45f;
            speed = 4.25f;
            damage = 7f;
            stopDistance = 2.7f;
            attackRange = 3.1f;
        }

        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        SetPrivateField(enemyHealth, "maxHealth", health);
        SetPrivateField(enemyHealth, "currentHealth", health);

        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        SetPrivateField(ai, "moveSpeed", speed);
        SetPrivateField(ai, "attackDamage", damage);
        SetPrivateField(ai, "stopDistance", stopDistance);
        SetPrivateField(ai, "attackRange", attackRange);
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        if (target == null)
            return;
        FieldInfo field = target.GetType().GetField(fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic);
        if (field != null)
            field.SetValue(target, value);
    }
}
