using UnityEngine;

public class TutorialKillEnemyGoal : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;
    [SerializeField] private AudioSource audioSource;

    private void OnCollisionEnter(Collision collision)
    {
        //play the laughing SFX
        audioSource.Play();

        tutorialManager.NextTutorial();
        //Destroy(gameObject);
    }
}
