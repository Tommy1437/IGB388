using NUnit.Framework.Constraints;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TutorialCompletionRemember : MonoBehaviour
{
    [Header("MUST ASSIGN")]
    //[SerializeField] private bool skipMistressDialogue = false;
    [SerializeField] private GameObject mistressDialogue;
    [SerializeField] private float savePlayedDelay = 3.0f;

    [Header("MainMenu")]
    [SerializeField] private GameObject skipTutorialOrb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerPrefs.GetInt("hasSeenTutorial") == 1)
        {
            if (skipTutorialOrb != null)
                skipTutorialOrb.SetActive(true);
        }
        else
        {
            if (skipTutorialOrb != null)
                skipTutorialOrb.SetActive(false);
        }

        if (mistressDialogue != null)
        {
            if (PlayerPrefs.GetInt("hasPlayed") == 1)
            {
                SkipMistressDialogue();
            }
            else
            {
                Debug.Log("First time playing, player prefs int = " + PlayerPrefs.GetInt("hasPlayed"));
            }
        }
    }

    // for buttons
    public void RememberTutorialComplete()
    {
        PlayerPrefs.SetInt("hasSeenTutorial", 1);
        Debug.Log("hasSeenTutorial activated!");
        PlayerPrefs.Save();
    }

    public void RememberPlayed()
    {
        StartCoroutine(RememberCoroutine());
        //PlayerPrefs.SetInt("hasPlayed", 1);
        //Debug.Log("hasPlayed activated!");
    }    

    public void InstantRememberPlayed()
    {
        Debug.Log("hasPlayed activated!");
        PlayerPrefs.SetInt("hasPlayed", 1);
        PlayerPrefs.Save();
    }

    private void SkipMistressDialogue()
    {
        mistressDialogue.SetActive(false);
    }

    private IEnumerator RememberCoroutine()
    {
        Debug.Log("hasPlayed activated!");
        yield return new WaitForSeconds(savePlayedDelay);

        PlayerPrefs.SetInt("hasPlayed", 1);
        PlayerPrefs.Save();
    }
}
