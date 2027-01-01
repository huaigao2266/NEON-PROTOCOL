using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// NEON PROTOCOL 统一输入管理器。
/// 延迟初始化 Gameplay 输入映射，避免不同对象 Awake 顺序造成空引用。
/// </summary>
public class GameInputManager : MonoBehaviour
{
    [Header("输入配置")]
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

    /// <summary>允许任何脚本安全地触发初始化。</summary>
    public bool EnsureInitialized()
    {
        if (initialized)
            return gameplayMap != null;

        if (inputActions == null)
        {
            if (!configurationErrorLogged)
            {
                Debug.LogError(
                    "GameInputManager：未指定 InputActionAsset。请在 Inspector 中绑定 NEONProtocolControls。",
                    this);
                configurationErrorLogged = true;
            }
            return false;
        }

        gameplayMap = inputActions.FindActionMap(gameplayMapName, false);
        if (gameplayMap == null)
        {
            if (!configurationErrorLogged)
            {
                Debug.LogError("GameInputManager：找不到输入映射 " + gameplayMapName, this);
                configurationErrorLogged = true;
            }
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
}
