using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit; // remove if not using XR Toolkit

public class RitualManaCollector : MonoBehaviour
{
    // ─── Inspector ────────────────────────────────────────────────────────────

    [Header("References")]
    public RitualSystem ritualSystem;

    [Header("Spell Integration")]
    [Tooltip("Mana gained per spell cast event.")]
    public float manaPerSpellCast = 20f;

    [Tooltip("Mana gained per unit of blood particle that enters the pentagram trigger.")]
    public float manaPerBloodUnit = 5f;

    [Tooltip("Cooldown between mana injections to prevent flooding (seconds).")]
    public float injectionCooldown = 0.1f;

    [Header("Blood Particle Trigger")]
    [Tooltip("Set a Collider (IsTrigger=true) on this GameObject to catch blood particles.")]
    public bool usePhysicsTrigger = true;

    [Tooltip("Tag on blood mana particle GameObjects.")]
    public string bloodTag = "BloodMana";

    [Header("Proximity Hand Detection (VR)")]
    [Tooltip("Enable to detect when the player's hand is inside the pentagram bounds.")]
    public bool useHandProximity = false;

    [Tooltip("Transform of the player's dominant hand (or XR controller).")]
    public Transform handTransform;

    [Tooltip("Radius around pentagram center that counts as 'inside'.")]
    public float handDetectionRadius = 0.3f;

    [Tooltip("Mana per second added while hand is inside radius.")]
    public float handManaRate = 10f;

    // ─── Private ──────────────────────────────────────────────────────────────

    private float _cooldownTimer = 0f;
    private bool  _handInside    = false;

    // ─── Lifecycle ────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (ritualSystem == null)
            ritualSystem = GetComponent<RitualSystem>();

        if (ritualSystem == null)
            Debug.LogError("[RitualManaCollector] No RitualSystem found. Assign one in the Inspector.");
    }

    private void Update()
    {
        if (_cooldownTimer > 0f)
            _cooldownTimer -= Time.deltaTime;

        // Hand proximity check
        if (useHandProximity && handTransform != null)
        {
            float dist = Vector3.Distance(handTransform.position, transform.position);
            _handInside = dist <= handDetectionRadius;

            if (_handInside)
                InjectMana(handManaRate * Time.deltaTime);
        }
    }

    // ─── Physics Trigger ──────────────────────────────────────────────────────

    private void OnTriggerEnter(Collider other)
    {
        if (!usePhysicsTrigger) return;
        if (!other.CompareTag(bloodTag)) return;

        // Scale mana by the particle's "mass" if it has a Rigidbody
        float amount = manaPerBloodUnit;
        Rigidbody rb = other.attachedRigidbody;
        if (rb != null)
            amount *= Mathf.Clamp(rb.mass, 0.5f, 5f);

        InjectMana(amount);

        // Absorb the particle (optional – destroy it)
        StartCoroutine(AbsorbParticle(other.gameObject));
    }

    private void OnTriggerStay(Collider other)
    {
        // Continuous drain for persistent blood puddles/zones
        if (!usePhysicsTrigger) return;
        if (!other.CompareTag(bloodTag)) return;
        InjectMana(manaPerBloodUnit * 0.5f * Time.deltaTime);
    }

    // ─── Public API ───────────────────────────────────────────────────────────

    /// <summary>
    /// Call this from your spell casting script when the player casts a spell.
    /// E.g.: collector.OnSpellCast();
    /// </summary>
    public void OnSpellCast()
    {
        InjectMana(manaPerSpellCast);
    }

    /// <summary>
    /// Call this to add a specific amount of blood mana to a specific segment.
    /// Useful for directed casting gestures pointing at a segment.
    /// </summary>
    public void OnSpellCastToSegment(int segmentIndex)
    {
        if (ritualSystem == null) return;
        ritualSystem.AddManaToSegment(segmentIndex, manaPerSpellCast);
    }

    /// <summary>
    /// Directly inject mana (respects cooldown).
    /// </summary>
    public void AddMana(float amount)
    {
        InjectMana(amount);
    }

    // ─── Private ──────────────────────────────────────────────────────────────

    private void InjectMana(float amount)
    {
        if (ritualSystem == null || ritualSystem.RitualComplete) return;
        if (_cooldownTimer > 0f) return;

        ritualSystem.AddMana(amount);
        _cooldownTimer = injectionCooldown;
    }

    private IEnumerator AbsorbParticle(GameObject particle)
    {
        // Shrink and destroy blood particle on absorption
        float t = 0f;
        Vector3 startScale = particle.transform.localScale;

        while (t < 0.25f)
        {
            t += Time.deltaTime;
            if (particle == null) yield break;
            particle.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t / 0.25f);
            yield return null;
        }

        if (particle != null)
            Destroy(particle);
    }

    // ─── Gizmos ───────────────────────────────────────────────────────────────

    private void OnDrawGizmosSelected()
    {
        if (!useHandProximity) return;
        Gizmos.color = new Color(0.8f, 0f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, handDetectionRadius);
    }
}
