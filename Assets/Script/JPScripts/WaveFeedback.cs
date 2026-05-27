using System.Collections;
using TMPro;
using UnityEngine;

public class WaveFeedback : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float deactiveDelay = 3.0f;

    [Header("Text")]
    [SerializeField] private string[] feedbackText;
    //[SerializeField] private int waveDifficulty = 0;

    [Header("VFX")]
    [SerializeField] private GameObject waveFeedbackObject;
    private TMP_Text waveDifficultyText;

    private WaveWatcher waveWatcher;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (waveWatcher == null)
            waveWatcher = gameObject.GetComponent<WaveWatcher>();
        if (waveDifficultyText == null)
            waveDifficultyText = GameObject.Find("WaveDifficultyText").GetComponent<TMP_Text>();
        if (waveFeedbackObject == null)
            waveFeedbackObject = GameObject.Find("WaveDifficultyFeedback");

        // make sure its not visible
        waveFeedbackObject.SetActive(false);
    }

    public void activateWaveFeedback(WaveLevel waveLevel)
    {
        StartCoroutine(WaveFeedbackCoroutine(waveLevel));
    }

    private IEnumerator WaveFeedbackCoroutine(WaveLevel waveLevel)
    {
        waveFeedbackObject.SetActive(true);

        //change text according to waveLevel
        waveDifficultyText.text = feedbackText[(int)waveLevel];

        yield return new WaitForSeconds(deactiveDelay);

        waveFeedbackObject.SetActive(false);
    }
}
