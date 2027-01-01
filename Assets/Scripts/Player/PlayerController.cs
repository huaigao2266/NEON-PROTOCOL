
using UnityEngine;
using UnityEngine.InputSystem;

// 玩家控制器：负责移动、瞄准和闪避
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

    private Rigidbody rb;

    private GameInputManager inputManager;
    private GameManager gameManager;

    private InputAction moveAction;
    private InputAction aimAction;
    private InputAction dodgeAction;

    private Vector2 moveInput;
    private Vector2 aimInput;

    private bool isDodging;
    private float dodgeTimer;
    private float dodgeCooldownTimer;
    private Vector3 dodgeDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        inputManager = FindObjectOfType<GameInputManager>();
        gameManager = FindObjectOfType<GameManager>();

        if (inputManager == null)
        {
            Debug.LogError("PlayerController：场景中没有 GameInputManager！");
            return;
        }

        moveAction = inputManager.GetAction("Move");
        aimAction = inputManager.GetAction("Aim");
        dodgeAction = inputManager.GetAction("Dodge");

        if (moveAction == null || aimAction == null || dodgeAction == null)
        {
            Debug.LogError("PlayerController：Move、Aim 或 Dodge 输入动作缺失！");
        }
    }

    private void OnEnable()
    {
        if (dodgeAction != null)
        {
            dodgeAction.performed += OnDodge;
        }
    }

    private void OnDisable()
    {
        if (dodgeAction != null)
        {
            dodgeAction.performed -= OnDodge;
        }

        moveInput = Vector2.zero;
        aimInput = Vector2.zero;
        isDodging = false;
    }

    private void Update()
    {
        if (gameManager != null &&
            gameManager.CurrentState != GameManager.GameState.Playing)
        {
            moveInput = Vector2.zero;
            aimInput = Vector2.zero;
            isDodging = false;
            return;
        }

        moveInput = moveAction != null
            ? moveAction.ReadValue<Vector2>()
            : Vector2.zero;

        aimInput = aimAction != null
            ? aimAction.ReadValue<Vector2>()
            : Vector2.zero;

        dodgeCooldownTimer -= Time.deltaTime;

        if (isDodging)
        {
            dodgeTimer -= Time.deltaTime;

            if (dodgeTimer <= 0f)
            {
                isDodging = false;
            }
        }
    }

    private void FixedUpdate()
    {
        if (gameManager != null &&
            gameManager.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        if (isDodging)
        {
            rb.MovePosition(
                rb.position +
                dodgeDirection * dodgeSpeed * Time.fixedDeltaTime
            );

            return;
        }

        Vector3 movement = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        if (movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }

        rb.MovePosition(
            rb.position +
            movement * moveSpeed * Time.fixedDeltaTime
        );

        RotatePlayer();
    }

    private void RotatePlayer()
    {
        Vector3 direction = new Vector3(
            aimInput.x,
            0f,
            aimInput.y
        );

        if (direction.sqrMagnitude < 0.01f)
        {
            return;
        }

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        Quaternion newRotation = Quaternion.Slerp(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);
    }

    private void OnDodge(InputAction.CallbackContext context)
    {
        if (gameManager != null &&
            gameManager.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        if (dodgeCooldownTimer > 0f || isDodging)
        {
            return;
        }

        Vector3 direction = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        if (direction.sqrMagnitude < 0.01f)
        {
            direction = transform.forward;
        }

        dodgeDirection = direction.normalized;
        isDodging = true;
        dodgeTimer = dodgeDuration;
        dodgeCooldownTimer = dodgeCooldown;
    }
}
