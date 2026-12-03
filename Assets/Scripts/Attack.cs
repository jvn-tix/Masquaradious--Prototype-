using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Attack : MonoBehaviour
{
    [SerializeField] private float attackDuration = 0.4f;
    [SerializeField] private float attackCooldown = 0.2f;

    private Animator animator;
    private Dash dash;
    private bool isAttacking;
    private bool canAttack = true;

    public bool IsAttacking => isAttacking;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        dash = GetComponent<Dash>();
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
        yield return new WaitForSeconds(attackDuration);

        isAttacking = false;
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }
}