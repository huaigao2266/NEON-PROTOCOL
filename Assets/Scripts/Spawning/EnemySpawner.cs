
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// 敌人生成器：按间隔生成敌人，控制同时存活上限并统计数量
public class EnemySpawner : MonoBehaviour
{
    [Header("敌人预制体")]
    // 敌人预制体，生成时克隆它
    [SerializeField] private GameObject enemyPrefab;

    [Header("生成设置")]
    // 本关总共要生成的敌人数量
    [SerializeField] private int totalEnemies = 10;
    // 生成间隔（秒）
    [SerializeField] private float spawnInterval = 2f;
    // 生成半径：在此范围内随机位置生成
    [SerializeField] private float spawnRadius = 12f;
    // 同时存活的敌人上限
    [SerializeField] private int maxAliveEnemies = 5;

    [Header("生成状态")]
    // 是否在游戏开始时自动生成
    [SerializeField] private bool spawnOnStart = true;

    [Header("事件")]
    // 全部敌人生成完毕事件
    public UnityEvent onAllEnemiesSpawned;

    // 已生成的敌人数量
    private int spawnedCount;
    // 当前存活的敌人数量
    private int aliveCount;
    // 是否正在生成中
    private bool isSpawning;

    // 对外只读：已生成数量
    public int SpawnedCount => spawnedCount;
    // 对外只读：存活数量
    public int AliveCount => aliveCount;

    // 初始化：创建事件对象
    private void Awake()
    {
        onAllEnemiesSpawned ??= new UnityEvent();
    }

    // 开始时按设置决定是否自动生成
    private void Start()
    {
        if (spawnOnStart)
        {
            GameManager gameManager = FindObjectOfType<GameManager>();

            if (gameManager != null)
            {
                gameManager.BeginGame();
            }
            else
            {
                Debug.LogError("EnemySpawner: 场景中没有找到 GameManager！");
            }

            StartSpawning();
        }
    }

    // 开始生成敌人（已在生成或无预制体时不重复执行）
    public void StartSpawning()
    {
        if (isSpawning || enemyPrefab == null)
            return;

        StartCoroutine(SpawnRoutine());
    }

    // 生成协程：按间隔生成，直到达到总数
    private IEnumerator SpawnRoutine()
    {
        isSpawning = true;

        while (spawnedCount < totalEnemies)
        {
            if (aliveCount < maxAliveEnemies)
            {
                SpawnEnemy();
            }

            yield return new WaitForSeconds(spawnInterval);
        }

        isSpawning = false;
        onAllEnemiesSpawned.Invoke();

        Debug.Log("All enemies have been spawned.");
    }

    // 生成一个敌人并监听其死亡事件
    private void SpawnEnemy()
    {
        Vector2 randomPoint = Random.insideUnitCircle * spawnRadius;

        Vector3 spawnPosition = transform.position +
            new Vector3(randomPoint.x, 0f, randomPoint.y);

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        spawnedCount++;
        aliveCount++;

        EnemyHealth health = enemy.GetComponent<EnemyHealth>();

        if (health != null)
        {
            health.onDeath.AddListener(OnEnemyDied);
        }
        else
        {
            Debug.LogWarning(
                "Enemy prefab is missing EnemyHealth component."
            );
        }
    }

    // 敌人死亡时调用：存活数量减一
    private void OnEnemyDied()
    {
        aliveCount = Mathf.Max(0, aliveCount - 1);
    }
}
