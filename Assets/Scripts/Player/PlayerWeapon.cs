
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public interface IDamageable
{
    void TakeDamage(float damage);
}

public class PlayerWeapon : MonoBehaviour
{
    [Header("武器参数")]
    [SerializeField] private float damage = 20f;
    [SerializeField] private float fireRate = 8f;
    [SerializeField] private float range = 30f;

    [Header("弹药设置")]
    [SerializeField] private int magazineCapacity = 30;
    [SerializeField] private float reloadDuration = 1.5f;

    [Header("射击位置")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private LayerMask hitLayers = ~0;

    [Header("事件")]
    public UnityEvent<int, int> onAmmoChanged;
    public UnityEvent onReloadStarted;
    public UnityEvent onReloadFinished;

    private GameInputManager inputManager;
    private GameManager gameManager;
    private PlayerHealth playerHealth;

    private InputAction fireAction;
    private InputAction reloadAction;

    private bool inputInitialized;
    private bool inputSubscribed;

    private int currentAmmo;
    private float nextFireTime;
    private bool isReloading;
    private float reloadTimer;

    public int CurrentAmmo => currentAmmo;
    public int MagazineCapacity => magazineCapacity;
    public bool IsReloading => isReloading;

    private void Awake()
    {
        magazineCapacity = Mathf.Max(1, magazineCapacity);
        reloadDuration = Mathf.Max(0.1f, reloadDuration);
        fireRate = Mathf.Max(0.1f, fireRate);
        range = Mathf.Max(0.1f, range);

        currentAmmo = magazineCapacity;

        onAmmoChanged ??= new UnityEvent<int, int>();
        onReloadStarted ??= new UnityEvent();
        onReloadFinished ??= new UnityEvent();
    }

    private void Start()
    {
        inputManager = FindObjectOfType<GameInputManager>();
        gameManager = FindObjectOfType<GameManager>();
        playerHealth = GetComponent<PlayerHealth>();

        if (inputManager == null)
        {
            Debug.LogError("PlayerWeapon：场景中没有 GameInputManager！");
            return;
        }

        fireAction = inputManager.GetAction("Fire");
        reloadAction = inputManager.GetAction("Reload");

        if (fireAction == null || reloadAction == null)
        {
            Debug.LogError("PlayerWeapon：Fire 或 Reload 输入动作缺失！");
            return;
        }

        inputInitialized = true;
        SubscribeInput();
    }

    private void OnEnable()
    {
        if (inputInitialized)
        {
            SubscribeInput();
        }
    }

    private void OnDisable()
    {
        UnsubscribeInput();
    }

    private void SubscribeInput()
    {
        if (!inputInitialized || inputSubscribed)
            return;

        reloadAction.performed += OnReloadInput;
        inputSubscribed = true;
    }

    private void UnsubscribeInput()
    {
        if (!inputSubscribed)
            return;

        reloadAction.performed -= OnReloadInput;
        inputSubscribed = false;
    }

    private void Update()
    {
        if (playerHealth != null && playerHealth.IsDead)
            return;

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

        if (fireAction != null && fireAction.IsPressed())
        {
            TryFire();
        }
    }

    private void TryFire()
    {
        if (Time.time < nextFireTime)
            return;

        if (currentAmmo <= 0)
        {
            StartReload();
            return;
        }

        nextFireTime = Time.time + 1f / fireRate;

        currentAmmo--;
        onAmmoChanged.Invoke(currentAmmo, magazineCapacity);

        FireRaycast();
    }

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

    private void OnReloadInput(InputAction.CallbackContext context)
    {
        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (gameManager != null &&
            gameManager.CurrentState != GameManager.GameState.Playing)
            return;

        StartReload();
    }

    public void StartReload()
    {
        if (isReloading || currentAmmo >= magazineCapacity)
            return;

        isReloading = true;
        reloadTimer = reloadDuration;

        onReloadStarted.Invoke();
    }

    private void FinishReload()
    {
        currentAmmo = magazineCapacity;
        isReloading = false;

        onAmmoChanged.Invoke(currentAmmo, magazineCapacity);
        onReloadFinished.Invoke();
    }
}
