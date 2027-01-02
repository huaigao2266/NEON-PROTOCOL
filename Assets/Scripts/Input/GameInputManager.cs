using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// NEON PROTOCOL 统一输入管理器。
/// 场景未绑定 InputActionAsset 时，自动创建运行时默认映射，便于程序化原型启动。
/// </summary>
public class GameInputManager : MonoBehaviour
{
    [Header("输入配置（可选）")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string gameplayMapName = "Gameplay";

    private InputActionMap gameplayMap;
    private bool initialized;
    private bool configurationErrorLogged;

    public InputActionAsset Actions => inputActions;
    public bool IsInitialized => EnsureInitialized();

    private void Awake()
    {
        EnsureInitialized();
    }

    private void OnEnable()
    {
        if (EnsureInitialized())
            gameplayMap.Enable();
    }

    private void OnDisable()
    {
        if (gameplayMap != null)
            gameplayMap.Disable();
    }

    public bool EnsureInitialized()
    {
        if (initialized)
            return gameplayMap != null;

        if (inputActions == null)
            inputActions = CreateRuntimeDefaultActions();

        if (inputActions == null)
        {
            LogConfigurationError("无法创建运行时输入配置。");
            return false;
        }

        gameplayMap = inputActions.FindActionMap(gameplayMapName, false);
        if (gameplayMap == null)
        {
            LogConfigurationError("找不到输入映射 " + gameplayMapName);
            return false;
        }

        initialized = true;
        if (isActiveAndEnabled)
            gameplayMap.Enable();

        return true;
    }

    public InputAction GetAction(string actionName)
    {
        if (!EnsureInitialized())
            return null;

        InputAction action = gameplayMap.FindAction(actionName, false);
        if (action == null)
            Debug.LogError("GameInputManager：找不到输入动作 " + actionName, this);

        return action;
    }

    private void LogConfigurationError(string message)
    {
        if (configurationErrorLogged)
            return;

        configurationErrorLogged = true;
        Debug.LogError("GameInputManager：" + message, this);
    }

    private static InputActionAsset CreateRuntimeDefaultActions()
    {
        InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
        InputActionMap map = new InputActionMap("Gameplay");

        InputAction move = map.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        move.AddBinding("<Gamepad>/leftStick");

        InputAction aim = map.AddAction("Aim", InputActionType.Value, expectedControlLayout: "Vector2");
        aim.AddBinding("<Gamepad>/rightStick");

        InputAction dodge = map.AddAction("Dodge", InputActionType.Button);
        dodge.AddBinding("<Keyboard>/space");
        dodge.AddBinding("<Gamepad>/buttonSouth");

        InputAction fire = map.AddAction("Fire", InputActionType.Button);
        fire.AddBinding("<Mouse>/leftButton");
        fire.AddBinding("<Gamepad>/rightTrigger");

        InputAction reload = map.AddAction("Reload", InputActionType.Button);
        reload.AddBinding("<Keyboard>/r");
        reload.AddBinding("<Gamepad>/buttonWest");

        InputAction skill = map.AddAction("Skill", InputActionType.Button);
        skill.AddBinding("<Keyboard>/e");
        skill.AddBinding("<Gamepad>/rightShoulder");

        asset.AddActionMap(map);
        return asset;
    }
}
