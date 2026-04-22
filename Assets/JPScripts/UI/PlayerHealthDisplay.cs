using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthDisplay : MonoBehaviour
{
    [SerializeField] private PlayerBloodHealth playerHealth;

    [SerializeField] private int health;
    [SerializeField] private int maxHealth;

    //If needed
    [SerializeField] private Sprite emptyFang;
    [SerializeField] private Sprite fullFang;

    [SerializeField] private Image[] fangs;
     
    // //Full bar
    // [SerializeField] GameObject bar1;
    // [SerializeField] GameObject bar2;
    // [SerializeField] GameObject bar3;
    // [SerializeField] GameObject bar4;

    // //Empty Bar
    // [SerializeField] GameObject emptyBar1;
    // [SerializeField] GameObject emptyBar2;
    // [SerializeField] GameObject emptyBar3;
    // [SerializeField] GameObject emptyBar4;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //get info
        health = playerHealth.currentHealth;
        maxHealth = playerHealth.maxHealth;

        for (int i = 0; i < fangs.Length; i++) //loop for x amount of fangs (4)
        {
            // Kept in case we change to different sprites instead of changing colors
            // if (i < health)
            // {
            //     fangs[i].sprite = emptyFang;
            // }
            // else
            // {
            //     fangs[i].sprite = fullFang;
            // }

            if (i < health)
            {
                fangs[i].color = Color.red; //change into red color (full)
            }
            else
            {
                fangs[i].color = Color.white; //change into white (empty)
            }


            if(i < maxHealth) //if maxhealth = 4, show 4 etc
            {
                fangs[i].enabled = true;
            }

            else //else disable the image
            {
                fangs[i].enabled = false;
            }
        }
        
        
        
        //updateHealthBar();
    }

    // public void updateHealthBar()
    // {
    //     //if
    // }
}
