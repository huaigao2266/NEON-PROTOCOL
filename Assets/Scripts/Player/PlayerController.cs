using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// 玩家移动、瞄准、闪避和技能输入。
/// 触屏虚拟 Gamepad 与实体 Gamepad 共用同一套 Input Actions。
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("移动设置")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 15f;

    [Header("闪避设置")]
    [SerializeField] private float dodgeSpeed = 12f;
    [SerializeField] private float dodgeDuration = 0.2f;
    [SerializeField] private float dodgeCooldown = 0.8f;

    [Header("技能设置")]
    [SerializeField] private float skillCooldown = 5f;
    [SerializeField] private UnityEvent onSkillRequested = new UnityEvent();

    private Rigidbody rb;
    private GameInputManager inputManager;
    private GameManager gameManager;

    private InputAction moveAction;
    private InputAction aimAction;
    private InputAction dodgeAction;
    private InputAction skillAction;

    private Vector2 moveInput;
    private Vector2 aimInput;
    private bool isDodging;
    private float dodgeTimer;
    private float dodgeCooldownTimer;
    private float skillCooldownTimer;
    private Vector3 dodgeDirection;
    private bool inputBound;

    public UnityEvent OnSkillRequested => onSkillRequested;
    public bool IsDodging => isDodging;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        gameManager = FindObjectOfType<GameManager>();
    }

    private void Start()
    {
        TryBindInput();
    }

    private void OnEnable()
    {
        if (inputBound)
            SubscribeInput();
    }

    private void OnDisable()
    {
        UnsubscribeInput();
        moveInput = Vector2.zero;
        aimInput = Vector2.zero;
        isDodging = false;
    }

    private void Update()
    {
        // 管理器可能比玩家更晚完成 Awake；未绑定时持续安全重试。
        if (!inputBound)
            TryBindInput();

        if (gameManager != null &&
            gameManager.CurrentState != GameManager.GameState.Playing)
        {
            moveInput = Vector2.zero;
            aimInput = Vector2.zero;
            isDodging = false;
            return;
        }

        moveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        aimInput = aimAction != null ? aimAction.ReadValue<Vector2>() : Vector2.zero;

        dodgeCooldownTimer = Mathf.Max(0f, dodgeCooldownTimer - Time.deltaTime);
        skillCooldownTimer = Mathf.Max(0f, skillCooldownTimer - Time.deltaTime);

        if (isDodging)
        {
            dodgeTimer -= Time.deltaTime;
            if (dodgeTimer <= 0f)
                isDodging = false;
        }
    }

    private void FixedUpdate()
    {
        if (gameManager != null &&
            gameManager.CurrentState != GameManager.GameState.Playing)
            return;

        if (isDodging)
        {
            rb.MovePosition(
                rb.position + dodgeDirection * dodgeSpeed * Time.fixedDeltaTime);
            return;
        }

        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);
        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
        RotatePlayer();
    }

    private void TryBindInput()
    {
        if (inputBound)
            return;

        if (inputManager == null)
            inputManager = FindObjectOfType<GameInputManager>();

        if (inputManager == null || !inputManager.EnsureInitialized())
            return;

        moveAction = inputManager.GetAction("Move");
        aimAction = inputManager.GetAction("Aim");
        dodgeAction = inputManager.GetAction("Dodge");
        skillAction = inputManager.GetAction("Skill");

        if (moveAction == null || aimAction == null ||
            dodgeAction == null || skillAction == null)
            return;

        inputBound = true;
        if (isActiveAndEnabled)
            SubscribeInput();

        Debug.Log("PlayerController：玩家输入绑定完成。", this);
    }

    private void SubscribeInput()
    {
        if (dodgeAction != null)
            dodgeAction.performed += OnDodge;
        if (skillAction != null)
            skillAction.performed += OnSkill;
    }

    private void UnsubscribeInput()
    {
        if (dodgeAction != null)
            dodgeAction.performed -= OnDodge;
        if (skillAction != null)
            skillAction.performed -= OnSkill;
    }

    private void RotatePlayer()
    {
        Vector3 direction = new Vector3(aimInput.x, 0f, aimInput.y);
        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        Quaternion newRotation = Quaternion.Slerp(
            rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(newRotation);
    }

    private void OnDodge(InputAction.CallbackContext context)
    {
        if (!CanReceiveGameplayInput() || dodgeCooldownTimer > 0f || isDodging)
            return;

        Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);
        if (direction.sqrMagnitude < 0.01f)
            direction = transform.forward;

        dodgeDirection = direction.normalized;
        isDodging = true;
        dodgeTimer = Mathf.Max(0.05f, dodgeDuration);
        dodgeCooldownTimer = Mathf.Max(0f, dodgeCooldown);
    }

    private void OnSkill(InputAction.CallbackContext context)
    {
        if (!CanReceiveGameplayInput() || skillCooldownTimer > 0f)
            return;

        skillCooldownTimer = Mathf.Max(0f, skillCooldown);
        onSkillRequested.Invoke();
    }

    private bool CanReceiveGameplayInput()
    {
        return gameManager == null ||
               gameManager.CurrentState == GameManager.GameState.Playing;
    }
}
