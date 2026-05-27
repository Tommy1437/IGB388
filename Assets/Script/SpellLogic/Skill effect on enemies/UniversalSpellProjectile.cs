using System.Collections.Generic;
using UnityEngine;

public class UniversalSpellProjectile : MonoBehaviour
{
    [Header("Runtime Spell Data")]
    public string spellName;
    public SpellEffectType effectType;
    public int damageAmount;

    [Header("Movement")]
    public float speed = 12f;
    public float lifetime = 3f;

    [Header("AOE")]
    public float aoeRadius = 2f;

    [Header("Knockback / Push")]
    public float knockbackForce = 5f;
    public float pushDuration = 1.5f;

    [Header("Slow Placeholder")]
    public float slowMultiplier = 0.5f;
    public float slowDuration = 2f;

    [Header("Homing")]
    public Transform homingTarget;
    public float homingTurnSpeed = 8f;

    [Header("Beam")]
    public Transform beamOrigin;
    public float beamDuration = 4f;
    public float beamRange = 8f;
    public float beamTickRate = 0.5f;
    public LineRenderer beamLine;

    [Header("Enemy Filter")]
    public string enemyTag = "Enemy";
    public LayerMask enemyLayerMask = ~0;

    [Header("Effects")]
    public GameObject hitEffectPrefab;
    public GameObject enemyEffectPrefab;
    public float enemyEffectDuration = 2f;

    [Header("Audio")]
    public AudioClip hitSound;
    public float hitVolume = 1f;

    private Vector3 moveDirection;
    private float timer;
    private float beamTickTimer;
    private bool initialized = false;
    private bool hasHit = false;

    private HashSet<Transform> alreadyHitEnemies = new HashSet<Transform>();
    private Dictionary<Transform, GameObject> activeBeamEffects = new Dictionary<Transform, GameObject>();

    // Initialize this projectile using data from SpellCaster.
    public void Initialize(
        SpellSetting setting,
        Vector3 direction,
        Transform target,
        Transform beamOriginReference
    )
    {
        spellName = setting.spellName;
        effectType = setting.effectType;
        damageAmount = setting.damageAmount;

        speed = setting.speed;
        lifetime = setting.lifetime;

        aoeRadius = setting.aoeRadius;

        knockbackForce = setting.knockbackForce;
        pushDuration = setting.pushDuration;

        slowMultiplier = setting.slowMultiplier;
        slowDuration = setting.slowDuration;

        homingTarget = target;
        homingTurnSpeed = setting.homingTurnSpeed;

        beamOrigin = beamOriginReference;
        beamDuration = setting.beamDuration;
        beamRange = setting.beamRange;
        beamTickRate = setting.beamTickRate;

        enemyTag = setting.enemyTag;
        enemyLayerMask = setting.enemyLayerMask;

        hitEffectPrefab = setting.hitEffectPrefab;
        enemyEffectPrefab = setting.enemyEffectPrefab;
        enemyEffectDuration = setting.enemyEffectDuration;

        hitSound = setting.hitSound;
        hitVolume = setting.hitVolume;

        moveDirection = direction.normalized;
        timer = effectType == SpellEffectType.Beam ? beamDuration : lifetime;

        initialized = true;

        if (beamLine == null)
        {
            beamLine = GetComponent<LineRenderer>();
        }

        if (effectType != SpellEffectType.Beam)
        {
            Destroy(gameObject, lifetime);
        }
    }

    void Update()
    {
        if (!initialized)
        {
            return;
        }

        switch (effectType)
        {
            case SpellEffectType.SingleTarget:
            case SpellEffectType.AOE:
            case SpellEffectType.KnockbackWave:
                MoveForward();
                break;

            case SpellEffectType.HomingSlashes:
                MoveToTargetStraight();
                break;

            case SpellEffectType.Beam:
                UpdateBeam();
                break;
        }
    }

    // Normal projectile movement.
    void MoveForward()
    {
        if (hasHit)
        {
            return;
        }

        transform.position += moveDirection * speed * Time.deltaTime;
    }

    // Blood Slashes movement.
    // It moves directly toward the target.
    void MoveToTargetStraight()
    {
        if (hasHit)
        {
            return;
        }

        if (homingTarget != null)
        {
            moveDirection = (homingTarget.position - transform.position).normalized;
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }

        transform.position += moveDirection * speed * Time.deltaTime;
    }

    // Pulsing Blood beam logic.
    // The beam follows the wand because the beam object is parented to WandTip.
    void UpdateBeam()
    {
        timer -= Time.deltaTime;

        if (beamOrigin == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 start = transform.position;
        Vector3 direction = transform.forward;
        Vector3 end = start + direction * beamRange;

        Ray ray = new Ray(start, direction);
        RaycastHit[] hits = Physics.RaycastAll(ray, beamRange, enemyLayerMask);

        HashSet<Transform> enemiesHitThisFrame = new HashSet<Transform>();

        beamTickTimer -= Time.deltaTime;
        bool shouldTickDamage = beamTickTimer <= 0f;
        bool playedHitSoundThisTick = false;

        foreach (RaycastHit hit in hits)
        {
            Transform enemyRoot = GetEnemyRoot(hit.collider);

            if (enemyRoot == null)
            {
                continue;
            }

            enemiesHitThisFrame.Add(enemyRoot);

            // Create or update the enemy effect while the beam is touching the enemy.
            EnsureBeamEffectOnEnemy(enemyRoot, hit.point);

            if (shouldTickDamage)
            {
                SendSpellHit(hit.collider, hit.point, direction);

                // Avoid playing too many sounds in the same frame.
                if (!playedHitSoundThisTick)
                {
                    PlayHitSound(hit.point);
                    playedHitSoundThisTick = true;
                }
            }
        }

        if (shouldTickDamage)
        {
            beamTickTimer = beamTickRate;
        }

        // Remove beam effects from enemies that are no longer hit.
        RemoveBeamEffectsNoLongerHit(enemiesHitThisFrame);

        if (beamLine != null)
        {
            beamLine.positionCount = 2;
            beamLine.SetPosition(0, start);
            beamLine.SetPosition(1, end);
        }

        if (timer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!initialized || hasHit)
        {
            return;
        }

        if (effectType == SpellEffectType.Beam)
        {
            return;
        }

        if (!IsEnemy(other))
        {
            return;
        }

        Transform enemyRoot = GetEnemyRoot(other);

        if (enemyRoot == null)
        {
            return;
        }

        // Blood-Ball AOE:
        // When it hits an enemy, it creates an AOE and affects enemies inside the radius.
        if (effectType == SpellEffectType.AOE)
        {
            hasHit = true;

            SpawnWorldEffect(transform.position);
            PlayHitSound(transform.position);
            ApplyAOE(transform.position);

            Destroy(gameObject);
            return;
        }

        // Blood Wave:
        // It passes through enemies, pushes them, slows them, and plays effects.
        if (effectType == SpellEffectType.KnockbackWave)
        {
            if (alreadyHitEnemies.Contains(enemyRoot))
            {
                return;
            }

            alreadyHitEnemies.Add(enemyRoot);

            SendSpellHit(other, transform.position, moveDirection);

            AttachTimedEffectAndStatus(
                enemyRoot,
                moveDirection,
                true,
                true
            );

            PlayHitSound(transform.position);

            // Blood Wave is not destroyed here because it should pass through enemies.
            return;
        }

        // Sanguine Spike and Blood Slashes:
        // Single hit, enemy effect, hit sound, then destroy projectile.
        if (effectType == SpellEffectType.SingleTarget ||
            effectType == SpellEffectType.HomingSlashes)
        {
            hasHit = true;

            SendSpellHit(other, transform.position, moveDirection);

            AttachTimedEffectAndStatus(
                enemyRoot,
                moveDirection,
                false,
                false
            );

            SpawnWorldEffect(transform.position);
            PlayHitSound(transform.position);

            Destroy(gameObject);
        }
    }

    // Apply Blood-Ball AOE.
    void ApplyAOE(Vector3 center)
    {
        Collider[] hits = Physics.OverlapSphere(
            center,
            aoeRadius,
            enemyLayerMask
        );

        foreach (Collider hit in hits)
        {
            if (!IsEnemy(hit))
            {
                continue;
            }

            Transform enemyRoot = GetEnemyRoot(hit);

            if (enemyRoot == null)
            {
                continue;
            }

            Vector3 direction = (enemyRoot.position - center).normalized;

            SendSpellHit(hit, center, direction);

            AttachTimedEffectAndStatus(
                enemyRoot,
                direction,
                false,
                false
            );
        }
    }

    // Attach enemy particle effect and optional push / slow effect.
    void AttachTimedEffectAndStatus(
        Transform enemyRoot,
        Vector3 direction,
        bool applyPush,
        bool applySlow
    )
    {
        SpellEnemyTemporaryEffect effect =
            enemyRoot.GetComponent<SpellEnemyTemporaryEffect>();

        if (effect == null)
        {
            effect = enemyRoot.gameObject.AddComponent<SpellEnemyTemporaryEffect>();
        }

        effect.PlayEffect(
            enemyEffectPrefab,
            enemyEffectDuration,
            direction,
            applyPush,
            knockbackForce,
            pushDuration,
            applySlow,
            slowMultiplier,
            slowDuration
        );
    }

    // Beam enemy effect:
    // If the beam is still touching the enemy, keep the effect on the enemy.
    void EnsureBeamEffectOnEnemy(Transform enemyRoot, Vector3 hitPoint)
    {
        if (enemyEffectPrefab == null)
        {
            return;
        }

        if (activeBeamEffects.ContainsKey(enemyRoot))
        {
            if (activeBeamEffects[enemyRoot] != null)
            {
                activeBeamEffects[enemyRoot].transform.position = hitPoint;
            }

            return;
        }

        GameObject effect = Instantiate(
            enemyEffectPrefab,
            hitPoint,
            Quaternion.identity,
            enemyRoot
        );

        activeBeamEffects.Add(enemyRoot, effect);
    }

    // Remove beam effects when the beam is no longer touching enemies.
    void RemoveBeamEffectsNoLongerHit(HashSet<Transform> enemiesHitThisFrame)
    {
        List<Transform> toRemove = new List<Transform>();

        foreach (var pair in activeBeamEffects)
        {
            if (!enemiesHitThisFrame.Contains(pair.Key))
            {
                if (pair.Value != null)
                {
                    Destroy(pair.Value);
                }

                toRemove.Add(pair.Key);
            }
        }

        foreach (Transform enemy in toRemove)
        {
            activeBeamEffects.Remove(enemy);
        }
    }

    // Send hit data to enemy.
    // Damage teammate can receive this with OnSpellHit(SpellHitData data).
    void SendSpellHit(Collider other, Vector3 hitPoint, Vector3 hitDirection)
    {
        SpellHitData data = new SpellHitData(
            spellName,
            damageAmount,
            hitPoint,
            hitDirection,
            gameObject
        );

        other.SendMessageUpwards(
            "OnSpellHit",
            data,
            SendMessageOptions.DontRequireReceiver
        );
    }

    // Spawn world impact effect, such as explosion or slash impact.
    void SpawnWorldEffect(Vector3 position)
    {
        if (hitEffectPrefab == null)
        {
            return;
        }

        Instantiate(
            hitEffectPrefab,
            position,
            Quaternion.LookRotation(-moveDirection)
        );
    }

    // Play hit sound at hit position.
    void PlayHitSound(Vector3 position)
    {
        if (hitSound == null)
        {
            return;
        }

        AudioSource.PlayClipAtPoint(
            hitSound,
            position,
            hitVolume
        );
    }

    // Check whether the collider belongs to an enemy.
    bool IsEnemy(Collider col)
    {
        if (col == null)
        {
            return false;
        }

        Transform enemyRoot = GetEnemyRoot(col);

        if (enemyRoot == null)
        {
            return false;
        }

        if (!string.IsNullOrEmpty(enemyTag) && enemyRoot.CompareTag(enemyTag))
        {
            return true;
        }

        return IsInLayerMask(col.gameObject, enemyLayerMask);
    }

    // Find the enemy root by searching parent objects for the enemy tag.
    Transform GetEnemyRoot(Collider col)
    {
        if (col == null)
        {
            return null;
        }

        if (!string.IsNullOrEmpty(enemyTag))
        {
            Transform current = col.transform;

            while (current != null)
            {
                if (current.CompareTag(enemyTag))
                {
                    return current;
                }

                current = current.parent;
            }
        }

        return col.transform.root;
    }

    bool IsInLayerMask(GameObject obj, LayerMask mask)
    {
        return (mask.value & (1 << obj.layer)) != 0;
    }

    void OnDestroy()
    {
        foreach (var pair in activeBeamEffects)
        {
            if (pair.Value != null)
            {
                Destroy(pair.Value);
            }
        }

        activeBeamEffects.Clear();
    }

    void OnDrawGizmosSelected()
    {
        if (effectType == SpellEffectType.AOE)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, aoeRadius);
        }

        if (effectType == SpellEffectType.Beam)
        {
            Gizmos.color = Color.red;

            Transform origin = beamOrigin != null ? beamOrigin : transform;
            Gizmos.DrawLine(
                origin.position,
                origin.position + origin.forward * beamRange
            );
        }
    }
}