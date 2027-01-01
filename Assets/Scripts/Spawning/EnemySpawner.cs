
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EnemySpawner : MonoBehaviour
{
    [Header("敌人预制体")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("生成设置")]
    [SerializeField] private int totalEnemies = 10;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnRadius = 12f;
    [SerializeField] private int maxAliveEnemies = 5;

    [Header("生成状态")]
    [SerializeField] private bool spawnOnStart = true;

    [Header("事件")]
    public UnityEvent onAllEnemiesSpawned;

    private int spawnedCount;
    private int aliveCount;
    private bool isSpawning;

    public int SpawnedCount => spawnedCount;
    public int AliveCount => aliveCount;

    private void Awake()
    {
        onAllEnemiesSpawned ??= new UnityEvent();
    }

    private void Start()
    {
        if (spawnOnStart)
            StartSpawning();
    }

    public void StartSpawning()
    {
        if (isSpawning || enemyPrefab == null)
            return;

        StartCoroutine(SpawnRoutine());
    }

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

    private void OnEnemyDied()
    {
        aliveCount = Mathf.Max(0, aliveCount - 1);
    }
}
