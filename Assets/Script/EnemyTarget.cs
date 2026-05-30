using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    public static int enemiesKilled = 0;

    [Header("Blood Orb Drop")]
    public GameObject bloodOrbPrefab;
    public Transform spawnPoint;
    public int orbHealAmount = 20;

    [Header("Damage Placeholder")]
    public int currentHealth = 100;
    public bool destroyOnAnySpellHit = false;

    public void OnHit()
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.Play(SFXManager.Instance.spellHitClip);

        KillEnemy();
    }

    public void OnSpellHit(SpellHitData data)
    {
        Debug.Log(
            "Enemy hit by spell: " +
            data.spellName +
            " | Damage Placeholder: " +
            data.damageAmount
        );

        currentHealth -= data.damageAmount;

        if (destroyOnAnySpellHit || currentHealth <= 0)
        {
            KillEnemy();
        }
    }

    void KillEnemy()
    {
        if (CompareTag("Enemy"))
        {
            enemiesKilled++;
            Debug.Log("Enemies killed: " + enemiesKilled);
        }

        DropBloodOrb();
        Destroy(gameObject);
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
                bloodOrb.healAmount = orbHealAmount;
        }
    }
}