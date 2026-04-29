using UnityEngine;

public class SpellCaster : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject bloodSlashPrefab;
    public GameObject bloodOrbPrefab;
    public GameObject shieldPrefab;
    public GameObject healEffectPrefab;

    [Header("Mana")]
    public BloodMana bloodMana;
    public int bloodSlashCost = 20;
    public int bloodOrbCost = 30;
    public int shieldCost = 25;
    public int healCost = 15;

    public void CastSpell(GestureType gesture, Vector3 position, Vector3 direction)
    {
        switch (gesture)
        {
            case GestureType.HorizontalLine:
                CastBloodSlash(position, direction);
                break;

            case GestureType.Circle:
                CastBloodOrb(position, direction);
                break;

            case GestureType.VShape:
                CastShield(position, direction);
                break;

            case GestureType.VerticalLine:
                CastHeal(position);
                break;

            default:
                Debug.Log("Unknown spell.");
                break;
        }
    }

    void CastBloodSlash(Vector3 position, Vector3 direction)
    {
        if (bloodMana != null && !bloodMana.SpendMana(bloodSlashCost))
            return;

        if (bloodSlashPrefab == null) return;

        Vector3 spawnPos = position + direction.normalized * 0.1f;

        GameObject obj = Instantiate(
            bloodSlashPrefab,
            spawnPos,
            Quaternion.LookRotation(direction)
        );

        ProjectileSpell projectile = obj.GetComponent<ProjectileSpell>();
        if (projectile != null)
        {
            projectile.Initialize(direction);
        }

        Debug.Log("Cast Blood Slash");
    }

    void CastBloodOrb(Vector3 position, Vector3 direction)
    {
        if (bloodMana != null && !bloodMana.SpendMana(bloodOrbCost))
            return;

        if (bloodOrbPrefab == null) return;

        Vector3 spawnPos = position + direction.normalized * 0.1f;

        Instantiate(
            bloodOrbPrefab,
            spawnPos,
            Quaternion.LookRotation(direction)
        );

        Debug.Log("Cast Blood Orb");
    }

    void CastShield(Vector3 position, Vector3 direction)
    {
        if (bloodMana != null && !bloodMana.SpendMana(shieldCost))
            return;

        if (shieldPrefab == null) return;

        Vector3 spawnPos = position + direction.normalized * 0.5f;

        Instantiate(
            shieldPrefab,
            spawnPos,
            Quaternion.LookRotation(direction)
        );

        Debug.Log("Cast Shield");
    }

    void CastHeal(Vector3 position)
    {
        if (bloodMana != null && !bloodMana.SpendMana(healCost))
            return;

        if (healEffectPrefab != null)
        {
            Instantiate(healEffectPrefab, position, Quaternion.identity);
        }

        Debug.Log("Cast Heal");
    }
}