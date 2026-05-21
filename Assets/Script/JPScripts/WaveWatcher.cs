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
    private waveLevel currentWaveLevel;

    //For pausing
    private waveLevel holdWaveLevel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void nextWaveLevel()
    {
        if (currentWaveLevel != waveLevel.Legendary)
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
