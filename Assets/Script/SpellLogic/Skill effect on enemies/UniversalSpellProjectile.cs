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

    private Vector3 moveDirection;
    private float timer;
    private float beamTickTimer;
    private bool initialized = false;
    private bool hasHit = false;

    private HashSet<Transform> alreadyHitEnemies = new HashSet<Transform>();
    private Dictionary<Transform, GameObject> activeBeamEffects = new Dictionary<Transform, GameObject>();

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

        moveDirection = direction.normalized;
        timer = effectType == SpellEffectType.Beam ? beamDuration : lifetime;

        initialized = true;

        if (beamLine == null)
            beamLine = GetComponent<LineRenderer>();

        if (effectType != SpellEffectType.Beam)
        {
            Destroy(gameObject, lifetime);
        }
    }

    void Update()
    {
        if (!initialized)
            return;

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

    void MoveForward()
    {
        if (hasHit)
            return;

        transform.position += moveDirection * speed * Time.deltaTime;
    }

    void MoveToTargetStraight()
    {
        if (hasHit)
            return;

        if (homingTarget != null)
        {
            moveDirection = (homingTarget.position - transform.position).normalized;
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }

        transform.position += moveDirection * speed * Time.deltaTime;
    }

    void UpdateBeam()
    {
        timer -= Time.deltaTime;

        if (beamOrigin == null)
        {
            Destroy(gameObject);
            return;
        }

        // Use this beam object's transform instead of beamOrigin.forward.
        // This allows Rotation Offset to control the beam direction.
        Vector3 start = transform.position;
        Vector3 direction = transform.forward;
        Vector3 end = start + direction * beamRange;

        Ray ray = new Ray(start, direction);
        RaycastHit[] hits = Physics.RaycastAll(ray, beamRange, enemyLayerMask);

        HashSet<Transform> enemiesHitThisFrame = new HashSet<Transform>();

        foreach (RaycastHit hit in hits)
        {
            Transform enemyRoot = GetEnemyRoot(hit.collider);

            if (enemyRoot == null)
                continue;

            enemiesHitThisFrame.Add(enemyRoot);

            EnsureBeamEffectOnEnemy(enemyRoot, hit.point);

            beamTickTimer -= Time.deltaTime;

            if (beamTickTimer <= 0f)
            {
                SendSpellHit(hit.collider, hit.point, direction);
            }
        }

        if (beamTickTimer <= 0f)
            beamTickTimer = beamTickRate;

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
            return;

        if (effectType == SpellEffectType.Beam)
            return;

        if (!IsEnemy(other))
            return;

        Transform enemyRoot = GetEnemyRoot(other);

        if (enemyRoot == null)
            return;

        if (effectType == SpellEffectType.AOE)
        {
            hasHit = true;

            SpawnWorldEffect(transform.position);
            ApplyAOE(transform.position);

            Destroy(gameObject);
            return;
        }

        if (effectType == SpellEffectType.KnockbackWave)
        {
            if (alreadyHitEnemies.Contains(enemyRoot))
                return;

            alreadyHitEnemies.Add(enemyRoot);

            SendSpellHit(other, transform.position, moveDirection);

            AttachTimedEffectAndStatus(
                enemyRoot,
                moveDirection,
                true,
                true
            );

            // Blood Wave passes through enemies, so it is not destroyed here.
            return;
        }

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

            Destroy(gameObject);
        }
    }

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
                continue;

            Transform enemyRoot = GetEnemyRoot(hit);

            if (enemyRoot == null)
                continue;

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
            effect = enemyRoot.gameObject.AddComponent<SpellEnemyTemporaryEffect>();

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

    void EnsureBeamEffectOnEnemy(Transform enemyRoot, Vector3 hitPoint)
    {
        if (enemyEffectPrefab == null)
            return;

        if (activeBeamEffects.ContainsKey(enemyRoot))
        {
            if (activeBeamEffects[enemyRoot] != null)
                activeBeamEffects[enemyRoot].transform.position = hitPoint;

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

    void RemoveBeamEffectsNoLongerHit(HashSet<Transform> enemiesHitThisFrame)
    {
        List<Transform> toRemove = new List<Transform>();

        foreach (var pair in activeBeamEffects)
        {
            if (!enemiesHitThisFrame.Contains(pair.Key))
            {
                if (pair.Value != null)
                    Destroy(pair.Value);

                toRemove.Add(pair.Key);
            }
        }

        foreach (Transform enemy in toRemove)
        {
            activeBeamEffects.Remove(enemy);
        }
    }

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

    void SpawnWorldEffect(Vector3 position)
    {
        if (hitEffectPrefab == null)
            return;

        Instantiate(
            hitEffectPrefab,
            position,
            Quaternion.LookRotation(-moveDirection)
        );
    }

    bool IsEnemy(Collider col)
    {
        if (col == null)
            return false;

        Transform enemyRoot = GetEnemyRoot(col);

        if (enemyRoot == null)
            return false;

        if (!string.IsNullOrEmpty(enemyTag) && enemyRoot.CompareTag(enemyTag))
            return true;

        return IsInLayerMask(col.gameObject, enemyLayerMask);
    }

    Transform GetEnemyRoot(Collider col)
    {
        if (col == null)
            return null;

        if (!string.IsNullOrEmpty(enemyTag))
        {
            Transform current = col.transform;

            while (current != null)
            {
                if (current.CompareTag(enemyTag))
                    return current;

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
                Destroy(pair.Value);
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
            Gizmos.DrawLine(origin.position, origin.position + origin.forward * beamRange);
        }
    }
}