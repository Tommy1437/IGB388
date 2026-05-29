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
    public GameObject hitEffectPrefab;        // World impact effect, such as Blood-Ball explosion.
    public GameObject enemyEffectPrefab;      // Effect attached to enemies when hit.
    public float enemyEffectDuration = 2f;

    [Header("Audio")]
    public AudioClip castSound;               // Sound played when this spell is cast.
    public AudioClip hitSound;                // Sound played when this spell hits an enemy.
    public float castVolume = 1f;
    public float hitVolume = 1f;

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

    [Header("Audio")]
    public AudioSource audioSource;
    // Add an AudioSource to SpellManager and drag it here.
    // This is used for spell casting sounds.

    [Header("Beam Origin")]
    public Transform beamStartPoint;
    // Drag WandTip here.
    // Pulsing Blood starts from this point and follows the wand.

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

        // Play the casting sound once when the spell is released.
        PlayCastSound(setting, position);

        // Blood Slashes searches for nearby enemies before spawning.
        if (setting.effectType == SpellEffectType.HomingSlashes)
        {
            CastBloodSlashes(setting, position, direction);
            return;
        }

        // Pulsing Blood must be attached to WandTip.
        if (setting.effectType == SpellEffectType.Beam)
        {
            CastPulsingBlood(setting);
            return;
        }

        // Normal projectile spell.
        SpawnConfiguredSpell(setting, position, direction, null, null);
    }

    // Find the SpellSetting that matches the recognized gesture.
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

    // Spend blood mana if a mana system exists.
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
    // Spawns the beam from WandTip and parents it to WandTip.
    void CastPulsingBlood(SpellSetting setting)
    {
        if (beamStartPoint == null)
        {
            Debug.LogWarning("Beam Start Point is missing. Assign WandTip to SpellCaster.");
            return;
        }

        SpawnConfiguredSpell(
            setting,
            beamStartPoint.position,
            beamStartPoint.forward,
            null,
            beamStartPoint
        );
    }

    // General spell spawning function.
    // Works for normal projectiles, homing slashes, AOE spells, knockback waves, and beams.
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

        Vector3 spawnPos =
            position +
            direction.normalized * setting.spawnOffset.z +
            Vector3.up * setting.spawnOffset.y +
            Vector3.right * setting.spawnOffset.x;

        Quaternion offsetRotation = Quaternion.Euler(setting.rotationOffset);

        GameObject obj;

        // Beam spell:
        // Parent it to WandTip so it moves with the player's hand.
        if (setting.effectType == SpellEffectType.Beam && beamOrigin != null)
        {
            obj = Instantiate(
                setting.spellPrefab,
                beamOrigin.position,
                beamOrigin.rotation * offsetRotation,
                beamOrigin
            );

            // Keep the beam exactly at the WandTip.
            obj.transform.localPosition = Vector3.zero;

            // Allow Rotation Offset to control the beam direction.
            obj.transform.localRotation = offsetRotation;
        }
        else
        {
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
    // Mainly used by Blood Slashes.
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

    // Plays spell cast sound.
    void PlayCastSound(SpellSetting setting, Vector3 castPosition)
    {
        if (setting == null) return;

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlaySpellFireSound(
                setting.spellName,
                setting.castSound,
                castPosition
            );
        }
        else if (setting.castSound != null)
        {
            if (audioSource != null)
                audioSource.PlayOneShot(setting.castSound, setting.castVolume);
            else
                AudioSource.PlayClipAtPoint(setting.castSound, castPosition, setting.castVolume);
        }
    }
}