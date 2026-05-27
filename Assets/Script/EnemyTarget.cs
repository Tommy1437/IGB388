using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    public GameObject bloodOrbPrefab;
    public Transform spawnPoint;
    public int orbHealAmount = 20;

    public void OnHit()
    {
        SFXManager.Instance.Play(SFXManager.Instance.spellHitClip);
        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : transform.position;

        if (bloodOrbPrefab != null)
        {
            GameObject orb = Instantiate(bloodOrbPrefab, spawnPos, Quaternion.identity);
            BloodOrb bloodOrb = orb.GetComponent<BloodOrb>();

            if (bloodOrb != null)
            {
                bloodOrb.healAmount = orbHealAmount;
            }
        }

        Destroy(gameObject);
    }
}