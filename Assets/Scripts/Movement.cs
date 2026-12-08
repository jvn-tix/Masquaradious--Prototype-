using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool spriteFacesRight = true;

    private Rigidbody rb;
    private Vector3 moveInput;
    private Vector3 lastFacingDirection = Vector3.right;
    private Knockback knockback;
    public Vector3 FacingDirection => lastFacingDirection;
    private Dash dash;
    private Animator animator;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        dash = GetComponent<Dash>();
        animator = GetComponent<Animator>();
        knockback = GetComponent<Knockback>();
    }

    void FixedUpdate()
    {
        if(dash != null && dash.IsDashing) return;

        if (knockback != null && knockback.IsKnockedBack)
        {
            animator.SetBool("isMoving", false);
            return;
        }

        if (moveInput.x > 0.01f)
            spriteRenderer.flipX = !spriteFacesRight;
        else if (moveInput.x < -0.01f)
            spriteRenderer.flipX = spriteFacesRight;
    
        Vector3 moveDirection = new Vector3(moveInput.x, 0 ,moveInput.z);

        bool isMoving = moveDirection.magnitude > 0.1f;
        animator.SetBool("isMoving", isMoving);
        
        if(moveDirection.magnitude > 1F) moveDirection.Normalize();

        rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.z * moveSpeed);
    }

    public void Move(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        moveInput = new Vector3(input.x, 0, input.y);

        if (moveInput.sqrMagnitude > 0.01f)
        {
            lastFacingDirection = moveInput.normalized;
        }

        dash.UpdateDirections(moveInput, lastFacingDirection);
    }
}
