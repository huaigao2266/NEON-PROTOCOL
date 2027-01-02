using UnityEngine;
using UnityEngine.Events;

// 玩家生命值：负责受伤、治疗、死亡及血量变化通知
public class PlayerHealth : MonoBehaviour
{
    [Header("生命值设置")]
    // 最大生命值
    [SerializeField] private float maxHealth = 100f;
    // 中文注释：开局保护秒数，进入战斗后先给玩家反应和移动时间，避免截图时已被围殴致死。
    [SerializeField] private float spawnProtectionSeconds = 5f;
    // 中文注释：每次受伤后的短暂无敌，防止多个敌人同一瞬间叠加伤害瞬间秒杀。
    [SerializeField] private float hitInvulnerabilitySeconds = 0.6f;

    [Header("事件")]
    // 血量变化事件（当前血量, 最大血量），供 UI 血条使用
    public UnityEvent<float, float> onHealthChanged;
    // 玩家死亡事件
    public UnityEvent onDeath;

    // 当前生命值
    private float currentHealth;
    // 是否已死亡
    private bool isDead;

    [Header("受伤保护")]
    [SerializeField] private float spawnInvulnerability = 6f;
    [SerializeField] private float damageCooldown = 0.65f;
    private float invulnerableUntil;
    private float nextDamageTime;
    // 中文注释：无敌截止时间（开局保护与受击无敌共用）。
    private float invulnerableUntil;

    // 对外只读：当前生命值
    public float CurrentHealth => currentHealth;
    // 对外只读：最大生命值
    public float MaxHealth => maxHealth;
    // 对外只读：是否已死亡
    public bool IsDead => isDead;

    // 初始化：血量回满，创建事件对象
    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;
        invulnerableUntil = Time.time + Mathf.Max(0f, spawnProtectionSeconds);
        Debug.Log("NEON PROTECTION: spawn protection " + spawnProtectionSeconds + "s");
        onHealthChanged ??= new UnityEvent<float, float>();
        onDeath ??= new UnityEvent();
    }

    // 受伤：扣血并通知 UI，血量归零时死亡
    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        // 中文注释：保护期内不受伤害；受击后进入短暂无敌，拉开敌人攻击节奏。
        if (Time.time < invulnerableUntil)
            return;
        invulnerableUntil = Time.time + Mathf.Max(0f, hitInvulnerabilitySeconds);

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        onHealthChanged.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0f)
            Die();
    }

    // 治疗：恢复血量，不超过最大值
    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        onHealthChanged.Invoke(currentHealth, maxHealth);
    }

    // 回满血量
    public void RestoreFullHealth()
    {
        if (isDead)
            return;

        currentHealth = maxHealth;
        onHealthChanged.Invoke(currentHealth, maxHealth);
    }

    // 死亡处理：标记死亡并触发死亡事件
    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        onDeath.Invoke();

        // 通知游戏管理器：玩家死亡，结束当前游戏
        GameManager gameManager = FindObjectOfType<GameManager>();

        if (gameManager != null)
        {
            gameManager.NotifyPlayerDied();
        }

        Debug.Log("NEON PROTOCOL: Player defeated.");
    }
}
