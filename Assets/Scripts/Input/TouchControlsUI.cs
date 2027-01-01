
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.InputSystem.UI;

/// <summary>
/// NEON PROTOCOL Android 触屏控制界面。
/// 自动创建移动摇杆、瞄准摇杆、射击、闪避和换弹按钮。
/// 通过虚拟 Gamepad 复用现有 Input Actions。
/// </summary>
public class TouchControlsUI : MonoBehaviour
{
    private const float StickRange = 120f;

    private void Awake()
    {
        if (!Application.isMobilePlatform)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        Screen.orientation = ScreenOrientation.LandscapeLeft;

        SetupEventSystem();
        CreateCanvas();
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (!Application.isMobilePlatform)
            return;

        if (FindObjectOfType<TouchControlsUI>() != null)
            return;

        GameObject root = new GameObject("NEON_TouchControls");
        root.AddComponent<TouchControlsUI>();
    }

    private void SetupEventSystem()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null)
        {
            GameObject eventObject = new GameObject(
                "NEON_TouchEventSystem"
            );

            eventSystem = eventObject.AddComponent<EventSystem>();
        }

        StandaloneInputModule oldModule =
            eventSystem.GetComponent<StandaloneInputModule>();

        if (oldModule != null)
            Destroy(oldModule);

        if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
        {
            eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        }
    }

    private void CreateCanvas()
    {
        GameObject canvasObject = new GameObject(
            "NEON_TouchCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler =
            canvasObject.GetComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // 左下：移动摇杆
        CreateStick(
            canvas.transform,
            "MoveStick",
            new Vector2(0.14f, 0.20f),
            "<Gamepad>/leftStick"
        );

        // 右下：瞄准摇杆
        CreateStick(
            canvas.transform,
            "AimStick",
            new Vector2(0.74f, 0.20f),
            "<Gamepad>/rightStick"
        );

        // 右侧：射击按钮
        CreateButton(
            canvas.transform,
            "FireButton",
            "射击",
            new Vector2(0.91f, 0.34f),
            new Vector2(112, 112),
            "<Gamepad>/rightTrigger"
        );

        // 右下：闪避按钮
        CreateButton(
            canvas.transform,
            "DodgeButton",
            "闪避",
            new Vector2(0.84f, 0.10f),
            new Vector2(88, 88),
            "<Gamepad>/buttonSouth"
        );

        // 右下：换弹按钮
        CreateButton(
            canvas.transform,
            "ReloadButton",
            "换弹",
            new Vector2(0.95f, 0.10f),
            new Vector2(88, 88),
            "<Gamepad>/buttonWest"
        );

        Debug.Log("NEON PROTOCOL：Android 触屏 UI 已创建。");
    }

    private void CreateStick(
        Transform parent,
        string objectName,
        Vector2 anchor,
        string controlPath)
    {
        GameObject stickObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        stickObject.transform.SetParent(parent, false);

        RectTransform rect =
            stickObject.GetComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(220, 220);

        Image background = stickObject.GetComponent<Image>();
        background.color = new Color(0.1f, 0.8f, 1f, 0.22f);
        background.raycastTarget = true;

        OnScreenStick stick =
            stickObject.AddComponent<OnScreenStick>();

        stick.controlPath = controlPath;
        stick.movementRange = StickRange;

        GameObject knobObject = new GameObject(
            "StickKnob",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        knobObject.transform.SetParent(stickObject.transform, false);

        RectTransform knob =
            knobObject.GetComponent<RectTransform>();

        knob.anchorMin = new Vector2(0.5f, 0.5f);
        knob.anchorMax = new Vector2(0.5f, 0.5f);
        knob.pivot = new Vector2(0.5f, 0.5f);
        knob.sizeDelta = new Vector2(76, 76);

        Image knobImage = knobObject.GetComponent<Image>();
        knobImage.color = new Color(0.2f, 0.9f, 1f, 0.75f);
        knobImage.raycastTarget = false;

        TouchStickVisual visual =
            stickObject.AddComponent<TouchStickVisual>();

        visual.Initialize(rect, knob, StickRange * 0.5f);
    }

    private void CreateButton(
        Transform parent,
        string objectName,
        string label,
        Vector2 anchor,
        Vector2 size,
        string controlPath)
    {
        GameObject buttonObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        buttonObject.transform.SetParent(parent, false);

        RectTransform rect =
            buttonObject.GetComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.05f, 0.65f, 0.9f, 0.65f);
        image.raycastTarget = true;

        OnScreenButton button =
            buttonObject.AddComponent<OnScreenButton>();

        button.controlPath = controlPath;

        GameObject textObject = new GameObject(
            "Label",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text)
        );

        textObject.transform.SetParent(buttonObject.transform, false);

        RectTransform textRect =
            textObject.GetComponent<RectTransform>();

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 25;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
    }
}

/// <summary>
/// 摇杆视觉反馈：让中心圆跟随手指移动。
/// </summary>
public class TouchStickVisual :
    MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IDragHandler
{
    private RectTransform area;
    private RectTransform knob;
    private float radius;

    public void Initialize(
        RectTransform areaRect,
        RectTransform knobRect,
        float movementRadius)
    {
        area = areaRect;
        knob = knobRect;
        radius = movementRadius;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateKnob(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateKnob(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (knob != null)
            knob.anchoredPosition = Vector2.zero;
    }

    private void UpdateKnob(PointerEventData eventData)
    {
        if (area == null || knob == null)
            return;

        Vector2 localPosition;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            area,
            eventData.position,
            eventData.pressEventCamera,
            out localPosition))
        {
            knob.anchoredPosition =
                Vector2.ClampMagnitude(localPosition, radius);
        }
    }
}
