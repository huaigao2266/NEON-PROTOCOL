
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
// 玩家控制器：负责玩家移动、瞄准转向和闪避
public class PlayerController : MonoBehaviour
{
    [Header("移动设置")]
    // 移动速度
    [SerializeField] private float moveSpeed = 6f;
    // 转向速度
    [SerializeField] private float rotationSpeed = 15f;

    [Header("闪避设置")]
    // 闪避时的移动速度
    [SerializeField] private float dodgeSpeed = 12f;
    // 闪避持续时间（秒）
    [SerializeField] private float dodgeDuration = 0.2f;
    // 闪避冷却时间（秒）
    [SerializeField] private float dodgeCooldown = 0.8f;

    [Header("输入设置")]
    // 移动输入（摇杆/按键）
    [SerializeField] private InputActionReference moveAction;
    // 瞄准输入，决定玩家朝向
    [SerializeField] private InputActionReference aimAction;
    // 闪避输入
    [SerializeField] private InputActionReference dodgeAction;

    // 玩家刚体，用于物理移动
    private Rigidbody rb;
    // 当前移动输入方向
    private Vector2 moveInput;
    // 当前瞄准输入方向
    private Vector2 aimInput;

    // 是否正在闪避
    private bool isDodging;
    // 闪避剩余时间计时
    private float dodgeTimer;
    // 闪避冷却剩余时间计时
    private float dodgeCooldownTimer;
    // 本次闪避的方向
    private Vector3 dodgeDirection;

    // 初始化：获取刚体，锁定旋转并开启插值使移动更平滑
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    // 启用时：开启输入动作并监听闪避按键
    private void OnEnable()
    {
        moveAction?.action.Enable();
        aimAction?.action.Enable();
        dodgeAction?.action.Enable();

        if (dodgeAction != null)
            dodgeAction.action.performed += OnDodge;
    }

    // 禁用时：取消监听并关闭输入动作
    private void OnDisable()
    {
        if (dodgeAction != null)
            dodgeAction.action.performed -= OnDodge;

        moveAction?.action.Disable();
        aimAction?.action.Disable();
        dodgeAction?.action.Disable();
    }

    // 每帧：读取移动/瞄准输入，更新闪避与冷却计时
    private void Update()
    {
        // 非游戏进行状态下禁止玩家操作
        GameManager gameManager = FindObjectOfType<GameManager>();

        if (gameManager != null &&
            gameManager.CurrentState != GameManager.GameState.Playing)
        {
            moveInput = Vector2.zero;
            aimInput = Vector2.zero;
            return;
        }

        moveInput = moveAction != null
            ? moveAction.action.ReadValue<Vector2>()
            : Vector2.zero;

        aimInput = aimAction != null
            ? aimAction.action.ReadValue<Vector2>()
            : Vector2.zero;

        dodgeCooldownTimer -= Time.deltaTime;

        if (isDodging)
        {
            dodgeTimer -= Time.deltaTime;

            if (dodgeTimer <= 0f)
                isDodging = false;
        }
    }

    // 物理帧：按输入移动玩家，闪避时沿闪避方向快速移动
    private void FixedUpdate()
    {
        if (isDodging)
        {
            rb.MovePosition(
                rb.position + dodgeDirection * dodgeSpeed * Time.fixedDeltaTime
            );
            return;
        }

        Vector3 movement = new Vector3(
            moveInput.x, 0f, moveInput.y
        );

        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        rb.MovePosition(
            rb.position + movement * moveSpeed * Time.fixedDeltaTime
        );

        RotatePlayer();
    }

    // 根据瞄准输入平滑旋转玩家朝向
    private void RotatePlayer()
    {
        Vector3 direction = new Vector3(
            aimInput.x, 0f, aimInput.y
        );

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        Quaternion newRotation = Quaternion.Slerp(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);
    }

    // 触发闪避：冷却结束时沿移动方向（无输入则向前）闪避
    private void OnDodge(InputAction.CallbackContext context)
    {
        if (dodgeCooldownTimer > 0f || isDodging)
            return;

        Vector3 direction = new Vector3(
            moveInput.x, 0f, moveInput.y
        );

        if (direction.sqrMagnitude < 0.01f)
            direction = transform.forward;

        dodgeDirection = direction.normalized;
        isDodging = true;
        dodgeTimer = dodgeDuration;
        dodgeCooldownTimer = dodgeCooldown;
    }
}
