using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dash : MonoBehaviour
{
    [SerializeField] private float dashSpeed = 10f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private bool ResetDash = true;

    private Rigidbody rb;
    private Vector3 dashDirection;

    private Vector3 currentMovementDir;
    private Vector3 fallbackDirection = Vector3.forward;
    private bool isDashing;
    private bool canDash = true;

    public bool IsDashing => isDashing;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
       if(!isDashing) return;
        rb.linearVelocity = new Vector3(dashDirection.x * dashSpeed, rb.linearVelocity.y, dashDirection.z * dashSpeed);
    }

    public void UpdateDirections(Vector3 moveDir, Vector3 facingDir)
    {
        currentMovementDir = moveDir;
        if (facingDir.sqrMagnitude > 0.01f)
        {
            fallbackDirection = facingDir;
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (!context.performed || !canDash || isDashing) return;

        UnityEngine.Debug.Log("Dashing");

        dashDirection = currentMovementDir.sqrMagnitude > 0.01f ? currentMovementDir.normalized : fallbackDirection.normalized;
        
        if(dashDirection.sqrMagnitude < 0.01f) dashDirection = Vector3.forward;

        StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        canDash = false;
        yield return new WaitForSeconds(dashDuration);
        isDashing = false;
        if (ResetDash) rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
