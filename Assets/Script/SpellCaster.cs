using UnityEngine;

public class SpellCaster : MonoBehaviour
{
    public GameObject bloodSlashPrefab;
    public GameObject bloodOrbPrefab;
    public GameObject shieldPrefab;
    public GameObject healEffectPrefab;

    public void CastSpell(GestureType gesture, Vector3 castPosition, Vector3 forwardDirection)
    {
        switch (gesture)
        {
            case GestureType.HorizontalLine:
                CastBloodSlash(castPosition, forwardDirection);
                break;

            case GestureType.VerticalLine:
                CastBloodSpike(castPosition, forwardDirection);
                break;

            case GestureType.VShape:
                CastShield(castPosition);
                break;

            case GestureType.Circle:
                CastHeal(castPosition);
                break;

            default:
                Debug.Log("No valid spell.");
                break;
        }
    }

    void CastBloodSlash(Vector3 pos, Vector3 dir)
    {
        if (bloodSlashPrefab != null)
        {
            Vector3 spawnPos = pos + dir.normalized * 0.5f;
            GameObject obj = GameObject.Instantiate(
                bloodSlashPrefab,
                spawnPos,
                Quaternion.LookRotation(dir)
            );

            ProjectileSpell projectile = obj.GetComponent<ProjectileSpell>();
            if (projectile != null)
            {
                projectile.Initialize(dir);
            }
        }

        Debug.Log("Cast Blood Slash");
    }

    void CastBloodSpike(Vector3 pos, Vector3 dir)
    {
        if (bloodOrbPrefab != null)
        {
            GameObject.Instantiate(bloodOrbPrefab, pos + dir * 1.5f, Quaternion.identity);
        }

        Debug.Log("Cast Blood Spike");
    }

    void CastShield(Vector3 pos)
    {
        if (shieldPrefab != null)
        {
            GameObject.Instantiate(shieldPrefab, pos + Vector3.forward * 1f, Quaternion.identity);
        }

        Debug.Log("Cast Blood Shield");
    }

    void CastHeal(Vector3 pos)
    {
        if (healEffectPrefab != null)
        {
            GameObject.Instantiate(healEffectPrefab, pos, Quaternion.identity);
        }

        Debug.Log("Cast Heal");
    }
}