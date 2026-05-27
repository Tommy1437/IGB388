using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private GameObject[] tutorials;
    [SerializeField] private int currentTutorialNumber;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //currentTutorialNumber = 0;
    }

    // Update is called once per frame
    void Update()
    {
        // for skipping tutorials
        if (Keyboard.current.lKey.wasPressedThisFrame == true)
        {
            NextTutorial();
        }

        for (int i = 0; i < tutorials.Length; i++) //ensures only current tutorial is active
        {
            if(i == currentTutorialNumber) //is current tutorial number correct?
            {
                tutorials[i].SetActive(true);
                
                //Debug.Log("tutorial" + i + "active");
            }
            else
            {
                tutorials[i].SetActive(false); //deactivate if not

                //Debug.Log("tutorial" + i + "deactivated");
            }
        }
    }

    public void ChooseTutorial(int number) // go to specified tutorial
    {
        currentTutorialNumber = number;
    }

    public void NextTutorial() //go next
    {
        currentTutorialNumber += 1;
    }
}
