using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private bool faceMoveDirection = true;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float runMultiplier = 1.8f;
    [SerializeField] private float jumpForce = 5f;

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

    //Every frame the player is painting the painting zone calls it
    private int lastPaintFrame = -10;

    // this is true while the Q is held down 
    public bool IsPaintHeld => isPaintHeld;

    // Is true when Q is held in painting zone and painting is being painted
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

        // The painting sound only plays while painting 
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetPainting(IsPainting);
    }

    // Called by PaintingZone each frame the paint key is held and the painting progresses.
    public void NotifyPainting()
    {
        lastPaintFrame = Time.frameCount;
    }

    // The key bound to the paint action, for the on-screen prompt.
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

    // --- Input System callbacks (wired in the Player Input component) ---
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

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.performed && animator != null)
            animator.SetTrigger("Attack");
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            if (animator != null)
                animator.SetTrigger("Jump");
        }
    }

    //Paints when Q is held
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