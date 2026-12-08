using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private float invincibleTime = 0.5f;

    private int currentHealth;
    private float lastHitTime = -999f;
    private Knockback knockback;

    public int CurrentHealth => currentHealth;
    public bool IsDead { get; private set; }

    public event Action OnHurt;
    public event Action OnDeath;

    void Awake()
    {
        currentHealth = maxHealth;
        knockback = GetComponent<Knockback>();
    }

    public void TakeDamage(int amount)
    {
        TakeDamage(amount, transform.position, 0f);
    }

    public void TakeDamage(int amount, Vector3 fromPosition, float knockbackForce)
    {
        if (IsDead) return;
        if (Time.time < lastHitTime + invincibleTime) return;

        lastHitTime = Time.time;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        Debug.Log(name + " HP: " + currentHealth);

        if (currentHealth == 0)
        {
            IsDead = true;
            OnDeath?.Invoke();
            return;
        }

        if (knockback != null && knockbackForce > 0f)
        {
            Vector3 direction = transform.position - fromPosition;
            direction.y = 0f;
            knockback.Apply(direction.normalized, knockbackForce);
        }

        OnHurt?.Invoke();
    }

    [ContextMenu("Test Damage")]
    private void TestDamage()
    {
        TakeDamage(1);
    }
}