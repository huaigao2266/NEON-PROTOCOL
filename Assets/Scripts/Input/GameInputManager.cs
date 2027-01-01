using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// NEON PROTOCOL 统一输入管理器
/// 负责管理 Gameplay 输入动作映射的启用和关闭。
/// </summary>
public class GameInputManager : MonoBehaviour
{
    [Header("输入配置")]
    [SerializeField]
    private InputActionAsset inputActions;

    [SerializeField]
    private string gameplayMapName = "Gameplay";

    private InputActionMap gameplayMap;

    public InputActionAsset Actions => inputActions;

    private void Awake()
    {
        if (inputActions == null)
        {
            Debug.LogError(
                "GameInputManager：尚未指定 InputActionAsset！"
            );
            return;
        }

        gameplayMap = inputActions.FindActionMap(
            gameplayMapName,
            false
        );

        if (gameplayMap == null)
        {
            Debug.LogError(
                "GameInputManager：找不到输入映射 " +
                gameplayMapName
            );
        }
    }

    private void OnEnable()
    {
        if (gameplayMap != null)
        {
            gameplayMap.Enable();
            Debug.Log("Gameplay 输入映射已启用。");
        }
    }

    private void OnDisable()
    {
        if (gameplayMap != null)
        {
            gameplayMap.Disable();
        }
    }

    public InputAction GetAction(string actionName)
    {
        if (gameplayMap == null)
            return null;

        return gameplayMap.FindAction(
            actionName,
            false
        );
    }
}
