using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("Spell SFX")]
    public AudioClip spellCastClip;
    public AudioClip spellHitClip;

    [Header("Basic Attack SFX")]
    public AudioClip basicAttackFireClip;
    public AudioClip basicAttackHitClip;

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
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }

    /// Play a clip at a specific world position (for spatialized hit sounds)
    public void PlayAtPoint(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, position, volume);
    }

    public void SetSFXVolume(float volume)
    {
        if (audioSource != null)
            audioSource.volume = volume;
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
    }
}
