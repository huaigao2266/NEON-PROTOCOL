using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

/// <summary>运行时构建主菜单：开始任务进入 Combat，设置调音量，退出关闭应用。</summary>
public class MainMenuBootstrap : MonoBehaviour
{
    private const string CombatScene = "Combat";
    private Font font;
    private Canvas canvas;
    private GameObject settingsPanel;
    private Text volumeValue;
    private float masterVolume = 1f;
    private Button startButton;
    private RectTransform startButtonRect;
    private bool transitionStarted;
    private bool manualTouchFallbackLogged;

    private void Awake()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft; // 中文注释：Unity 2022.3 中 Landscape 已过时，改用 LandscapeLeft
        Time.timeScale = 1f;
        font = ChineseFont.Get(); // 中文注释：动态中文字体，避免缺字
        CreateEventSystem();
        BuildMenu();
    }

    private void Update()
    {
        // 中文注释：UGUI 输入模块在部分 Android/模拟器组合中可能收不到触摸。
        // 直接读取 Input System 触摸并命中开始按钮区域，作为可靠兜底。
        if (transitionStarted || settingsPanel == null || !settingsPanel.activeSelf == false)
            return;

        if (Touchscreen.current == null)
            return;

        var touch = Touchscreen.current.primaryTouch;
        if (!touch.press.wasPressedThisFrame)
            return;

        Vector2 screenPosition = touch.position.ReadValue();
        if (startButtonRect != null &&
            RectTransformUtility.RectangleContainsScreenPoint(startButtonRect, screenPosition, null))
        {
            Debug.Log("NEON MENU: Touch fallback hit Start button at " + screenPosition);
            StartGame();
        }
    }

    private void CreateEventSystem()
    {
        // 中文注释：不能因为场景中已有 EventSystem 就直接返回；
        // 必须确保它使用新版 Input System 的 UI 输入模块，否则触屏点击不会进入 UGUI。
        EventSystem eventSystem = FindObjectOfType<EventSystem>();
        if (eventSystem == null)
        {
            GameObject eventObject = new GameObject("EventSystem");
            eventSystem = eventObject.AddComponent<EventSystem>();
        }

        // 移除可能残留的旧输入模块，避免两个模块争抢 UI 输入。
        var legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
        if (legacyModule != null)
            Destroy(legacyModule);

        InputSystemUIInputModule uiModule = eventSystem.GetComponent<InputSystemUIInputModule>();
        if (uiModule == null)
            uiModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();

        uiModule.AssignDefaultActions();
        eventSystem.sendNavigationEvents = true;
        Debug.Log("NEON MENU: EventSystem ready; InputSystemUIInputModule=" + uiModule.enabled);
    }

    private void BuildMenu()
    {
        GameObject canvasObject = new GameObject("MainMenuCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Image background = CreateImage(canvasObject.transform, "Background", new Color(0.012f, 0.022f, 0.055f, 1f), Vector2.zero, Vector2.one);
        AddRectAccent(canvasObject.transform, new Vector2(0.68f, 0f), new Vector2(0.006f, 1f), new Color(0.05f, 0.85f, 1f, 0.45f));
        AddRectAccent(canvasObject.transform, new Vector2(0.69f, 0.12f), new Vector2(0.28f, 0.004f), new Color(1f, 0.12f, 0.36f, 0.8f));
        AddRectAccent(canvasObject.transform, new Vector2(0.05f, 0.15f), new Vector2(0.38f, 0.003f), new Color(0.05f, 0.85f, 1f, 0.35f));

        CreateText(canvasObject.transform, "Eyebrow", "机密档案 // 霓虹行动组", 24, new Color(0.25f, 0.85f, 1f), TextAnchor.MiddleLeft,
            new Vector2(0.09f, 0.77f), new Vector2(0.55f, 0.06f));
        CreateText(canvasObject.transform, "Title", "霓虹\n协议", 92, Color.white, TextAnchor.MiddleLeft,
            new Vector2(0.085f, 0.43f), new Vector2(0.58f, 0.34f), FontStyle.Bold);
        CreateText(canvasObject.transform, "Subtitle", "这座城市，不再属于你。", 25, new Color(1f, 0.22f, 0.42f), TextAnchor.MiddleLeft,
            new Vector2(0.09f, 0.35f), new Vector2(0.55f, 0.05f));
        CreateText(canvasObject.transform, "BuildLabel", "安卓版  //  v0.1.0", 18, new Color(0.48f, 0.58f, 0.68f), TextAnchor.MiddleLeft,
            new Vector2(0.09f, 0.08f), new Vector2(0.45f, 0.04f));

        Transform buttons = new GameObject("MenuButtons", typeof(RectTransform)).transform;
        buttons.SetParent(canvasObject.transform, false);
        RectTransform buttonRoot = buttons.GetComponent<RectTransform>();
        buttonRoot.anchorMin = new Vector2(0.72f, 0.25f);
        buttonRoot.anchorMax = new Vector2(0.94f, 0.72f);
        buttonRoot.offsetMin = Vector2.zero;
        buttonRoot.offsetMax = Vector2.zero;

        startButton = CreateButton(buttons, "开始任务", new Vector2(0.5f, 0.78f), true, StartGame);
        startButtonRect = startButton.GetComponent<RectTransform>();
        CreateButton(buttons, "设置", new Vector2(0.5f, 0.52f), false, ShowSettings);
        CreateButton(buttons, "退出", new Vector2(0.5f, 0.26f), false, () => Application.Quit());
        EventSystem.current?.SetSelectedGameObject(startButton.gameObject); // 中文注释：默认选中开始按钮

        BuildSettingsPanel(canvasObject.transform);
    }

    private void BuildSettingsPanel(Transform parent)
    {
        settingsPanel = new GameObject("SettingsPanel", typeof(RectTransform), typeof(Image));
        settingsPanel.transform.SetParent(parent, false);
        RectTransform panel = settingsPanel.GetComponent<RectTransform>();
        panel.anchorMin = new Vector2(0.28f, 0.18f);
        panel.anchorMax = new Vector2(0.72f, 0.82f);
        panel.offsetMin = panel.offsetMax = Vector2.zero;
        settingsPanel.GetComponent<Image>().color = new Color(0.015f, 0.04f, 0.08f, 0.98f);
        CreateText(settingsPanel.transform, "SettingsTitle", "系统设置", 42, Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.08f, 0.72f), new Vector2(0.84f, 0.16f), FontStyle.Bold);
        volumeValue = CreateText(settingsPanel.transform, "VolumeValue", "主音量  100%", 26, new Color(0.25f, 0.85f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.1f, 0.48f), new Vector2(0.8f, 0.12f));
        Slider slider = CreateSlider(settingsPanel.transform);
        slider.value = masterVolume;
        slider.onValueChanged.AddListener(value =>
        {
            masterVolume = value;
            AudioListener.volume = value;
            volumeValue.text = "主音量  " + Mathf.RoundToInt(value * 100f) + "%";
        });
        CreateButton(settingsPanel.transform, "返回", new Vector2(0.5f, 0.18f), true, HideSettings);
        settingsPanel.SetActive(false);
    }

    private Slider CreateSlider(Transform parent)
    {
        GameObject root = new GameObject("VolumeSlider", typeof(RectTransform), typeof(Slider));
        root.transform.SetParent(parent, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.18f, 0.38f);
        rect.anchorMax = new Vector2(0.82f, 0.44f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        Image track = CreateImage(root.transform, "Track", new Color(0.12f, 0.22f, 0.3f), Vector2.zero, Vector2.one);
        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(root.transform, false);
        RectTransform fa = fillArea.GetComponent<RectTransform>();
        fa.anchorMin = new Vector2(0, 0.25f); fa.anchorMax = new Vector2(1, 0.75f); fa.offsetMin = new Vector2(8, 0); fa.offsetMax = new Vector2(-8, 0);
        Image fill = CreateImage(fillArea.transform, "Fill", new Color(0.05f, 0.8f, 1f), Vector2.zero, Vector2.one);
        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(root.transform, false);
        RectTransform ha = handleArea.GetComponent<RectTransform>();
        ha.anchorMin = Vector2.zero; ha.anchorMax = Vector2.one; ha.offsetMin = new Vector2(8, 0); ha.offsetMax = new Vector2(-8, 0);
        Image handle = CreateImage(handleArea.transform, "Handle", Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        RectTransform hr = handle.rectTransform; hr.sizeDelta = new Vector2(28, 42);
        Slider slider = root.GetComponent<Slider>();
        slider.fillRect = fill.rectTransform; slider.handleRect = hr; slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        return slider;
    }

    private Button CreateButton(Transform parent, string label, Vector2 normalizedPosition, bool primary, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(label.Replace(" ", "") + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = normalizedPosition; rect.anchorMax = normalizedPosition;
        rect.sizeDelta = new Vector2(420, 88); rect.anchoredPosition = Vector2.zero;
        Image image = go.GetComponent<Image>();
        image.color = primary ? new Color(0.02f, 0.62f, 0.78f, 0.95f) : new Color(0.04f, 0.1f, 0.16f, 0.95f);
        Button button = go.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = image.color; colors.highlightedColor = new Color(0.08f, 0.8f, 1f); colors.pressedColor = new Color(1f, 0.16f, 0.38f);
        button.colors = colors;
        button.onClick.AddListener(action);
        Text text = CreateText(go.transform, "Label", label, 30, Color.white, TextAnchor.MiddleCenter,
            Vector2.zero, Vector2.one, FontStyle.Bold);
        text.raycastTarget = false;
        return button;
    }

    private Text CreateText(Transform parent, string objectName, string value, int size, Color color, TextAnchor alignment,
        Vector2 anchor, Vector2 dimensions, FontStyle style = FontStyle.Normal)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor; rect.anchorMax = anchor + dimensions; rect.offsetMin = rect.offsetMax = Vector2.zero;
        Text text = go.GetComponent<Text>();
        text.font = font; text.text = value; text.fontSize = size; text.color = color; text.alignment = alignment;
        text.fontStyle = style; text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private Image CreateImage(Transform parent, string objectName, Color color, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax; rect.offsetMin = rect.offsetMax = Vector2.zero;
        Image image = go.GetComponent<Image>(); image.color = color; image.raycastTarget = false; // 中文注释：背景不拦截点击，避免挡住按钮
        return image;
    }

    private void AddRectAccent(Transform parent, Vector2 anchor, Vector2 size, Color color)
    {
        CreateImage(parent, "NeonAccent", color, anchor, anchor + size);
    }

    private void StartGame()
    {
        if (transitionStarted) return;
        transitionStarted = true;
        Debug.Log("NEON MENU: Start button click received.");

        if (!Application.CanStreamedLevelBeLoaded(CombatScene))
        {
            Debug.LogError("NEON MENU ERROR: Combat scene cannot be loaded. Check Build Settings.");
            return;
        }

        Debug.Log("NEON MENU: Loading Combat scene...");
        try
        {
            SceneManager.LoadSceneAsync(CombatScene, LoadSceneMode.Single);
        }
        catch (System.Exception exception)
        {
            Debug.LogError("NEON MENU ERROR: Combat scene load threw exception: " + exception);
        }
    }

    private void ShowSettings() { settingsPanel.SetActive(true); }
    private void HideSettings() { settingsPanel.SetActive(false); }
}
