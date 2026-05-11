using UnityEngine;
/// <summary>
/// Handles spawning and executing spells based on gesture input.
/// </summary>
public class SpellCaster : MonoBehaviour
{
    public GameObject bloodSlashPrefab;
    public GameObject bloodOrbPrefab;
    public GameObject shieldPrefab;
    public GameObject healEffectPrefab;
    /// <summary>
    /// Main entry: cast spell based on gesture type.
    /// </summary>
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
    /// <summary>
    /// Spawn forward projectile slash.
    /// </summary>
    void CastBloodSlash(Vector3 pos, Vector3 dir)
    {
        if (bloodSlashPrefab != null)
        {
            Vector3 spawnPos = pos + dir.normalized * 0.1f;

            GameObject obj = Instantiate(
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
    /// Spawn spike attack.
    void CastBloodSpike(Vector3 pos, Vector3 dir)
    {
        if (bloodOrbPrefab != null)
        {
            GameObject.Instantiate(bloodOrbPrefab, pos + dir * 1.5f, Quaternion.identity);
        }

        Debug.Log("Cast Blood Spike");
    }
    /// Spawn shield in front of player.
    void CastShield(Vector3 pos)
    {
        if (shieldPrefab != null)
        {
            GameObject.Instantiate(shieldPrefab, pos + Vector3.forward * 1f, Quaternion.identity);
        }

        Debug.Log("Cast Blood Shield");
    }
    /// Spawn healing effect.
    void CastHeal(Vector3 pos)
    {
        if (healEffectPrefab != null)
        {
            GameObject.Instantiate(healEffectPrefab, pos, Quaternion.identity);
        }

        Debug.Log("Cast Heal");
    }
}