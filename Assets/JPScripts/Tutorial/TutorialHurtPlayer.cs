using UnityEngine;

public class TutorialHurtPlayer : MonoBehaviour
{
    [SerializeField] private bool activeOnStart = false;
    [SerializeField] private int damageAmount = 2;

    [SerializeField] private PlayerBloodHealth playerHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(activeOnStart == true)
        {
            playerHealth.hurtHealth(damageAmount);
            
            Debug.Log("Tutorial 3 hurt player");
        }
    }

    public void hurtPlayerButton()//for buttons and other stuff 
    {
        playerHealth.hurtHealth(damageAmount);
    }
}
