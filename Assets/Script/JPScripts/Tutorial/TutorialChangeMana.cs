using UnityEngine;

public class TutorialDrainMana : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool drainMana = false;
    [SerializeField] private BloodMana playerMana;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerMana == null)
            Debug.Log("playerMana not assigned bruv >:(");

        if (drainMana == true)
        {
            playerMana.currentMana = 0;
        }
        else
        {
            playerMana.currentMana = 1000;
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        //if(drainMana == true)
        //{
        //    playerMana.currentMana = 0;
        //}

        //playerMana.currentMana = 100;
    }
}
