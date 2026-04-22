using UnityEngine;

public class TutorialKillEnemyGoal : MonoBehaviour
{
    //this is jp code rest is tommy
    TutorialManager tutorialManager;
    /////////////////
    public GameObject bloodOrbPrefab;
    public Transform spawnPoint;
    public int orbHealAmount = 20;

    public void OnHit()
    {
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

        //THIS IS THE LINE THAT IS MY CODE, REST IS TOMMY'S!!!!!!!!!!!!!!!!!!!!!!!!!
        tutorialManager.NextTutorial();

        Destroy(gameObject);
    }
}
