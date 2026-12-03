using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dash : MonoBehaviour
{
    [SerializeField] private float dashSpeed = 10f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private bool ResetDash = true;
    [SerializeField] private Transform spriteTransform;
    [SerializeField] private Vector3 dashScale = new Vector3(1.4f, 0.7f, 1f);
    [SerializeField] private float scaleReturnTime = 0.1f;
    [SerializeField] private TrailRenderer trail;

    private Rigidbody rb;
    private Vector3 dashDirection;
    private Vector3 originalScale;

    private Vector3 currentMovementDir;
    private Vector3 fallbackDirection = Vector3.forward;
    private bool isDashing;
    private bool canDash = true;

    public bool IsDashing => isDashing;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originalScale = spriteTransform.localScale;
        trail.emitting = false;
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
        spriteTransform.localScale = Vector3.Scale(originalScale, dashScale);
        trail.Clear();
        trail.emitting = true;
        yield return new WaitForSeconds(dashDuration);
        isDashing = false;
        trail.emitting = false;
        StartCoroutine(ReturnScale());
        if (ResetDash) rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private IEnumerator ReturnScale()
    {
        Vector3 startScale = spriteTransform.localScale;
        float t = 0f;

        while (t < scaleReturnTime)
        {
            t += Time.deltaTime;
            spriteTransform.localScale = Vector3.Lerp(startScale, originalScale, t / scaleReturnTime);
            yield return null;
        }

        spriteTransform.localScale = originalScale;
    }
}
