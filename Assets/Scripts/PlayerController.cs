using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private bool faceMoveDirection = true;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float runMultiplier = 1.8f;

    [Header("Painting")]
    [Tooltip("Movement speed multiplier while painting. Set to 0 to lock movement.")]
    [SerializeField] private float paintingSpeedMultiplier = 0.5f;
    [Tooltip("Name of the paint action in your Input Actions asset (only used to show the key name in the prompt).")]
    [SerializeField] private string paintActionName = "Paint";

    [SerializeField] private Animator animator;

    private Rigidbody rb;
    private PlayerInput playerInput;
    private Vector2 moveInput;
    private bool isGrounded;
    private bool isRunning;
    private bool isPaintHeld;

    private int lastPaintFrame = -10;

    public bool IsPaintHeld => isPaintHeld;

    public bool IsPainting => Time.frameCount - lastPaintFrame <= 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponentInParent<PlayerInput>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void OnDisable()
    {
        isPaintHeld = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetPainting(false);
    }

    void Update()
    {
        UpdateAnimator();

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetPainting(IsPainting);
    }

    public void NotifyPainting()
    {
        lastPaintFrame = Time.frameCount;
    }

    public string GetPaintKeyName()
    {
        if (playerInput != null && playerInput.actions != null)
        {
            InputAction action = playerInput.actions.FindAction(paintActionName);
            if (action != null)
                return action.GetBindingDisplayString();
        }

        return "the paint key";
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void Run(InputAction.CallbackContext context)
    {
        if (context.performed)
            isRunning = true;
        else if (context.canceled)
            isRunning = false;
    }


    public void Paint(InputAction.CallbackContext context)
    {
        if (context.performed)
            isPaintHeld = true;
        else if (context.canceled)
            isPaintHeld = false;
    }

    

    void FixedUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 movement = forward * moveInput.y + right * moveInput.x;

        float currentMoveSpeed = isRunning ? moveSpeed * runMultiplier : moveSpeed;
        if (IsPainting)
            currentMoveSpeed *= paintingSpeedMultiplier;

        Vector3 velocity = rb.linearVelocity;
        velocity.x = movement.x * currentMoveSpeed;
        velocity.z = movement.z * currentMoveSpeed;
        rb.linearVelocity = velocity;

        if (faceMoveDirection && movement.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, 10f * Time.fixedDeltaTime));
        }
    }

    void OnCollisionStay(Collision collision)
    {
        isGrounded = true;
    }

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }

    void UpdateAnimator()
    {
        if (animator == null) return;

        float inputMagnitude = new Vector3(moveInput.x, 0f, moveInput.y).magnitude;
        animator.SetFloat("Speed", inputMagnitude);
        animator.SetBool("Run", isRunning && inputMagnitude > 0.01f);
        animator.SetBool("IsPainting", IsPainting);
    }
}