using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpellSetting
{
    [Header("Basic")]
    public string spellName;
    public GestureType gestureType;
    public SpellEffectType effectType;

    [Header("Prefab")]
    public GameObject spellPrefab;

    [Header("Mana")]
    public int manaCost = 20;

    [Header("Damage Placeholder")]
    public int damageAmount = 0;

    [Header("Movement")]
    public float speed = 12f;
    public float lifetime = 3f;

    [Header("AOE Settings")]
    public float aoeRadius = 2f;

    [Header("Knockback / Push Settings")]
    public float knockbackForce = 5f;
    public float pushDuration = 1.5f;

    [Header("Slow Placeholder")]
    public float slowMultiplier = 0.5f;
    public float slowDuration = 2f;

    [Header("Homing Settings")]
    public int homingTargetCount = 3;
    public float homingTurnSpeed = 8f;
    public float homingSearchRadius = 30f;

    [Header("Beam Settings")]
    public float beamDuration = 4f;
    public float beamRange = 8f;
    public float beamTickRate = 0.5f;

    [Header("Visual")]
    public GameObject hitEffectPrefab;        // World impact effect, such as Blood-Ball explosion
    public GameObject enemyEffectPrefab;      // Effect attached to enemies when hit
    public float enemyEffectDuration = 2f;

    [Header("Spawn / Rotation")]
    public Vector3 spawnOffset = new Vector3(0f, 0f, 0.15f);
    public Vector3 rotationOffset = Vector3.zero;

    [Header("Enemy Filter")]
    public string enemyTag = "Enemy";
    public LayerMask enemyLayerMask = ~0;
}

public class SpellCaster : MonoBehaviour
{
    [Header("Blood Mana")]
    public BloodMana bloodMana;

    [Header("Beam Origin")]
    public Transform beamStartPoint;
    // Drag WandTip here.
    // Pulsing Blood will start from this point and follow the wand.

    [Header("Spell Settings")]
    public List<SpellSetting> spellSettings = new List<SpellSetting>();

    // Called by WandGestureCaster after the player releases the cast button.
    public void CastSpell(GestureType gesture, Vector3 position, Vector3 direction)
    {
        SpellSetting setting = GetSpellSetting(gesture);

        if (setting == null)
        {
            Debug.LogWarning("No spell setting found for gesture: " + gesture);
            return;
        }

        if (!SpendMana(setting.manaCost))
        {
            Debug.Log("Not enough mana for: " + setting.spellName);
            return;
        }

        // Blood Slashes needs special logic because it searches for nearby enemies.
        if (setting.effectType == SpellEffectType.HomingSlashes)
        {
            CastBloodSlashes(setting, position, direction);
            return;
        }

        // Pulsing Blood needs special logic because it must start from WandTip
        // and follow the player's hand.
        if (setting.effectType == SpellEffectType.Beam)
        {
            CastPulsingBlood(setting, position, direction);
            return;
        }

        // Other spells use normal projectile spawning.
        SpawnConfiguredSpell(setting, position, direction, null, null);
    }

    // Find the spell setting that matches the recognized gesture.
    SpellSetting GetSpellSetting(GestureType gesture)
    {
        foreach (SpellSetting setting in spellSettings)
        {
            if (setting.gestureType == gesture)
            {
                return setting;
            }
        }

        return null;
    }

    // Spend blood mana if a mana system is assigned.
    bool SpendMana(int cost)
    {
        if (bloodMana == null)
        {
            return true;
        }

        return bloodMana.SpendMana(cost);
    }

    // Blood Slashes:
    // Finds the closest enemies with the Enemy tag and spawns one slash for each target.
    void CastBloodSlashes(SpellSetting setting, Vector3 position, Vector3 direction)
    {
        List<Transform> targets = FindClosestEnemiesByTag(
            position,
            setting.enemyTag,
            setting.homingTargetCount,
            setting.homingSearchRadius
        );

        // If no enemy is found, still spawn one slash forward.
        if (targets.Count == 0)
        {
            SpawnConfiguredSpell(setting, position, direction, null, null);
            return;
        }

        foreach (Transform target in targets)
        {
            Vector3 targetDirection = (target.position - position).normalized;

            SpawnConfiguredSpell(
                setting,
                position,
                targetDirection,
                target,
                null
            );
        }
    }

    // Pulsing Blood:
    // Spawns the beam from beamStartPoint, usually WandTip.
    void CastPulsingBlood(SpellSetting setting, Vector3 position, Vector3 direction)
    {
        Transform origin = beamStartPoint;

        if (origin == null)
        {
            Debug.LogWarning("Beam Start Point is missing. Assign WandTip to SpellCaster.");
            return;
        }

        SpawnConfiguredSpell(
            setting,
            origin.position,
            origin.forward,
            null,
            origin
        );
    }

    // General spell spawning function.
    // Works for normal projectiles, homing slashes, AOE spells, knockback waves, and beam spells.
    void SpawnConfiguredSpell(
        SpellSetting setting,
        Vector3 position,
        Vector3 direction,
        Transform homingTarget,
        Transform beamOrigin
    )
    {
        if (setting.spellPrefab == null)
        {
            Debug.LogWarning("Missing spell prefab for: " + setting.spellName);
            return;
        }

        // Spawn position for normal projectiles.
        Vector3 spawnPos =
            position +
            direction.normalized * setting.spawnOffset.z +
            Vector3.up * setting.spawnOffset.y +
            Vector3.right * setting.spawnOffset.x;

        // Rotation offset is declared once here.
        // This avoids duplicate variable declaration errors.
        Quaternion offsetRotation = Quaternion.Euler(setting.rotationOffset);

        GameObject obj;

        // Beam spell:
        // It is parented to WandTip, so it moves with the player's hand.
        // Rotation Offset works because we set localRotation to offsetRotation.
        if (setting.effectType == SpellEffectType.Beam && beamOrigin != null)
        {
            obj = Instantiate(
                setting.spellPrefab,
                beamOrigin.position,
                beamOrigin.rotation * offsetRotation,
                beamOrigin
            );

            // Keep the beam exactly at WandTip.
            obj.transform.localPosition = Vector3.zero;

            // Apply beam direction offset locally.
            obj.transform.localRotation = offsetRotation;
        }
        else
        {
            // Normal projectile:
            // Face the cast direction, then apply custom rotation offset.
            Quaternion baseRotation = Quaternion.LookRotation(direction);
            Quaternion finalRotation = baseRotation * offsetRotation;

            obj = Instantiate(
                setting.spellPrefab,
                spawnPos,
                finalRotation
            );
        }

        UniversalSpellProjectile projectile = obj.GetComponent<UniversalSpellProjectile>();

        if (projectile == null)
        {
            Debug.LogWarning("UniversalSpellProjectile missing on prefab: " + setting.spellName);
            return;
        }

        projectile.Initialize(
            setting,
            direction,
            homingTarget,
            beamOrigin
        );
    }

    // Finds closest enemies by tag.
    // This is mainly used by Blood Slashes.
    List<Transform> FindClosestEnemiesByTag(
        Vector3 origin,
        string enemyTag,
        int count,
        float searchRadius
    )
    {
        List<Transform> result = new List<Transform>();

        if (string.IsNullOrEmpty(enemyTag))
        {
            Debug.LogWarning("Enemy tag is empty.");
            return result;
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        List<Transform> validEnemies = new List<Transform>();

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(origin, enemy.transform.position);

            if (distance <= searchRadius)
            {
                validEnemies.Add(enemy.transform);
            }
        }

        validEnemies.Sort((a, b) =>
        {
            float distanceA = Vector3.Distance(origin, a.position);
            float distanceB = Vector3.Distance(origin, b.position);

            return distanceA.CompareTo(distanceB);
        });

        for (int i = 0; i < validEnemies.Count && i < count; i++)
        {
            result.Add(validEnemies[i]);
        }

        return result;
    }
}