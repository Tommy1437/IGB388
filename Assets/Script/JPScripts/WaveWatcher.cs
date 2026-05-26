using UnityEngine;

public enum WaveLevel
{
    Common,
    Uncommon,
    Rare,
    Legendary,
    Paused
}

public class WaveWatcher : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _volume = 1.0f; // this should be replaced with SFXManager when its done
    [SerializeField] private bool showCommonOnStart = false;

    [Header("MUST BE ASSIGNED")]
    [SerializeField] private AudioClip difficultyIncreaseSFX;

    [Header("Auto assign")]
    [SerializeField] private WaveHandlerScript waveHandler;
    [SerializeField] private AudioSource audioSource;
    private WaveFeedback waveFeedback;

    [SerializeField] private WaveLevel currentWaveLevel;

    //For pausing
    private WaveLevel holdWaveLevel;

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

        if (waveFeedback == null)
            waveFeedback = gameObject.GetComponent<WaveFeedback>();
    }

    private void Start()
    {
        // show the starting difficulty to players
        if (showCommonOnStart == true)
            waveFeedback.activateWaveFeedback(WaveLevel.Common);
    }

    public void GoToWaveLevel(WaveLevel waveLevel)
    {
        currentWaveLevel = waveLevel;
        Debug.Log("waveLevel entered = " + waveLevel);

        ////stop here if paused
        //if (currentWaveLevel == WaveLevel.Paused)
        //    return;

        // insert SFX here
        audioSource.PlayOneShot(difficultyIncreaseSFX, _volume);

        //show difficulty increase feedback
        waveFeedback.activateWaveFeedback(waveLevel);

        ////stop here if legendary
        //if (currentWaveLevel == WaveLevel.Legendary)
        //    return;

    }
    public WaveLevel getCurrentWaveLevel()
    {
        return currentWaveLevel;
    }

    public void pauseWave()
    {
        holdWaveLevel = currentWaveLevel;

        currentWaveLevel = WaveLevel.Paused;
    }

    public void resumeWave()
    {
        currentWaveLevel = holdWaveLevel;
    }
}
