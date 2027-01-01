
using UnityEngine;
using UnityEngine.InputSystem;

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

    [Header("输入设置")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference aimAction;
    [SerializeField] private InputActionReference dodgeAction;

    private Rigidbody rb;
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
    }

    private void OnEnable()
    {
        moveAction?.action.Enable();
        aimAction?.action.Enable();
        dodgeAction?.action.Enable();

        if (dodgeAction != null)
            dodgeAction.action.performed += OnDodge;
    }

    private void OnDisable()
    {
        if (dodgeAction != null)
            dodgeAction.action.performed -= OnDodge;

        moveAction?.action.Disable();
        aimAction?.action.Disable();
        dodgeAction?.action.Disable();
    }

    private void Update()
    {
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
