using UnityEngine;
using UnityEngine.UI;

/// <summary>运行时生成的简易战斗 HUD，不依赖手工创建 Canvas。</summary>
public class GameHUD : MonoBehaviour
{
    private GameManager gameManager;
    private PlayerHealth playerHealth;
    private PlayerWeapon playerWeapon;

    private Text statusText;
    private Text statsText;
    private Text hintText;
    private Text resultText;

    private void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        PlayerController player = FindObjectOfType<PlayerController>();

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            playerWeapon = player.GetComponent<PlayerWeapon>();
        }

        BuildCanvas();
    }

    private void Update()
    {
        if (gameManager == null)
            return;

        float hp = playerHealth != null ? playerHealth.CurrentHealth : 0f;
        float maxHp = playerHealth != null ? playerHealth.MaxHealth : 0f;
        int ammo = playerWeapon != null ? playerWeapon.CurrentAmmo : 0;
        int capacity = playerWeapon != null ? playerWeapon.MagazineCapacity : 0;

        statusText.text = "霓虹协议  //  战斗区域";
        statsText.text =
            $"生命  {hp:0}/{maxHp:0}       弹药  {ammo}/{capacity}       击杀  {gameManager.KillCount}/{gameManager.TargetKillCount}";

        hintText.text = "移动  左摇杆    瞄准  右摇杆    射击    闪避    换弹    技能";

        if (gameManager.CurrentState == GameManager.GameState.Victory)
            resultText.text = "任务完成";
        else if (gameManager.CurrentState == GameManager.GameState.GameOver)
            resultText.text = "系统失效";
        else if (gameManager.CurrentState == GameManager.GameState.Paused)
            resultText.text = "已暂停";
        else
            resultText.text = "";
    }

    private void BuildCanvas()
    {
        GameObject canvasObject = new GameObject(
            "NEON_CombatHUD",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        statusText = CreateText(canvasObject.transform, "Header",
            new Vector2(0.02f, 0.91f), new Vector2(0.96f, 0.07f),
            34, TextAnchor.MiddleLeft);

        statsText = CreateText(canvasObject.transform, "Stats",
            new Vector2(0.02f, 0.83f), new Vector2(0.96f, 0.07f),
            28, TextAnchor.MiddleLeft);

        hintText = CreateText(canvasObject.transform, "Controls",
            new Vector2(0.02f, 0.01f), new Vector2(0.96f, 0.06f),
            20, TextAnchor.MiddleLeft);

        resultText = CreateText(canvasObject.transform, "Result",
            new Vector2(0.2f, 0.42f), new Vector2(0.6f, 0.16f),
            64, TextAnchor.MiddleCenter);
    }

    private Text CreateText(Transform parent, string objectName,
        Vector2 anchor, Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(
            objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor + size;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Text text = textObject.GetComponent<Text>();
        text.font = ChineseFont.Get(); // 中文注释：动态中文字体，避免缺字
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = new Color(0.35f, 0.95f, 1f, 1f);
        text.supportRichText = false;
        text.raycastTarget = false;
        return text;
    }
}
