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
    public TextMeshProUGUI points;
    public float textFadeDelay = 2f;
    public float textFadeSpeed = 1f;
    public float textStayDuration = 3f;

    [Header("Game Over Music")]
    public AudioClip gameOverMusic;
    public float gameOverMusicVolume = 0.5f;
    public float musicFadeSpeed = 1f;

    public TextMeshProUGUI killCounterPoints;

    private AudioSource gameOverMusicSource;

    [Header("Restart Button")]
    public CanvasGroup restartButtonCanvasGroup;
    public float restartButtonFadeSpeed = 1f;

    private float finalSurvivalTime;
    private bool hasDied = false;

    public void Die()
    {
        if (hasDied)
            return;

        hasDied = true;

        finalSurvivalTime = WaveHandlerScript.gameTimer;

        Debug.Log("Player died");

        StartCoroutine(SwitchToGameOverMusic());

        StopWaves();
        DeleteAllEnemies();
        killCounterPoints.gameObject.SetActive(false);

        StartCoroutine(FadeToBlack());
        StartCoroutine(DeathSequence());
    }

    void StopWaves()
    {
        if (waveHandlerObject != null)
        {
            WaveHandlerScript waveScript = waveHandlerObject.GetComponent<WaveHandlerScript>();

            if (waveScript != null)
                waveScript.enabled = false;
        }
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

    IEnumerator DeathSequence()
    {
        yield return StartCoroutine(FadeInDeathText());
        yield return StartCoroutine(FadeInDeathTime());
        yield return StartCoroutine(FadeInPoints());

        yield return new WaitForSeconds(textStayDuration);

        yield return StartCoroutine(FadeOutText(deathText));
        yield return StartCoroutine(FadeOutText(deathTime));
        yield return StartCoroutine(FadeOutText(points));

        yield return StartCoroutine(FadeInRestartButton());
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
        yield return new WaitForSeconds(1.5f);

        int minutes = Mathf.FloorToInt(finalSurvivalTime / 60f);
        int seconds = Mathf.FloorToInt(finalSurvivalTime % 60f);

        string minuteText = minutes == 1 ? "minute" : "minutes";
        string secondText = seconds == 1 ? "second" : "seconds";

        if (minutes <= 0)
            deathTime.text = $"You survived for {seconds} {secondText}...";
        else if (seconds <= 0)
            deathTime.text = $"You survived for {minutes} {minuteText}...";
        else
            deathTime.text =
                $"You survived for {minutes} {minuteText} and {seconds} {secondText}...";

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

    IEnumerator FadeInPoints()
    {
        yield return new WaitForSeconds(1.5f);

        points.text = $"You killed {EnemyTarget.enemiesKilled} enemies in total...";

        Color color = points.color;

        while (color.a < 1f)
        {
            color.a += Time.deltaTime * textFadeSpeed;
            points.color = color;
            yield return null;
        }

        color.a = 1f;
        points.color = color;
    }

    IEnumerator FadeOutText(TextMeshProUGUI text)
    {
        Color color = text.color;

        while (color.a > 0f)
        {
            color.a -= Time.deltaTime * textFadeSpeed;
            text.color = color;
            yield return null;
        }

        color.a = 0f;
        text.color = color;
    }

    IEnumerator FadeInRestartButton()
    {
        restartButtonCanvasGroup.interactable = true;
        restartButtonCanvasGroup.blocksRaycasts = true;

        while (restartButtonCanvasGroup.alpha < 1f)
        {
            restartButtonCanvasGroup.alpha += Time.deltaTime * restartButtonFadeSpeed;
            yield return null;
        }

        restartButtonCanvasGroup.alpha = 1f;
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

    IEnumerator SwitchToGameOverMusic()
    {
        AudioSource mainMusic = null;

        if (waveHandlerObject != null)
            mainMusic = waveHandlerObject.GetComponent<AudioSource>();

        gameOverMusicSource = gameObject.AddComponent<AudioSource>();
        gameOverMusicSource.clip = gameOverMusic;
        gameOverMusicSource.volume = 0f;
        gameOverMusicSource.loop = true;
        gameOverMusicSource.playOnAwake = false;

        if (gameOverMusic != null)
            gameOverMusicSource.Play();

        while (gameOverMusicSource.volume < gameOverMusicVolume)
        {
            if (mainMusic != null)
                mainMusic.volume = Mathf.MoveTowards(
                    mainMusic.volume,
                    0f,
                    Time.deltaTime * musicFadeSpeed
                );

            gameOverMusicSource.volume = Mathf.MoveTowards(
                gameOverMusicSource.volume,
                gameOverMusicVolume,
                Time.deltaTime * musicFadeSpeed
            );

            yield return null;
        }

        if (mainMusic != null)
            mainMusic.Stop();
    }
}
