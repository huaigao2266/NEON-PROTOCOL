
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

    [Header("输入设置")]
    [SerializeField] private InputActionReference fireAction;
    [SerializeField] private InputActionReference reloadAction;

    [Header("事件")]
    public UnityEvent<int, int> onAmmoChanged;
    public UnityEvent onReloadStarted;
    public UnityEvent onReloadFinished;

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
        currentAmmo = magazineCapacity;

        onAmmoChanged ??= new UnityEvent<int, int>();
        onReloadStarted ??= new UnityEvent();
        onReloadFinished ??= new UnityEvent();
    }

    private void OnEnable()
    {
        fireAction?.action.Enable();
        reloadAction?.action.Enable();

        if (reloadAction != null)
            reloadAction.action.performed += OnReloadInput;
    }

    private void OnDisable()
    {
        if (reloadAction != null)
            reloadAction.action.performed -= OnReloadInput;

        fireAction?.action.Disable();
        reloadAction?.action.Disable();
    }

    private void Update()
    {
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
