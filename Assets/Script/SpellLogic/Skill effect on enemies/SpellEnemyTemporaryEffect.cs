using System.Collections;
using UnityEngine;

public class SpellEnemyTemporaryEffect : MonoBehaviour
{
    private GameObject activeEffect;

    private Rigidbody rb;
    private GroundSlime groundSlime;
    private TurtleSlime turtleSlime;

    private Vector3 pushDirection;
    private float pushForce;
    private float pushTimer;
    private bool pushing;

    private Coroutine slowRoutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
            rb = GetComponentInChildren<Rigidbody>();

        if (rb == null)
            rb = GetComponentInParent<Rigidbody>();

        groundSlime = GetComponent<GroundSlime>();

        if (groundSlime == null)
            groundSlime = GetComponentInChildren<GroundSlime>();

        if (groundSlime == null)
            groundSlime = GetComponentInParent<GroundSlime>();

        turtleSlime = GetComponent<TurtleSlime>();

        if (turtleSlime == null)
            turtleSlime = GetComponentInChildren<TurtleSlime>();

        if (turtleSlime == null)
            turtleSlime = GetComponentInParent<TurtleSlime>();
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
        PlayVisualEffect(effectPrefab, effectDuration);

        if (applyPush)
        {
            ApplyPush(direction, knockbackForce, pushDuration);
        }

        if (applySlow)
        {
            ApplySlow(slowMultiplier, slowDuration);
        }
    }

    void PlayVisualEffect(GameObject effectPrefab, float effectDuration)
    {
        if (activeEffect != null)
            Destroy(activeEffect);

        if (effectPrefab == null)
            return;

        activeEffect = Instantiate(
            effectPrefab,
            transform.position,
            Quaternion.identity,
            transform
        );

        Destroy(activeEffect, effectDuration);
    }

    void ApplyPush(Vector3 direction, float knockbackForce, float pushDuration)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
            return;

        direction.Normalize();

        if (groundSlime != null)
        {
            groundSlime.ApplyExternalPush(
                direction,
                knockbackForce,
                pushDuration
            );

            return;
        }

        if (turtleSlime != null)
        {
            turtleSlime.ApplyExternalPush(
                direction,
                knockbackForce,
                pushDuration
            );

            return;
        }

        // Fallback for future enemies that use non-kinematic Rigidbody.
        if (rb != null && !rb.isKinematic)
        {
            pushing = true;
            pushDirection = direction;
            pushForce = knockbackForce;
            pushTimer = pushDuration;

            rb.AddForce(
                pushDirection * pushForce,
                ForceMode.Impulse
            );
        }
    }

    void ApplySlow(float slowMultiplier, float slowDuration)
    {
        if (slowRoutine != null)
            StopCoroutine(slowRoutine);

        slowRoutine = StartCoroutine(SlowRoutine(slowMultiplier, slowDuration));
    }

    IEnumerator SlowRoutine(float slowMultiplier, float slowDuration)
    {
        if (groundSlime != null)
        {
            groundSlime.SetSlowMultiplier(slowMultiplier);

            yield return new WaitForSeconds(slowDuration);

            groundSlime.ResetSlowMultiplier();

            slowRoutine = null;
            yield break;
        }

        if (turtleSlime != null)
        {
            turtleSlime.SetSlowMultiplier(slowMultiplier);

            yield return new WaitForSeconds(slowDuration);

            turtleSlime.ResetSlowMultiplier();

            slowRoutine = null;
            yield break;
        }

        // Fallback for other enemy scripts.
        SendMessage(
            "SetSlowMultiplier",
            slowMultiplier,
            SendMessageOptions.DontRequireReceiver
        );

        yield return new WaitForSeconds(slowDuration);

        SendMessage(
            "SetSlowMultiplier",
            1f,
            SendMessageOptions.DontRequireReceiver
        );

        slowRoutine = null;
    }

    void FixedUpdate()
    {
        // Fallback only.
        if (pushing && rb != null && !rb.isKinematic)
        {
            rb.AddForce(
                pushDirection * pushForce,
                ForceMode.Acceleration
            );
        }
    }

    void Update()
    {
        if (pushing)
        {
            pushTimer -= Time.deltaTime;

            if (pushTimer <= 0f)
            {
                pushing = false;
            }
        }
    }
}