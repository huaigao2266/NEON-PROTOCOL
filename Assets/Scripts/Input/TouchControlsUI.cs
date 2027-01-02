using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Android 横屏触屏控制层。
/// 通过 OnScreenControl 模拟 Gamepad，复用实体手柄的输入映射。
/// </summary>
public class TouchControlsUI : MonoBehaviour
{
    private const float StickRange = 120f;
    private static TouchControlsUI instance;
    // 中文注释：圆形霓虹贴图只生成一次并缓存，避免每次创建按键都重复生成纹理。
    private static Sprite stickBaseSprite;
    private static Sprite stickKnobSprite;
    private static Sprite cyanButtonSprite;
    private static Sprite fireButtonSprite;

    private void Awake()
    {
        // 中文注释：触屏层只允许在战斗场景存在，避免在主菜单拦截按钮点击。
        if (SceneManager.GetActiveScene().name != "Combat")
        {
            Destroy(gameObject);
            return;
        }

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        if (!Application.isMobilePlatform)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        // 中文注释：跨场景保留对象，但只在战斗场景显示和接收触摸。
        SceneManager.sceneLoaded += OnSceneLoaded;
        Screen.orientation = ScreenOrientation.LandscapeLeft;

        SetupEventSystem();
        CreateCanvas();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this)
            instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 中文注释：回到主菜单等非战斗场景时隐藏触屏层，防止遮挡菜单按钮。
        gameObject.SetActive(scene.name == "Combat");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        // 中文注释：主菜单不生成触屏层，只在进入战斗场景后生成。
        if (!Application.isMobilePlatform || instance != null ||
            SceneManager.GetActiveScene().name != "Combat")
            return;

        TouchControlsUI existing = FindObjectOfType<TouchControlsUI>();
        if (existing != null)
        {
            instance = existing;
            return;
        }

        new GameObject("NEON_TouchControls").AddComponent<TouchControlsUI>();
    }

    private void SetupEventSystem()
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            GameObject eventObject = new GameObject(
                "NEON_TouchEventSystem",
                typeof(EventSystem));
            eventSystem = eventObject.GetComponent<EventSystem>();
        }

        StandaloneInputModule legacyModule =
            eventSystem.GetComponent<StandaloneInputModule>();
        if (legacyModule != null)
        {
            legacyModule.enabled = false;
            Destroy(legacyModule);
        }

        InputSystemUIInputModule inputModule =
            eventSystem.GetComponent<InputSystemUIInputModule>();

        if (inputModule == null)
            inputModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();

        // AddComponent 会自动分配 Input System 默认 UI Actions。
        inputModule.pointerBehavior =
            UIPointerBehavior.SingleMouseOrPenButMultiTouchAndTrack;
    }

    private void CreateCanvas()
    {
        GameObject canvasObject = new GameObject(
            "NEON_TouchCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        CreateStick(canvas.transform, "MoveStick",
            new Vector2(0.14f, 0.20f), "<Gamepad>/leftStick");

        CreateStick(canvas.transform, "AimStick",
            new Vector2(0.73f, 0.20f), "<Gamepad>/rightStick");

        CreateButton(canvas.transform, "FireButton", "射击",
            new Vector2(0.91f, 0.34f), new Vector2(116f, 116f),
            "<Gamepad>/rightTrigger", true);

        CreateButton(canvas.transform, "DodgeButton", "闪避",
            new Vector2(0.83f, 0.10f), new Vector2(88f, 88f),
            "<Gamepad>/buttonSouth");

        CreateButton(canvas.transform, "ReloadButton", "换弹",
            new Vector2(0.95f, 0.10f), new Vector2(88f, 88f),
            "<Gamepad>/buttonWest");

        CreateButton(canvas.transform, "SkillButton", "技能",
            new Vector2(0.75f, 0.10f), new Vector2(88f, 88f),
            "<Gamepad>/rightShoulder");

        Debug.Log("NEON PROTOCOL：Android 触屏控制已创建。");
    }

    private void CreateStick(
        Transform parent, string objectName, Vector2 anchor, string controlPath)
    {
        GameObject stickObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));

        stickObject.transform.SetParent(parent, false);

        RectTransform rect = stickObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(220f, 220f);

        Image background = stickObject.GetComponent<Image>();
        // 中文注释：摇杆底座改圆形半透明霓虹环，不再是方块。
        if (stickBaseSprite == null)
            stickBaseSprite = CreateNeonCircleSprite(
                new Color(0.15f, 0.85f, 1f, 0.75f),
                new Color(0.02f, 0.25f, 0.45f, 0.18f), 0.055f);
        background.sprite = stickBaseSprite;
        background.color = Color.white;
        background.raycastTarget = true;

        OnScreenStick stick = stickObject.AddComponent<OnScreenStick>();
        stick.controlPath = controlPath;
        stick.movementRange = StickRange;
        stick.behaviour = OnScreenStick.Behaviour.RelativePositionWithStaticOrigin;

        GameObject knobObject = new GameObject(
            "StickKnob",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));

        knobObject.transform.SetParent(stickObject.transform, false);
        RectTransform knob = knobObject.GetComponent<RectTransform>();
        knob.anchorMin = new Vector2(0.5f, 0.5f);
        knob.anchorMax = new Vector2(0.5f, 0.5f);
        knob.pivot = new Vector2(0.5f, 0.5f);
        knob.anchoredPosition = Vector2.zero;
        knob.sizeDelta = new Vector2(76f, 76f);

        Image knobImage = knobObject.GetComponent<Image>();
        // 中文注释：摇杆帽改圆形半透明霓虹钮。
        if (stickKnobSprite == null)
            stickKnobSprite = CreateNeonCircleSprite(
                new Color(0.55f, 0.97f, 1f, 0.95f),
                new Color(0.05f, 0.65f, 0.95f, 0.55f), 0.09f);
        knobImage.sprite = stickKnobSprite;
        knobImage.color = Color.white;
        knobImage.raycastTarget = false;

        // 视觉反馈监听与 OnScreenStick 的输入处理并行，不再重复写入输入值。
        stickObject.AddComponent<TouchStickVisual>().Initialize(rect, knob, StickRange * 0.5f);
    }

    private void CreateButton(
        Transform parent, string objectName, string label,
        Vector2 anchor, Vector2 size, string controlPath, bool isFire = false)
    {
        GameObject buttonObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));

        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;

        Image image = buttonObject.GetComponent<Image>();
        // 中文注释：按键改圆形半透明霓虹环；射击键用品红环与功能键区分。
        if (isFire)
        {
            if (fireButtonSprite == null)
                fireButtonSprite = CreateNeonCircleSprite(
                    new Color(1f, 0.25f, 0.65f, 0.95f),
                    new Color(0.45f, 0.04f, 0.28f, 0.38f), 0.075f);
            image.sprite = fireButtonSprite;
        }
        else
        {
            if (cyanButtonSprite == null)
                cyanButtonSprite = CreateNeonCircleSprite(
                    new Color(0.15f, 0.9f, 1f, 0.95f),
                    new Color(0.02f, 0.3f, 0.55f, 0.38f), 0.075f);
            image.sprite = cyanButtonSprite;
        }
        image.color = Color.white;
        image.raycastTarget = true;

        OnScreenButton button = buttonObject.AddComponent<OnScreenButton>();
        button.controlPath = controlPath;

        GameObject textObject = new GameObject(
            "Label",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text));

        textObject.transform.SetParent(buttonObject.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.font = ChineseFont.Get();
        text.fontSize = 25;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        // 中文注释：文字加深色描边，半透明底上也看得清。
        Outline outline = textObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0.1f, 0.2f, 0.9f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
    }

    // 中文注释：程序生成圆形霓虹贴图（亮环 + 半透明填充 + 抗锯齿边缘），
    // 不依赖外部图片资源，构建时不会丢图。
    private static Sprite CreateNeonCircleSprite(Color ringColor, Color fillColor, float ringWidthRatio)
    {
        const int size = 256;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];
        float center = (size - 1) * 0.5f;
        float radius = center;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - center) / radius;
                float dy = (y - center) / radius;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                Color color;
                if (distance >= 1f)
                {
                    color = Color.clear;
                }
                else
                {
                    // 外边缘 3% 范围内淡出，消除锯齿。
                    float edgeAlpha = Mathf.Clamp01((1f - distance) / 0.03f);
                    float ringMix = Mathf.Clamp01(
                        (distance - (1f - ringWidthRatio)) / 0.02f);
                    color = Color.Lerp(fillColor, ringColor, ringMix);
                    color.a *= edgeAlpha;
                }
                pixels[y * size + x] = color;
            }
        }
        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f), 100f);
    }
}
