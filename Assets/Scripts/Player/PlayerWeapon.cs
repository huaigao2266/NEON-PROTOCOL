
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

// 可受伤接口：实现此接口的对象可被武器命中扣血（如敌人）
public interface IDamageable
{
    // 受伤方法，参数为伤害值
    void TakeDamage(float damage);
}

// 玩家武器：负责射击、弹药、换弹和射线命中判定
public class PlayerWeapon : MonoBehaviour
{
    [Header("武器参数")]
    // 每发子弹的伤害
    [SerializeField] private float damage = 20f;
    // 射速（每秒发射次数）
    [SerializeField] private float fireRate = 8f;
    // 射程（米）
    [SerializeField] private float range = 30f;

    [Header("弹药设置")]
    // 弹匣容量
    [SerializeField] private int magazineCapacity = 30;
    // 换弹所需时间（秒）
    [SerializeField] private float reloadDuration = 1.5f;

    [Header("射击位置")]
    // 枪口位置，射线从此处发出
    [SerializeField] private Transform muzzle;
    // 可被击中的物理层
    [SerializeField] private LayerMask hitLayers = ~0;

    [Header("输入设置")]
    // 开火输入
    [SerializeField] private InputActionReference fireAction;
    // 换弹输入
    [SerializeField] private InputActionReference reloadAction;

    [Header("事件")]
    // 弹药变化事件（当前弹药, 弹匣容量），供 UI 使用
    public UnityEvent<int, int> onAmmoChanged;
    // 开始换弹事件
    public UnityEvent onReloadStarted;
    // 换弹完成事件
    public UnityEvent onReloadFinished;

    // 当前弹匣内弹药数
    private int currentAmmo;
    // 下一发可开火的时间（射速限制）
    private float nextFireTime;
    // 是否正在换弹
    private bool isReloading;
    // 换弹剩余时间计时
    private float reloadTimer;

    // 对外只读：当前弹药数
    public int CurrentAmmo => currentAmmo;
    // 对外只读：弹匣容量
    public int MagazineCapacity => magazineCapacity;
    // 对外只读：是否正在换弹
    public bool IsReloading => isReloading;

    // 初始化：弹药装满，创建事件对象
    private void Awake()
    {
        magazineCapacity = Mathf.Max(1, magazineCapacity);
        currentAmmo = magazineCapacity;

        onAmmoChanged ??= new UnityEvent<int, int>();
        onReloadStarted ??= new UnityEvent();
        onReloadFinished ??= new UnityEvent();
    }

    // 启用时：开启开火/换弹输入并监听换弹按键
    private void OnEnable()
    {
        fireAction?.action.Enable();
        reloadAction?.action.Enable();

        if (reloadAction != null)
            reloadAction.action.performed += OnReloadInput;
    }

    // 禁用时：取消监听并关闭输入
    private void OnDisable()
    {
        if (reloadAction != null)
            reloadAction.action.performed -= OnReloadInput;

        fireAction?.action.Disable();
        reloadAction?.action.Disable();
    }

    // 每帧：换弹计时；按住开火键时尝试射击
    private void Update()
    {
        // 游戏结束或玩家死亡后停止武器操作
        PlayerHealth playerHealth = GetComponent<PlayerHealth>();

        if (playerHealth != null && playerHealth.IsDead)
            return;

        GameManager gameManager = FindObjectOfType<GameManager>();

        if (gameManager != null &&
            gameManager.CurrentState != GameManager.GameState.Playing)
            return;

        if (isReloading)
        {
            reloadTimer -= Time.deltaTime;

            if (reloadTimer <= 0f)
                FinishReload();

            return;
        }

        if (fireAction != null &&
            fireAction.action.IsPressed())
        {
            TryFire();
        }
    }

    // 尝试开火：检查射速与弹药，无弹时自动换弹
    private void TryFire()
    {
        if (Time.time < nextFireTime)
            return;

        if (currentAmmo <= 0)
        {
            StartReload();
            return;
        }

        nextFireTime = Time.time + 1f / Mathf.Max(0.1f, fireRate);

        currentAmmo--;
        onAmmoChanged.Invoke(currentAmmo, magazineCapacity);

        FireRaycast();
    }

    // 发射射线：命中可受伤目标时造成伤害
    private void FireRaycast()
    {
        Transform origin = muzzle != null ? muzzle : transform;

        if (Physics.Raycast(
            origin.position,
            origin.forward,
            out RaycastHit hit,
            range,
            hitLayers,
            QueryTriggerInteraction.Ignore))
        {
            MonoBehaviour[] components =
                hit.collider.GetComponentsInParent<MonoBehaviour>();

            foreach (MonoBehaviour component in components)
            {
                if (component is IDamageable target)
                {
                    target.TakeDamage(damage);
                    break;
                }
            }

            Debug.DrawLine(
                origin.position,
                hit.point,
                Color.red,
                0.2f
            );
        }
    }

    // 按下换弹键时开始换弹
    private void OnReloadInput(InputAction.CallbackContext context)
    {
        StartReload();
    }

    // 开始换弹：未在换弹且弹药未满时生效
    public void StartReload()
    {
        if (isReloading || currentAmmo >= magazineCapacity)
            return;

        isReloading = true;
        reloadTimer = reloadDuration;

        onReloadStarted.Invoke();
    }

    // 换弹完成：弹药回满并通知 UI
    private void FinishReload()
    {
        currentAmmo = magazineCapacity;
        isReloading = false;

        onAmmoChanged.Invoke(currentAmmo, magazineCapacity);
        onReloadFinished.Invoke();
    }
}
