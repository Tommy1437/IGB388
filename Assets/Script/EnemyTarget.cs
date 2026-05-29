using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    [Header("Blood Orb Drop")]
    public GameObject bloodOrbPrefab;
    public Transform spawnPoint;
    public int orbHealAmount = 20;

    [Header("Damage")]
    public int currentHealth = 100;
    public bool destroyOnAnySpellHit = false;

    [Tooltip("Used by SFXManager to pick the right hit sound. " +
             "Set to 'TurtleSlime' or 'BloodSlime' to match your enemy type.")]
    public string enemyType = "Enemy";

    // Legacy support — old projectile scripts call this
    public void OnHit()
    {
        // Use generic enemy hit sound since we no longer have spellHitClip
        if (SFXManager.Instance != null)
            SFXManager.Instance.PlayEnemyHitSound(enemyType);

        DropBloodOrb();
        Destroy(gameObject);
    }

    // New method — UniversalSpellProjectile and ProjectileSpell send SpellHitData here
    public void OnSpellHit(SpellHitData data)
    {
        Debug.Log("Enemy hit by: " + data.spellName + " | Damage: " + data.damageAmount);

        // Play enemy-specific hit sound
        if (SFXManager.Instance != null)
            SFXManager.Instance.PlayEnemyHitSound(enemyType);

        currentHealth -= data.damageAmount;

        if (destroyOnAnySpellHit)
        {
            DropBloodOrb();
            Destroy(gameObject);
            return;
        }

        if (currentHealth <= 0)
        {
            DropBloodOrb();
            Destroy(gameObject);
        }
    }

    void DropBloodOrb()
    {
        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : transform.position;

        if (bloodOrbPrefab != null)
        {
            GameObject orb = Instantiate(bloodOrbPrefab, spawnPos, Quaternion.identity);

            BloodOrb bloodOrb = orb.GetComponent<BloodOrb>();
            if (bloodOrb != null)
                bloodOrb.healAmount = orbHealAmount;
        }
    }
}
