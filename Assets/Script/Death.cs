using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Death : MonoBehaviour
{
    [Header("Fade")]
    public Image blackScreen;
    public float fadeSpeed = 4f;

    [Header("Death Cleanup")]
    public GameObject waveHandlerObject;

    [Header("Death Text")]
    public TextMeshProUGUI deathText;
    public TextMeshProUGUI deathTime;
    public float textFadeDelay = 2f;
    public float textFadeSpeed = 1f;

    [Header("Restart Button")]
    public CanvasGroup restartButtonCanvasGroup;
    public float restartButtonDelay = 4f;

    private float finalSurvivalTime;
    private bool hasDied = false;

    public void Die()
    {
        // Prevent death logic running multiple times
        if (hasDied)
            return;

        hasDied = true;

        // Record survival time before disabling the wave handler
        finalSurvivalTime = WaveHandlerScript.gameTimer;

        Debug.Log("Player died");

        StopWaves();
        DeleteAllEnemies();

        StartCoroutine(FadeToBlack());
        StartCoroutine(FadeInDeathText());
        StartCoroutine(FadeInDeathTime());
        StartCoroutine(ShowRestartButton());
    }

    void StopWaves()
    {
        if (waveHandlerObject != null)
            waveHandlerObject.SetActive(false);
    }

    void DeleteAllEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
            Destroy(enemy);
    }

    IEnumerator FadeToBlack()
    {
        Color color = blackScreen.color;

        while (color.a < 1f)
        {
            color.a += Time.deltaTime * fadeSpeed;
            blackScreen.color = color;
            yield return null;
        }

        color.a = 1f;
        blackScreen.color = color;
    }

    IEnumerator FadeInDeathText()
    {
        yield return new WaitForSeconds(textFadeDelay);

        Color color = deathText.color;

        while (color.a < 1f)
        {
            color.a += Time.deltaTime * textFadeSpeed;
            deathText.color = color;
            yield return null;
        }

        color.a = 1f;
        deathText.color = color;
    }

    IEnumerator FadeInDeathTime()
    {
        yield return new WaitForSeconds(textFadeDelay + 1.5f);

        int minutes = Mathf.FloorToInt(finalSurvivalTime / 60f);
        int seconds = Mathf.FloorToInt(finalSurvivalTime % 60f);

        string minuteText = minutes == 1 ? "minute" : "minutes";
        string secondText = seconds == 1 ? "second" : "seconds";

        if (minutes <= 0)
            deathTime.text = $"You survived for {seconds} {secondText}...";
        else if (seconds <= 0)
            deathTime.text = $"You survived for {minutes} {minuteText}...";
        else
            deathTime.text = $"You survived for {minutes} {minuteText} and {seconds} {secondText}...";

        Color color = deathTime.color;

        while (color.a < 1f)
        {
            color.a += Time.deltaTime * textFadeSpeed;
            deathTime.color = color;
            yield return null;
        }

        color.a = 1f;
        deathTime.color = color;
    }

    IEnumerator ShowRestartButton()
    {
        yield return new WaitForSeconds(restartButtonDelay);

        restartButtonCanvasGroup.alpha = 1f;
        restartButtonCanvasGroup.interactable = true;
        restartButtonCanvasGroup.blocksRaycasts = true;
    }

    public void RestartScene()
    {
        StartCoroutine(RestartSceneRoutine());
    }

    IEnumerator RestartSceneRoutine()
    {
        yield return new WaitForSeconds(0.2f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}