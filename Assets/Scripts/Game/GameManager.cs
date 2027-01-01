
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

// 游戏管理器：管理游戏状态、击杀计数、胜利/失败与暂停
public class GameManager : MonoBehaviour
{
    // 游戏状态枚举：准备/进行中/暂停/胜利/失败
    public enum GameState
    {
        Ready,
        Playing,
        Paused,
        Victory,
        GameOver
    }

    [Header("关卡设置")]
    // 胜利所需的击杀数量
    [SerializeField] private int targetKillCount = 10;

    [Header("游戏事件")]
    // 游戏开始事件
    public UnityEvent onGameStarted;
    // 游戏暂停事件
    public UnityEvent onGamePaused;
    // 游戏恢复事件
    public UnityEvent onGameResumed;
    // 胜利事件
    public UnityEvent onVictory;
    // 失败事件
    public UnityEvent onGameOver;
    // 击杀数变化事件，供 UI 显示
    public UnityEvent<int> onKillCountChanged;

    // 当前游戏状态
    private GameState currentState = GameState.Ready;
    // 当前击杀数
    private int killCount;

    // 对外只读：当前游戏状态
    public GameState CurrentState => currentState;
    // 对外只读：当前击杀数
    public int KillCount => killCount;

    // 初始化：恢复时间流速，创建事件对象
    private void Awake()
    {
        Time.timeScale = 1f;

        onGameStarted ??= new UnityEvent();
        onGamePaused ??= new UnityEvent();
        onGameResumed ??= new UnityEvent();
        onVictory ??= new UnityEvent();
        onGameOver ??= new UnityEvent();
        onKillCountChanged ??= new UnityEvent<int>();
    }

    // 开始游戏：清零击杀数并进入进行中状态
    public void BeginGame()
    {
        if (currentState != GameState.Ready)
            return;

        killCount = 0;
        currentState = GameState.Playing;

        onKillCountChanged.Invoke(killCount);
        onGameStarted.Invoke();

        Debug.Log("NEON PROTOCOL: Game started.");
    }

    // 暂停游戏：冻结时间
    public void PauseGame()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.Paused;
        Time.timeScale = 0f;

        onGamePaused.Invoke();
    }

    // 恢复游戏：恢复时间流速
    public void ResumeGame()
    {
        if (currentState != GameState.Paused)
            return;

        currentState = GameState.Playing;
        Time.timeScale = 1f;

        onGameResumed.Invoke();
    }

    // 敌人被击杀时调用：击杀数加一，达到目标则胜利
    public void NotifyEnemyKilled()
    {
        if (currentState != GameState.Playing)
            return;

        killCount++;
        onKillCountChanged.Invoke(killCount);

        Debug.Log($"Enemy defeated: {killCount}/{targetKillCount}");

        if (killCount >= targetKillCount)
            CompleteLevel();
    }

    // 玩家死亡时调用：进入失败状态并冻结时间
    public void NotifyPlayerDied()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.GameOver;
        Time.timeScale = 0f;

        onGameOver.Invoke();

        Debug.Log("NEON PROTOCOL: Game Over.");
    }

    // 关卡完成：进入胜利状态并冻结时间
    private void CompleteLevel()
    {
        currentState = GameState.Victory;
        Time.timeScale = 0f;

        onVictory.Invoke();

        Debug.Log("NEON PROTOCOL: Level Completed!");
    }

    // 重新开始：重新加载当前场景
    public void RestartLevel()
    {
        Time.timeScale = 1f;

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    // 销毁时恢复时间流速，避免影响下一场景
    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
