using System.Collections.Generic;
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
    private float sfxVolume = 1f;
    private readonly List<AudioSource> registeredSFXSources = new List<AudioSource>();

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void RegisterSFXSource(AudioSource source)
    {
        if (source != null && !registeredSFXSources.Contains(source))
        {
            registeredSFXSources.Add(source);
            source.volume = sfxVolume;
        }
    }

    public void UnregisterSFXSource(AudioSource source)
    {
        registeredSFXSources.Remove(source);
    }

    public void Play(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }

    public void PlayAtPoint(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, position, volume * sfxVolume);
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;
        if (audioSource != null)
            audioSource.volume = volume;

        for (int i = registeredSFXSources.Count - 1; i >= 0; i--)
        {
            if (registeredSFXSources[i] == null)
                registeredSFXSources.RemoveAt(i);
            else
                registeredSFXSources[i].volume = volume;
        }
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
    }
}
