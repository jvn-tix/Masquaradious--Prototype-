using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float stopDistance = 1.2f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool spriteFacesRight = true;
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float loseSightRange = 12f;

    private Animator animator;
    private bool isChasing;
    private Rigidbody rb;
    private Transform player;
    private EnemyAttack attack;
    private Knockback knockback;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        attack = GetComponent<EnemyAttack>();
        animator = GetComponentInChildren<Animator>();
        knockback = GetComponent<Knockback>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        if (knockback != null && knockback.IsKnockedBack)
        {
            animator.SetBool("isMoving", false);
            return;
        }

        if (attack != null && attack.IsAttacking)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            animator.SetBool("isMoving", false);
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (!isChasing && distance <= detectionRange) isChasing = true;
        else if (isChasing && distance > loseSightRange) isChasing = false;

        if (!isChasing || distance <= stopDistance)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            animator.SetBool("isMoving", false);
            return;
        }

        Vector3 dir = toPlayer.normalized;
        rb.linearVelocity = new Vector3(dir.x * moveSpeed, rb.linearVelocity.y, dir.z * moveSpeed);
        animator.SetBool("isMoving", true);

        if (spriteRenderer != null && Mathf.Abs(dir.x) > 0.01f)
        {
            spriteRenderer.flipX = (dir.x < 0f) == spriteFacesRight;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, loseSightRange);
    }
}