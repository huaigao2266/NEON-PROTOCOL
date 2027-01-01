using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>管理关卡状态、击杀进度、暂停、胜利与失败。</summary>
public class GameManager : MonoBehaviour
{
    public enum GameState { Ready, Playing, Paused, Victory, GameOver }

    [Header("关卡设置")]
    [SerializeField] private int targetKillCount = 10;

    [Header("游戏事件")]
    public UnityEvent onGameStarted;
    public UnityEvent onGamePaused;
    public UnityEvent onGameResumed;
    public UnityEvent onVictory;
    public UnityEvent onGameOver;
    public UnityEvent<int> onKillCountChanged;

    private GameState currentState = GameState.Ready;
    private int killCount;

    public GameState CurrentState => currentState;
    public int KillCount => killCount;
    public int TargetKillCount => targetKillCount;

    private void Awake()
    {
        Time.timeScale = 1f;
        targetKillCount = Mathf.Max(1, targetKillCount);
        onGameStarted ??= new UnityEvent();
        onGamePaused ??= new UnityEvent();
        onGameResumed ??= new UnityEvent();
        onVictory ??= new UnityEvent();
        onGameOver ??= new UnityEvent();
        onKillCountChanged ??= new UnityEvent<int>();
    }

    public void ConfigureTargetKillCount(int count)
    {
        targetKillCount = Mathf.Max(1, count);
    }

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

    public void PauseGame()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.Paused;
        Time.timeScale = 0f;
        onGamePaused.Invoke();
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused)
            return;

        currentState = GameState.Playing;
        Time.timeScale = 1f;
        onGameResumed.Invoke();
    }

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

    public void NotifyPlayerDied()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.GameOver;
        Time.timeScale = 0f;
        onGameOver.Invoke();
        Debug.Log("NEON PROTOCOL: Game Over.");
    }

    private void CompleteLevel()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.Victory;
        Time.timeScale = 0f;
        onVictory.Invoke();
        Debug.Log("NEON PROTOCOL: Level Completed!");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
