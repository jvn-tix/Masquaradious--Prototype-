using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Attack : MonoBehaviour
{
    [SerializeField] private float attackDuration = 0.4f;
    [SerializeField] private float attackCooldown = 0.2f;
    [SerializeField] private float hitDelay = 0.15f;
    [SerializeField] private float hitDistance = 1f;
    [SerializeField] private float hitRadius = 0.9f;
    [SerializeField] private float hitHeight = 0.75f;
    [SerializeField] private int damage = 1;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float knockbackForce = 10f;

    private Movement movement;
    private Health selfHealth;
    private Animator animator;
    private Dash dash;
    private bool isAttacking;
    private bool canAttack = true;

    public bool IsAttacking => isAttacking;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        dash = GetComponent<Dash>();
        movement = GetComponent<Movement>();
        selfHealth = GetComponent<Health>();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed || !canAttack || isAttacking) return;
        if (dash != null && dash.IsDashing) return;

        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        canAttack = false;

        animator.SetTrigger("attack");

        yield return new WaitForSeconds(hitDelay);
        DealHit();

        yield return new WaitForSeconds(Mathf.Max(0f, attackDuration - hitDelay));
        isAttacking = false;

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    private void DealHit()
    {
        if (selfHealth != null && selfHealth.IsDead) return;

        Vector3 facing = movement.FacingDirection;
        Vector3 center = transform.position + Vector3.up * hitHeight + facing * hitDistance;

        Collider[] hits = Physics.OverlapSphere(center, hitRadius, enemyLayer);
        foreach (Collider hit in hits)
        {
            Health target = hit.GetComponentInParent<Health>();
            if (target != null) target.TakeDamage(damage, transform.position, knockbackForce);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position + Vector3.up * hitHeight + Vector3.right * hitDistance, hitRadius);
    }
}