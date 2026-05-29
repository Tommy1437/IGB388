using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    // =========================
    // SPELL PREPARE SFX
    // Played in WandGestureCaster after gesture is recognised
    // and spell is loaded ready to fire.
    // =========================
    [Header("Spell Prepare SFX")]
    public AudioClip bloodBallPrepareClip;
    public AudioClip bloodWavePrepareClip;
    public AudioClip sanguineSpikePrepareClip;
    public AudioClip spellPrepareClip;      // Generic fallback

    // =========================
    // SPELL FIRE SFX
    // Played in SpellCaster when grip is released and spell launches.
    // =========================
    [Header("Spell Fire SFX")]
    public AudioClip bloodBallFireClip;
    public AudioClip bloodWaveFireClip;
    public AudioClip sanguineSpikeFireClip;
    public AudioClip spellFireClip;         // Generic fallback

    // =========================
    // BASIC ATTACK SFX
    // =========================
    [Header("Basic Attack SFX")]
    public AudioClip basicAttackFireClip;
    public AudioClip basicAttackHitClip;

    // =========================
    // ENEMY HIT SFX
    // =========================
    [Header("Enemy Hit SFX")]
    public AudioClip turtleSlimeHitClip;
    public AudioClip bloodSlimeHitClip;
    public AudioClip enemyHitClip;

    // =========================
    // PLAYER SFX
    // =========================
    [Header("Player SFX")]
    public AudioClip playerDamagedClip;
    public AudioClip orbCollectClip;
    public AudioClip orbCrushClip;

    // =========================
    // UI SFX
    // =========================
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

    public void PlayAtPoint(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, position, volume);
    }

    // =========================
    // SPELL PREPARE
    // Called by WandGestureCaster after StopDrawingAndRecognize()
    // confirms a valid gesture.
    // =========================
    public void PlaySpellPrepareSound(string spellName)
    {
        Play(GetClipBySpellName(spellName,
            bloodBallPrepareClip,
            bloodWavePrepareClip,
            sanguineSpikePrepareClip,
            spellPrepareClip));
    }

    // =========================
    // SPELL FIRE
    // Called by SpellCaster.CastSpell() when the spell launches.
    // overrideClip is setting.castSound — takes priority if assigned.
    // =========================
    public void PlaySpellFireSound(string spellName, AudioClip overrideClip, Vector3 position)
    {
        if (overrideClip != null)
        {
            Play(overrideClip);
            return;
        }

        Play(GetClipBySpellName(spellName,
            bloodBallFireClip,
            bloodWaveFireClip,
            sanguineSpikeFireClip,
            spellFireClip));
    }

    // =========================
    // ENEMY HIT
    // =========================
    public void PlayEnemyHitSound(string enemyType)
    {
        if (string.IsNullOrEmpty(enemyType)) { Play(enemyHitClip); return; }
        string lower = enemyType.ToLower();
        if (lower.Contains("turtle"))
            Play(turtleSlimeHitClip ?? enemyHitClip);
        else if (lower.Contains("blood") || lower.Contains("ground"))
            Play(bloodSlimeHitClip ?? enemyHitClip);
        else
            Play(enemyHitClip);
    }

    // =========================
    // SHARED SPELL NAME LOOKUP
    // Checks spellName for known keywords and returns the matching clip.
    // Falls back to the generic clip if no keyword matches.
    // =========================
    private AudioClip GetClipBySpellName(
        string spellName,
        AudioClip bloodBallClip,
        AudioClip bloodWaveClip,
        AudioClip sanguineSpikeClip,
        AudioClip fallback)
    {
        if (string.IsNullOrEmpty(spellName)) return fallback;

        string lower = spellName.ToLower();

        if (lower.Contains("blood ball")) return bloodBallClip != null ? bloodBallClip : fallback;
        if (lower.Contains("blood wave")) return bloodWaveClip != null ? bloodWaveClip : fallback;
        if (lower.Contains("sanguine")) return sanguineSpikeClip != null ? sanguineSpikeClip : fallback;

        return fallback;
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
