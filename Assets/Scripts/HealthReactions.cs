using UnityEngine;

[RequireComponent(typeof(Health))]
public class HealthReactions : MonoBehaviour
{
    [SerializeField] private bool makeNonSolidOnDeath;
    [SerializeField] private float destroyDelay = 0f;

    private Health health;
    private Animator animator;
    private Rigidbody rb;

    void Awake()
    {
        health = GetComponent<Health>();
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        health.OnHurt += HandleHurt;
        health.OnDeath += HandleDeath;
    }

    void OnDisable()
    {
        health.OnHurt -= HandleHurt;
        health.OnDeath -= HandleDeath;
    }

    private void HandleHurt()
    {
        animator.SetTrigger("hurt");
    }

    private void HandleDeath()
    {
        foreach (MonoBehaviour script in GetComponents<MonoBehaviour>())
        {
            if (script != this && script != health) script.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;

            if (makeNonSolidOnDeath)
            {
                rb.isKinematic = true;
                foreach (Collider col in GetComponents<Collider>()) col.enabled = false;
            }
        }

        animator.SetTrigger("die");

        if (destroyDelay > 0f) Destroy(gameObject, destroyDelay);
    }
}