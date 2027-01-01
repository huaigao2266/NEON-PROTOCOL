
using UnityEngine;
using UnityEngine.Events;

// 敌人生命值：负责受伤、死亡判定及死亡通知
public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("敌人生命值")]
    // 最大生命值
    [SerializeField] private float maxHealth = 60f;

    [Header("死亡设置")]
    // 死亡后延迟销毁的时间（秒）
    [SerializeField] private float destroyDelay = 0.2f;

    [Header("事件")]
    // 受伤事件
    public UnityEvent onDamaged;
    // 死亡事件（生成器/游戏管理器靠它计数）
    public UnityEvent onDeath;

    // 当前生命值
    private float currentHealth;
    // 是否已死亡
    private bool isDead;

    // 对外只读：当前生命值
    public float CurrentHealth => currentHealth;
    // 对外只读：是否已死亡
    public bool IsDead => isDead;

    // 初始化：血量回满，创建事件对象
    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;

        onDamaged ??= new UnityEvent();
        onDeath ??= new UnityEvent();
    }

    // 受伤：扣血，血量归零时死亡
    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        onDamaged.Invoke();

        if (currentHealth <= 0f)
            Die();
    }

    // 死亡处理：触发死亡事件并延迟销毁自身
    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        onDeath.Invoke();
        // 通知游戏管理器，敌人死亡并增加击杀数
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.NotifyEnemyKilled();
        }

        Debug.Log($"{gameObject.name} defeated.");

        Destroy(gameObject, destroyDelay);
    }
}
