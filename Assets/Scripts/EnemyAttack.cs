using System.Collections;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float hitDelay = 0.3f;
    [SerializeField] private float attackDuration = 0.6f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float knockbackForce = 8f;

    private Animator animator;
    private Transform player;
    private Health selfHealth;
    private Health playerHealth;
    private bool isAttacking;
    private bool canAttack = true;

    public bool IsAttacking => isAttacking;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        selfHealth = GetComponent<Health>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }
    }

    void Update()
    {
        if (player == null || isAttacking || !canAttack) return;
        if (playerHealth != null && playerHealth.IsDead) return;

        if (DistanceToPlayer() <= attackRange)
            StartCoroutine(AttackRoutine());
    }

    private float DistanceToPlayer()
    {
        Vector3 diff = player.position - transform.position;
        diff.y = 0f;
        return diff.magnitude;
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        canAttack = false;

        animator.SetTrigger("attack");

        yield return new WaitForSeconds(hitDelay);
        DealDamage();

        yield return new WaitForSeconds(Mathf.Max(0f, attackDuration - hitDelay));
        isAttacking = false;

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    private void DealDamage()
    {
        if (player == null) return;
        if (selfHealth != null && selfHealth.IsDead) return;
        if (DistanceToPlayer() > attackRange) return;

        if (playerHealth != null) playerHealth.TakeDamage(damage, transform.position, knockbackForce);
    }
}