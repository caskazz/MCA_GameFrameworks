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

    [Header("Painting & Pick Up")]
    [SerializeField] private float pickupRange = 2.5f;
    [SerializeField] private Transform holdPoint; // Optional child transform where picked-up items sit
    [SerializeField] private string pickupTag = "Pickup";



    [SerializeField] private Animator animator;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool isGrounded;
    private bool isRunning;
    private bool isPainting;
    private GameObject heldItem;

    public bool IsPainting => isPainting;

    void Awake()
    {
    
        rb = GetComponent<Rigidbody>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // Fallback if Paint / Interact aren't bound in InputSystem_Actions yet
        if (Keyboard.current != null)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame)
                TogglePaintingMode();

            if (Keyboard.current.eKey.wasPressedThisFrame)
                TryPickUpOrDrop();
        }

        UpdateAnimator();
    }

    // --- Input System Callbacks (optional if using Input Actions) ---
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

    public void Paint(InputAction.CallbackContext context)
    {
        if (context.performed)
            TogglePaintingMode();
    }

    public void Interact(InputAction.CallbackContext context)
    {
        if (context.performed)
            TryPickUpOrDrop();
    }

    // --- Painting Mode (Q) ---
    public void TogglePaintingMode()
    {
        isPainting = !isPainting;
        Debug.Log(isPainting ? "Entered Painting Mode" : "Exited Painting Mode");
    }

    // --- Pick Up / Drop (E) ---
    public void TryPickUpOrDrop()
    {
        // If already holding an item, drop it
        if (heldItem != null)
        {
            heldItem.transform.SetParent(null);
            Rigidbody heldRb = heldItem.GetComponent<Rigidbody>();
            if (heldRb != null)
                heldRb.isKinematic = false;

            heldItem = null;
            return;
        }

        // Otherwise find nearest pickup within range
        Collider[] hits = Physics.OverlapSphere(transform.position, pickupRange);
        GameObject closest = null;
        float bestDist = Mathf.Infinity;

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag(pickupTag)) continue;

            float dist = Vector3.Distance(transform.position, hit.transform.position);
            if (dist < bestDist)
            {
                bestDist = dist;
                closest = hit.gameObject;
            }
        }

        if (closest != null)
        {
            heldItem = closest;
            Rigidbody heldRb = heldItem.GetComponent<Rigidbody>();
            if (heldRb != null)
                heldRb.isKinematic = true;

            if (holdPoint != null)
            {
                heldItem.transform.SetParent(holdPoint);
                heldItem.transform.localPosition = Vector3.zero;
                heldItem.transform.localRotation = Quaternion.identity;
            }
            else
            {
                heldItem.transform.SetParent(transform);
            }

            if (animator != null)
                animator.SetTrigger("PickUp");

            Debug.Log("Picked up: " + heldItem.name);
        }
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
        if (isPainting)
            currentMoveSpeed *= 0.5f; // Slower while painting; set to 0f to lock movement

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
        animator.SetBool("IsPainting", isPainting);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}