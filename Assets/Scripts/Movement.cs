using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody rb;
    private Vector3 moveInput;
    private Vector3 lastFacingDirection = Vector3.right;
    private Dash dash;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        dash = GetComponent<Dash>();
    }

    void FixedUpdate()
    {
        if(dash != null && dash.IsDashing) return;
        Vector3 moveDirection = new Vector3(moveInput.x, 0 ,moveInput.z);
        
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
