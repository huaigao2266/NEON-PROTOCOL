using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
// 敌人 AI：追踪玩家、转向玩家并在攻击范围内攻击
public class EnemyAI : MonoBehaviour
{
    [Header("目标")]
    // 追踪目标：玩家的位置
    [SerializeField] private Transform player;

    [Header("移动设置")]
    // 移动速度
    [SerializeField] private float moveSpeed = 2.8f; // 中文注释：降低追击速度，给玩家拉开距离的空间
    // 转向速度
    [SerializeField] private float rotationSpeed = 8f;
    // 停止移动的距离（离玩家多近停下）
    [SerializeField] private float stopDistance = 1.8f;

    [Header("攻击设置")]
    // 攻击范围
    [SerializeField] private float attackRange = 2f;
    // 每次攻击的伤害
    [SerializeField] private float attackDamage = 6f; // 中文注释：单次伤害下调，避免多敌人围攻快速掉血
    // 攻击间隔（秒）
    [SerializeField] private float attackInterval = 2.2f; // 中文注释：攻击间隔拉长，节奏更可读

    // 敌人刚体，用于物理移动
    private Rigidbody rb;
    // 敌人自身生命值组件（死亡后停止行动）
    private EnemyHealth enemyHealth;
    // 下一次可攻击的时间
    private float nextAttackTime;

    // 初始化：获取刚体与生命值组件，锁定旋转
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        enemyHealth = GetComponent<EnemyHealth>();

        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    // 开始时查找玩家
    private void Start()
    {
        FindPlayer();
        // 中文注释：敌人生成后先延迟首次攻击，并随机错开，避免所有敌人同帧出手。
        nextAttackTime = Time.time + 1.2f + Random.Range(0f, 0.8f);
    }

    // 每帧：玩家在攻击范围内时尝试攻击
    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
            return;
        }

        if (enemyHealth != null && enemyHealth.IsDead)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackRange)
        {
            TryAttack();
        }
    }

    // 物理帧：朝玩家移动并平滑转向玩家
    private void FixedUpdate()
    {
        if (player == null)
            return;

        if (enemyHealth != null && enemyHealth.IsDead)
            return;

        Vector3 direction = player.position - rb.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= 0.01f)
            return;

        direction.Normalize();

        if (distance > stopDistance)
        {
            rb.MovePosition(
                rb.position + direction * moveSpeed * Time.fixedDeltaTime
            );
        }

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        rb.MoveRotation(
            Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            )
        );
    }

    // 按 Player 标签查找玩家对象
    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    // 尝试攻击：间隔到达时对玩家造成伤害
    private void TryAttack()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackInterval * Random.Range(0.9f, 1.25f); // 中文注释：攻击间隔带随机抖动，错开围攻节奏

        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (health != null && !health.IsDead)
        {
            health.TakeDamage(attackDamage);
        }
    }
}
