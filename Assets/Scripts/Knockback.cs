using System.Collections;
using UnityEngine;

public class Knockback : MonoBehaviour
{
    [SerializeField] private float duration = 0.2f;

    private Rigidbody rb;
    private Coroutine routine;

    public bool IsKnockedBack { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Apply(Vector3 direction, float force)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(KnockbackRoutine(direction, force));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction, float force)
    {
        IsKnockedBack = true;
        float t = 0f;

        while (t < duration && !rb.isKinematic)
        {
            float strength = 1f - t / duration;
            rb.linearVelocity = new Vector3(
                direction.x * force * strength, rb.linearVelocity.y, direction.z * force * strength);

            t += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        if (!rb.isKinematic)
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);

        IsKnockedBack = false;
    }
}