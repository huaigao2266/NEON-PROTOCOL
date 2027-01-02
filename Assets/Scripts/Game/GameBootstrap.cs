using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 自动创建可运行的战斗原型场景。
/// 适用于当前空场景骨架；若项目已有正式场景对象，可移除此自动启动脚本。
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    private static GameBootstrap instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreatePrototype()
    {
        // 中文注释：主菜单不生成战斗场景，点击开始进入 Combat 后才生成。
        if (SceneManager.GetActiveScene().name != "Combat")
            return;

        if (FindObjectOfType<GameBootstrap>() != null)
            return;

        new GameObject("NEON_GameBootstrap").AddComponent<GameBootstrap>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        BuildArena();
    }

    private void BuildArena()
    {
        Time.timeScale = 1f;

        CreateLighting();
        CreateArenaFloor();

        GameManager gameManager = new GameObject("GameManager").AddComponent<GameManager>();
        gameManager.ConfigureTargetKillCount(10);

        new GameObject("GameInputManager").AddComponent<GameInputManager>();

        GameObject player = CreatePlayer();
        CreateCamera(player.transform);
        CreateSpawner(player.transform);

        new GameObject("GameHUD").AddComponent<GameHUD>();

        // 中文注释：进入战斗场景后再创建触屏控制，避免遮挡主菜单。
        if (Application.isMobilePlatform && FindObjectOfType<TouchControlsUI>() == null)
            new GameObject("NEON_TouchControls").AddComponent<TouchControlsUI>();

        Debug.Log("NEON PROTOCOL：程序化战斗原型场景初始化完成。");
    }

    private void CreateLighting()
    {
        RenderSettings.ambientLight = new Color(0.22f, 0.28f, 0.38f);
        GameObject lightObject = new GameObject("NEON_KeyLight");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        light.color = new Color(0.55f, 0.8f, 1f);
        lightObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
    }

    private void CreateArenaFloor()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Arena_Floor";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(6f, 1f, 6f);
        ApplyMaterial(floor, new Color(0.08f, 0.14f, 0.24f), 0.2f);

        CreateWall(new Vector3(0f, 1.5f, 30f), new Vector3(60f, 3f, 1f));
        CreateWall(new Vector3(0f, 1.5f, -30f), new Vector3(60f, 3f, 1f));
        CreateWall(new Vector3(30f, 1.5f, 0f), new Vector3(1f, 3f, 60f));
        CreateWall(new Vector3(-30f, 1.5f, 0f), new Vector3(1f, 3f, 60f));

        // 场地装饰：低矮霓虹障碍物，保留主要移动空间。
        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI * 0.25f;
            Vector3 position = new Vector3(
                Mathf.Cos(angle) * 16f, 0.6f, Mathf.Sin(angle) * 16f);
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "Arena_Cover_" + i;
            block.transform.position = position;
            block.transform.localScale = new Vector3(2.5f, 1.2f, 2.5f);
            ApplyMaterial(block, new Color(0.04f, 0.12f, 0.19f), 0.35f);
        }
    }

    private void CreateWall(Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Arena_Boundary";
        wall.transform.position = position;
        wall.transform.localScale = scale;
        ApplyMaterial(wall, new Color(0.025f, 0.16f, 0.22f), 0.3f);
    }

    private GameObject CreatePlayer()
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);
        Renderer rootRenderer = player.GetComponent<Renderer>();
        if (rootRenderer != null) rootRenderer.enabled = false;
        BuildCharacterVisual(player.transform, false);

        Rigidbody body = player.AddComponent<Rigidbody>();
        body.mass = 1f;
        body.drag = 4f;
        body.angularDrag = 8f;
        body.constraints = RigidbodyConstraints.FreezeRotation;
        body.interpolation = RigidbodyInterpolation.Interpolate;

        player.AddComponent<PlayerHealth>();
        player.AddComponent<PlayerController>();
        player.AddComponent<PlayerWeapon>();
        player.AddComponent<PlayerSkill>();

        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(player.transform, false);
        muzzle.transform.localPosition = new Vector3(0f, 0.25f, 0.8f);

        // 将枪口引用交给武器组件。
        PlayerWeapon weapon = player.GetComponent<PlayerWeapon>();
        SetPrivateField(weapon, "muzzle", muzzle.transform);

        return player;
    }

    private void CreateSpawner(Transform player)
    {
        GameObject enemyPrefab = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemyPrefab.name = "Enemy_RuntimePrefab";
        enemyPrefab.transform.position = new Vector3(0f, -100f, 0f);
        Renderer enemyRootRenderer = enemyPrefab.GetComponent<Renderer>();
        if (enemyRootRenderer != null) enemyRootRenderer.enabled = false;
        BuildCharacterVisual(enemyPrefab.transform, true);

        Rigidbody enemyBody = enemyPrefab.AddComponent<Rigidbody>();
        enemyBody.mass = 1f;
        enemyBody.drag = 3f;
        enemyBody.angularDrag = 8f;
        enemyBody.constraints = RigidbodyConstraints.FreezeRotation;
        enemyBody.interpolation = RigidbodyInterpolation.Interpolate;

        enemyPrefab.AddComponent<EnemyHealth>();
        enemyPrefab.AddComponent<EnemyAI>();
        enemyPrefab.SetActive(false);

        GameObject spawnerObject = new GameObject("EnemySpawner");
        spawnerObject.transform.position = Vector3.zero;
        EnemySpawner spawner = spawnerObject.AddComponent<EnemySpawner>();
        spawner.Configure(enemyPrefab, 10, 1.5f, 12f, 5, true);

        // 运行时模板由 Spawner Instantiate；隐藏模板不参与物理和渲染。
        enemyPrefab.hideFlags = HideFlags.HideInHierarchy;
    }

    private void CreateCamera(Transform playerTarget)
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
        }

        camera.orthographic = true;
        camera.orthographicSize = 19f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.03f, 0.07f, 0.14f);
        camera.transform.rotation = Quaternion.Euler(63f, 0f, 0f);

        CameraFollow follow = camera.GetComponent<CameraFollow>();
        if (follow == null)
            follow = camera.gameObject.AddComponent<CameraFollow>();

        follow.Configure(
            playerTarget,
            new Vector3(0f, 30f, -15f),
            0.12f);
    }


    private void BuildCharacterVisual(Transform root, bool enemy)
    {
        // 优先使用真正导入的角色预制体；资源未就绪时才使用原型几何体兜底。
        if (TryAttachCharacterPrefab(root, enemy))
            return;
        Color primary = enemy ? new Color(1f, 0.12f, 0.28f) : new Color(0.04f, 0.72f, 1f);
        Color secondary = enemy ? new Color(0.24f, 0.025f, 0.07f) : new Color(0.025f, 0.12f, 0.24f);
        Color glow = enemy ? new Color(1f, 0.42f, 0.05f) : new Color(0.2f, 1f, 1f);
        CreateVisualPart(root, "Armored_Torso", PrimitiveType.Capsule, new Vector3(0f, 0.05f, 0f), new Vector3(0.72f, 0.82f, 0.42f), primary, 0.35f);
        CreateVisualPart(root, "Helmet", PrimitiveType.Sphere, new Vector3(0f, 0.78f, 0.02f), new Vector3(0.48f, 0.48f, 0.46f), secondary, 0.25f);
        CreateVisualPart(root, "Visor", PrimitiveType.Cube, new Vector3(0f, 0.82f, 0.225f), new Vector3(0.38f, 0.105f, 0.035f), glow, 0.1f);
        CreateVisualPart(root, "Left_Shoulder", PrimitiveType.Sphere, new Vector3(-0.48f, 0.35f, 0f), new Vector3(0.3f, 0.34f, 0.34f), secondary, 0.4f);
        CreateVisualPart(root, "Right_Shoulder", PrimitiveType.Sphere, new Vector3(0.48f, 0.35f, 0f), new Vector3(0.3f, 0.34f, 0.34f), secondary, 0.4f);
        CreateVisualPart(root, "Left_Leg", PrimitiveType.Capsule, new Vector3(-0.2f, -0.55f, 0f), new Vector3(0.24f, 0.55f, 0.27f), secondary, 0.2f);
        CreateVisualPart(root, "Right_Leg", PrimitiveType.Capsule, new Vector3(0.2f, -0.55f, 0f), new Vector3(0.24f, 0.55f, 0.27f), secondary, 0.2f);
        CreateVisualPart(root, "Back_Energy_Core", PrimitiveType.Cube, new Vector3(0f, 0.12f, -0.27f), new Vector3(0.28f, 0.5f, 0.12f), glow, 0.1f);
        CreateVisualPart(root, "Weapon", PrimitiveType.Cube, new Vector3(0.42f, 0.02f, 0.48f), new Vector3(0.16f, 0.16f, 0.72f), secondary, 0.3f);
    }

    private bool TryAttachCharacterPrefab(Transform root, bool enemy)
    {
        string resourcePath = enemy
            ? "Characters/EnemyVisual"
            : "Characters/PlayerVisual";
        GameObject visualPrefab = Resources.Load<GameObject>(resourcePath);
        if (visualPrefab == null)
        {
            Debug.LogWarning("NEON CHARACTER: missing Resources/" + resourcePath +
                ". Prefab visual fallback will be used.", root);
            return false;
        }

        GameObject visual = Instantiate(visualPrefab, root, false);
        visual.name = enemy ? "Enemy_AnimeSciFiVisual" : "Player_AnimeSciFiVisual";
        // 中文注释：根胶囊中心离地约 1 米，真模型原点在脚底，向下对齐地面。
        visual.transform.localPosition = new Vector3(0f, -1f, 0f);
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = Vector3.one * 1.05f;

        // 中文注释：同一套二次元科幻模型用色调区分敌我，玩家青蓝、敌人红。
        TintVisual(visual, enemy
            ? new Color(1f, 0.45f, 0.45f)
            : new Color(0.7f, 0.9f, 1f));

        // 中文注释：带骨骼真模型由骨骼驱动摆动，不再叠加程序化几何体外观。
        NeonRigAnimator rigAnimator = visual.AddComponent<NeonRigAnimator>();
        rigAnimator.Configure(enemy);

        // 视觉资源只负责模型/骨骼/动画，不允许其碰撞体干扰现有战斗物理。
        Collider[] visualColliders = visual.GetComponentsInChildren<Collider>(true);
        foreach (Collider visualCollider in visualColliders)
            Destroy(visualCollider);

        Animator animator = visual.GetComponentInChildren<Animator>(true);
        if (animator != null)
            animator.applyRootMotion = false;

        Debug.Log("NEON CHARACTER: loaded " + resourcePath, visual);
        return true;
    }

    // 中文注释：克隆模型材质并乘上敌我色调，保留原贴图，不改共享材质资产。
    private void TintVisual(GameObject visual, Color tint)
    {
        Renderer[] renderers = visual.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] materials = renderers[i].materials;
            for (int j = 0; j < materials.Length; j++)
            {
                if (materials[j] == null)
                    continue;
                // 中文注释：FBX 导入材质默认 Standard shader，在 URP 下会变粉色；
                // 换成 URP Lit 并迁移贴图，保留原外观。
                if (materials[j].shader != null &&
                    materials[j].shader.name.StartsWith("Standard"))
                {
                    Texture albedo = materials[j].mainTexture;
                    Texture emissive = materials[j].HasProperty("_EmissionMap")
                        ? materials[j].GetTexture("_EmissionMap") : null;
                    Shader urp = Shader.Find("Universal Render Pipeline/Lit");
                    if (urp != null)
                    {
                        materials[j].shader = urp;
                        if (albedo != null && materials[j].HasProperty("_BaseMap"))
                            materials[j].SetTexture("_BaseMap", albedo);
                        if (emissive != null && materials[j].HasProperty("_EmissionMap"))
                        {
                            materials[j].SetTexture("_EmissionMap", emissive);
                            materials[j].EnableKeyword("_EMISSION");
                            materials[j].SetColor("_EmissionColor", Color.white);
                        }
                    }
                }
                if (materials[j].HasProperty("_BaseColor"))
                    materials[j].SetColor("_BaseColor", tint);
                else if (materials[j].HasProperty("_Color"))
                    materials[j].SetColor("_Color", tint);
            }
            renderers[i].materials = materials;
        }
    }

    private void CreateVisualPart(Transform parent, string partName, PrimitiveType type, Vector3 localPosition, Vector3 localScale, Color color, float metallic)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = Quaternion.identity;
        part.transform.localScale = localScale;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        ApplyMaterial(part, color, metallic);
    }

    // URP runtime materials; avoid Standard Shader under URP.
    private void ApplyMaterial(GameObject target, Color color, float metallic)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Simple Lit");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
        // Built-in Standard is a safe fallback when no URP Render Pipeline Asset is assigned.
        // This project currently has the URP package installed but no serialized URP pipeline asset.
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("NEON RENDER ERROR: no compatible Lit/Standard shader is available.", target);
            return;
        }
        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.55f);
        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 0.35f);
        }
        renderer.material = material;
    }

    private void SetPrivateField(object target, string fieldName, object value)
    {
        if (target == null)
            return;

        var field = target.GetType().GetField(
            fieldName,
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic);

        if (field != null)
            field.SetValue(target, value);
    }
}
