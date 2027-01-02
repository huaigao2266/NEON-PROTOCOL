using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>按间隔生成敌人，并维护生成数与存活数。</summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("敌人预制体")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("生成设置")]
    [SerializeField] private int totalEnemies = 10;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float spawnRadius = 12f;
    [SerializeField] private int maxAliveEnemies = 5;
    [SerializeField] private float spawnHeight = 1f;

    [Header("生成状态")]
    [SerializeField] private bool spawnOnStart = true;

    [Header("事件")]
    public UnityEvent onAllEnemiesSpawned;

    private int spawnedCount;
    private int aliveCount;
    private bool isSpawning;

    public int SpawnedCount => spawnedCount;
    public int AliveCount => aliveCount;
    public bool IsSpawning => isSpawning;

    private void Awake()
    {
        onAllEnemiesSpawned ??= new UnityEvent();
    }

    private void Start()
    {
        if (!spawnOnStart)
            return;

        GameManager manager = FindObjectOfType<GameManager>();
        if (manager != null)
            manager.BeginGame();
        else
            Debug.LogError("EnemySpawner：场景中没有 GameManager！", this);

        StartSpawning();
    }

    public void Configure(GameObject prefab, int count, float interval,
        float radius, int aliveLimit, bool autoStart)
    {
        enemyPrefab = prefab;
        totalEnemies = Mathf.Max(1, count);
        spawnInterval = Mathf.Max(0.1f, interval);
        spawnRadius = Mathf.Max(1f, radius);
        maxAliveEnemies = Mathf.Max(1, aliveLimit);
        spawnOnStart = autoStart;
    }

    public void StartSpawning()
    {
        if (isSpawning)
            return;

        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawner：Enemy Prefab 未配置，取消生成。", this);
            return;
        }

        if (spawnedCount >= totalEnemies)
            return;

        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        isSpawning = true;

        // 中文注释：开局先等 2.5 秒再刷第一只敌人，配合玩家开局保护。
        yield return new WaitForSeconds(2.5f);

        while (spawnedCount < totalEnemies)
        {
            if (aliveCount < maxAliveEnemies)
                SpawnEnemy();

            yield return new WaitForSeconds(spawnInterval);
        }

        isSpawning = false;
        onAllEnemiesSpawned.Invoke();
        Debug.Log("EnemySpawner：本关敌人已全部生成。");
    }

    private void SpawnEnemy()
    {
        // 中文注释：环形刷怪（0.7~1.0 倍半径），避免敌人直接刷在玩家脸上。
        Vector2 randomPoint = Random.insideUnitCircle.normalized *
            spawnRadius * Random.Range(0.7f, 1f);
        Vector3 spawnPosition = transform.position +
            new Vector3(randomPoint.x, spawnHeight, randomPoint.y);

        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        enemy.name = "Enemy_" + spawnedCount.ToString("00");
        enemy.SetActive(true);

        spawnedCount++;
        aliveCount++;

        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (health != null)
            health.onDeath.AddListener(OnEnemyDied);
        else
            Debug.LogWarning("Enemy Prefab 缺少 EnemyHealth 组件。", enemy);
    }

    private void OnEnemyDied()
    {
        aliveCount = Mathf.Max(0, aliveCount - 1);
    }
}
