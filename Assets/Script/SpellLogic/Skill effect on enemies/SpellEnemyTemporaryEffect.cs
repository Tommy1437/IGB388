using UnityEngine;

public class SpellEnemyTemporaryEffect : MonoBehaviour
{
    private GameObject activeEffect;
    private Rigidbody rb;

    private Vector3 pushDirection;
    private float pushForce;
    private float pushTimer;

    private bool pushing;

    private float slowTimer;
    private float slowMultiplier;
    private bool slowing;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
            rb = GetComponentInChildren<Rigidbody>();
    }

    public void PlayEffect(
        GameObject effectPrefab,
        float effectDuration,
        Vector3 direction,
        bool applyPush,
        float knockbackForce,
        float pushDuration,
        bool applySlow,
        float slowMultiplier,
        float slowDuration
    )
    {
        if (activeEffect != null)
            Destroy(activeEffect);

        if (effectPrefab != null)
        {
            activeEffect = Instantiate(
                effectPrefab,
                transform.position,
                Quaternion.identity,
                transform
            );

            Destroy(activeEffect, effectDuration);
        }

        if (applyPush)
        {
            pushing = true;
            pushDirection = direction.normalized;
            pushForce = knockbackForce;
            pushTimer = pushDuration;
        }

        if (applySlow)
        {
            slowing = true;
            this.slowMultiplier = slowMultiplier;
            slowTimer = slowDuration;

            // Placeholder for teammate movement script.
            SendMessage(
                "SetSlowMultiplier",
                slowMultiplier,
                SendMessageOptions.DontRequireReceiver
            );
        }
    }

    void FixedUpdate()
    {
        if (pushing && rb != null)
        {
            rb.AddForce(pushDirection * pushForce, ForceMode.Acceleration);
        }
    }

    void Update()
    {
        if (pushing)
        {
            pushTimer -= Time.deltaTime;

            if (pushTimer <= 0f)
                pushing = false;
        }

        if (slowing)
        {
            slowTimer -= Time.deltaTime;

            if (slowTimer <= 0f)
            {
                slowing = false;

                // Reset slow placeholder.
                SendMessage(
                    "SetSlowMultiplier",
                    1f,
                    SendMessageOptions.DontRequireReceiver
                );
            }
        }
    }
}