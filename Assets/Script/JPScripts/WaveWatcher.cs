using UnityEngine;

public enum waveLevel
{
    Paused,
    Common,
    Uncommon,
    Rare,
    Legendary
}

public class WaveWatcher : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _volume = 1.0f; // this should be replaced with SFXManager when its done

    [Header("MUST BE ASSIGNED")]
    [SerializeField] private AudioClip difficultyIncreaseSFX;

    [Header("Auto assign")]
    [SerializeField] private WaveHandlerScript waveHandler;
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private waveLevel currentWaveLevel;

    //For pausing
    private waveLevel holdWaveLevel;

    void Awake()
    {
        //Auto assign
        if(waveHandler == null)
        {
            waveHandler = gameObject.GetComponent<WaveHandlerScript>();
            Debug.Log("WaveHander could not be found!");
        }
        if (audioSource == null)
            audioSource = gameObject.GetComponent<AudioSource>();
    }

    public void nextWaveLevel()
    {
        //stop here if paused or legendary
        if (currentWaveLevel == waveLevel.Legendary || currentWaveLevel == waveLevel.Paused)
            return;

        // insert SFX here
        audioSource.PlayOneShot(difficultyIncreaseSFX, _volume);

        currentWaveLevel++;
    }
    public waveLevel getCurrentWaveLevel()
    {
        return currentWaveLevel;
    }

    public void pauseWave()
    {
        holdWaveLevel = currentWaveLevel;

        currentWaveLevel = waveLevel.Paused;
    }

    public void resumeWave()
    {
        currentWaveLevel = holdWaveLevel;
    }
}
