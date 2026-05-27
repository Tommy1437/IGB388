using UnityEngine;

public class TutorialContinueWhenHeal : MonoBehaviour
{
    [Header("Must assign")]
    [SerializeField] private PlayerBloodHealth playerHealth;
    [SerializeField] private TutorialManager tutorialManager;

    [Header("Stats")]
    [SerializeField] private int savedPlayerHealth;

    private bool hasContinued = false;

    void Start()
    {
        //to check if it has changed
        savedPlayerHealth = playerHealth.currentHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (hasContinued == true)
            return;


        if (playerHealth.currentHealth != savedPlayerHealth)
        {
            tutorialManager.NextTutorial();
            hasContinued = true;
        }
    }
}
