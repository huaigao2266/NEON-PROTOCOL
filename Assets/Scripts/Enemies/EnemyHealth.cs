
using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("敌人生命值")]
    [SerializeField] private float maxHealth = 60f;

    [Header("死亡设置")]
    [SerializeField] private float destroyDelay = 0.2f;

    [Header("事件")]
    public UnityEvent onDamaged;
    public UnityEvent onDeath;

    private float currentHealth;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;

        onDamaged ??= new UnityEvent();
        onDeath ??= new UnityEvent();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        onDamaged.Invoke();

        if (currentHealth <= 0f)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        onDeath.Invoke();

        Debug.Log($"{gameObject.name} defeated.");

        Destroy(gameObject, destroyDelay);
    }
}
