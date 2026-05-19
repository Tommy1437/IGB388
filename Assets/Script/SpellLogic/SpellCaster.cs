using UnityEngine;

public class SpellCaster : MonoBehaviour
{
    [Header("Spell Prefabs")]
    public GameObject bloodBallPrefab;
    public GameObject bloodWavePrefab;
    public GameObject sanguineSpikePrefab;
    public GameObject bloodSlashesPrefab;
    public GameObject pulsingBloodPrefab;

    [Header("Blood Mana")]
    public BloodMana bloodMana;

    public int bloodBallCost = 30;
    public int bloodWaveCost = 20;
    public int sanguineSpikeCost = 35;
    public int bloodSlashesCost = 25;
    public int pulsingBloodCost = 40;

    [Header("Projectile Rotation Offsets")]
    public Vector3 bloodBallRotationOffset = Vector3.zero;
    public Vector3 bloodWaveRotationOffset = Vector3.zero;
    public Vector3 sanguineSpikeRotationOffset = Vector3.zero;
    public Vector3 bloodSlashesRotationOffset = Vector3.zero;
    public Vector3 pulsingBloodRotationOffset = Vector3.zero;

    // Cast spell based on recognized gesture
    public void CastSpell(GestureType gesture, Vector3 position, Vector3 direction)
    {
        switch (gesture)
        {
            case GestureType.Circle:
                CastBloodBall(position, direction);
                break;

            case GestureType.WShape:
                CastBloodWave(position, direction);
                break;

            case GestureType.VerticalLine:
                CastSanguineSpike(position, direction);
                break;

            case GestureType.HorizontalLine:
                CastBloodSlashes(position, direction);
                break;

            case GestureType.UpsideDownU:
                CastPulsingBlood(position, direction);
                break;

            default:
                Debug.Log("Unknown spell.");
                break;
        }
    }

    void CastBloodBall(Vector3 position, Vector3 direction)
    {
        if (!SpendMana(bloodBallCost))
            return;

        SpawnProjectile(
            bloodBallPrefab,
            position,
            direction,
            bloodBallRotationOffset
        );

        Debug.Log("Cast Blood Ball");
    }

    void CastBloodWave(Vector3 position, Vector3 direction)
    {
        if (!SpendMana(bloodWaveCost))
            return;

        SpawnProjectile(
            bloodWavePrefab,
            position,
            direction,
            bloodWaveRotationOffset
        );

        Debug.Log("Cast Blood Wave");
    }

    void CastSanguineSpike(Vector3 position, Vector3 direction)
    {
        if (!SpendMana(sanguineSpikeCost))
            return;

        SpawnProjectile(
            sanguineSpikePrefab,
            position,
            direction,
            sanguineSpikeRotationOffset
        );

        Debug.Log("Cast Sanguine Spike");
    }

    void CastBloodSlashes(Vector3 position, Vector3 direction)
    {
        if (!SpendMana(bloodSlashesCost))
            return;

        SpawnProjectile(
            bloodSlashesPrefab,
            position,
            direction,
            bloodSlashesRotationOffset
        );

        Debug.Log("Cast Blood Slashes");
    }

    void CastPulsingBlood(Vector3 position, Vector3 direction)
    {
        if (!SpendMana(pulsingBloodCost))
            return;

        SpawnProjectile(
            pulsingBloodPrefab,
            position,
            direction,
            pulsingBloodRotationOffset
        );

        Debug.Log("Cast Pulsing Blood");
    }

    bool SpendMana(int cost)
    {
        // If no mana system is assigned, allow spell casting.
        if (bloodMana == null)
            return true;

        return bloodMana.SpendMana(cost);
    }

    void SpawnProjectile(GameObject prefab, Vector3 position, Vector3 direction, Vector3 rotationOffset)
    {
        if (prefab == null)
        {
            Debug.LogWarning("Spell prefab is missing.");
            return;
        }

        Vector3 spawnPos = position + direction.normalized * 0.15f;

        // This makes the projectile face the wand direction.
        Quaternion baseRotation = Quaternion.LookRotation(direction);

        // This adds a custom rotation offset for each spell.
        Quaternion offsetRotation = Quaternion.Euler(rotationOffset);

        // Final rotation = wand direction + custom spell offset.
        Quaternion finalRotation = baseRotation * offsetRotation;

        GameObject obj = Instantiate(
            prefab,
            spawnPos,
            finalRotation
        );

        ProjectileSpell projectile = obj.GetComponent<ProjectileSpell>();

        if (projectile != null)
        {
            projectile.Initialize(direction);
        }
    }
}