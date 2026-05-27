using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    [Header("Blood Orb Drop")]
    public GameObject bloodOrbPrefab;
    public Transform spawnPoint;
    public int orbHealAmount = 20;

    [Header("Damage Placeholder")]
    public int currentHealth = 100;
    public bool destroyOnAnySpellHit = false;

    // Old method support.
    // If old projectile scripts call OnHit(), this still works.
    public void OnHit()
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.Play(SFXManager.Instance.spellHitClip);
        DropBloodOrb();
        Destroy(gameObject);
    }

    // New method support.
    // UniversalSpellProjectile sends SpellHitData here.
    public void OnSpellHit(SpellHitData data)
    {
        Debug.Log(
            "Enemy hit by spell: " +
            data.spellName +
            " | Damage Placeholder: " +
            data.damageAmount
        );

        // This is the placeholder for your teammate's damage system.
        // If your teammate handles damage, they can replace this part.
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
            GameObject orb = Instantiate(
                bloodOrbPrefab,
                spawnPos,
                Quaternion.identity
            );

            BloodOrb bloodOrb = orb.GetComponent<BloodOrb>();

            if (bloodOrb != null)
            {
                bloodOrb.healAmount = orbHealAmount;
            }
        }
    }
}