using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("Spell SFX")]
    public AudioClip spellCastClip;
    public AudioClip spellHitClip;

    [Header("Player SFX")]
    public AudioClip playerDamagedClip;
    public AudioClip orbCollectClip;
    public AudioClip orbCrushClip;

    [Header("UI SFX")]
    public AudioClip menuOpenClip;

    private AudioSource audioSource;

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void Play(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }

    public void SetSFXVolume(float volume)
    {
        audioSource.volume = volume;
    }

    public void SetMasterVolume(float volume)
    {  
        AudioListener.volume = volume;
    }
}