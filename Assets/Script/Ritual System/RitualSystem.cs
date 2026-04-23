using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// RitualSystem — Tracks blood mana across 5 pentagram segments.
///
/// KEY SETTINGS:
///   manaPerSegment  — how much mana one segment needs to fully glow.
///                     Set this to match your spell mana values.
///                     e.g. manaPerSegment = 20 means one Blood Slash (25 mana) fills
///                     one line fully with 5 mana spilling into the next.
///
///   requireSequentialFill — when true, mana always pours into the lowest
///                           incomplete segment first, with overflow spilling
///                           into the next. One line glows at a time.
/// </summary>
public class RitualSystem : MonoBehaviour
{
    // ─── Inspector ────────────────────────────────────────────────────────────

    [Header("Segments")]
    [Tooltip("Auto-populated by RitualRenderer at Start. Do not assign manually.")]
    public PentagramSegment[] segments = new PentagramSegment[5];

    [Header("Mana Settings")]
    [Tooltip("Mana required to fully charge ONE segment. " +
             "Match this to your spell mana values in SpellCaster. " +
             "Default 20 means one cast of Blood Slash (25 mana) fills one line " +
             "and spills 5 into the next.")]
    public float manaPerSegment = 20f;

    [Tooltip("When TRUE: fills segment 0 fully, then 1, then 2, etc. — " +
             "one line glows at a time with overflow spilling forward. " +
             "This is the setting you want for sequential line-by-line fill.")]
    public bool requireSequentialFill = true;

    [Tooltip("Mana drained per second from the active segment when not casting. 0 = no drain.")]
    public float drainRate = 0f;

    [Header("Completion")]
    [Tooltip("Optional prefab spawned at the ritual center when all 5 segments are full.")]
    public GameObject spellEffectPrefab;

    [Tooltip("Center of the pentagram in world space.")]
    public Transform ritualCenter;

    [Tooltip("Seconds before auto-reset after completion. 0 = never auto-reset.")]
    public float resetDelay = 3f;

    [Header("Events")]
    [Tooltip("Fired when a segment reaches full charge. Int = segment index (0–4).")]
    public UnityEvent<int> onSegmentActivated;

    [Tooltip("Fired when a segment loses full charge (drain only). Int = segment index.")]
    public UnityEvent<int> onSegmentDeactivated;

    [Tooltip("Fired every frame with normalized total mana (0.0–1.0). " +
             "Connect to a UI blood meter.")]
    public UnityEvent<float> onManaChanged;

    [Tooltip("Fired once when all 5 segments are fully charged.")]
    public UnityEvent onRitualComplete;

    [Tooltip("Fired when the ritual resets.")]
    public UnityEvent onRitualReset;

    // ─── Public State ─────────────────────────────────────────────────────────

    public bool RitualComplete { get; private set; }

    /// Combined fill across all 5 segments, normalized 0–1.
    public float TotalManaNormalized
    {
        get
        {
            float total = 0f;
            foreach (var seg in segments)
                if (seg != null) total += seg.FillFraction;
            return total / 5f;
        }
    }

    /// Index of the segment currently being filled (sequential mode).
    /// Returns -1 when all segments are full.
    public int ActiveSegmentIndex
    {
        get
        {
            for (int i = 0; i < segments.Length; i++)
                if (segments[i] != null && !segments[i].IsFullyCharged) return i;
            return -1;
        }
    }

    // ─── Private ──────────────────────────────────────────────────────────────

    private bool _wasComplete;
    private bool[] _prevFullState = new bool[5];

    // ─── Lifecycle ────────────────────────────────────────────────────────────

    private void Update()
    {
        if (RitualComplete) return;

        // Passive drain on the current active segment only
        if (drainRate > 0f)
        {
            int idx = ActiveSegmentIndex;
            if (idx >= 0 && segments[idx] != null)
                segments[idx].AddMana(-drainRate * Time.deltaTime);
        }

        // Detect per-segment state changes and fire events
        for (int i = 0; i < segments.Length; i++)
        {
            if (segments[i] == null) continue;
            bool isFull = segments[i].IsFullyCharged;

            if (isFull && !_prevFullState[i]) onSegmentActivated?.Invoke(i);
            if (!isFull && _prevFullState[i]) onSegmentDeactivated?.Invoke(i);

            _prevFullState[i] = isFull;
        }

        // Fire completion when all segments are full
        if (ActiveSegmentIndex == -1 && !_wasComplete)
        {
            _wasComplete = true;
            RitualComplete = true;
            StartCoroutine(HandleRitualComplete());
        }

        onManaChanged?.Invoke(TotalManaNormalized);
    }

    // ─── Public API ───────────────────────────────────────────────────────────

    /// <summary>
    /// Add blood mana to the ritual.
    ///
    /// Sequential mode (requireSequentialFill = true):
    ///   Mana pours into the current lowest incomplete segment.
    ///   Any overflow after filling it spills into the next segment.
    ///   Result: one line visibly fills and glows before the next begins.
    ///
    /// Free mode (requireSequentialFill = false):
    ///   Mana is split evenly across all incomplete segments simultaneously.
    /// </summary>
    public void AddMana(float amount)
    {
        if (RitualComplete || amount <= 0f) return;

        if (requireSequentialFill)
            AddManaSequential(amount);
        else
            AddManaDistributed(amount);
    }

    /// <summary>
    /// Add mana directly to a specific segment by index.
    /// </summary>
    public void AddManaToSegment(int index, float amount)
    {
        if (RitualComplete) return;
        if (index < 0 || index >= segments.Length) return;
        segments[index]?.AddMana(amount);
    }

    /// <summary>
    /// Reset all segments and allow a new ritual to begin.
    /// </summary>
    public void ResetRitual()
    {
        RitualComplete = false;
        _wasComplete = false;

        for (int i = 0; i < segments.Length; i++)
        {
            segments[i]?.Reset();
            _prevFullState[i] = false;
        }

        onRitualReset?.Invoke();
    }

    // ─── Private ──────────────────────────────────────────────────────────────

    /// Pour mana into segments in order, spilling overflow into the next.
    private void AddManaSequential(float amount)
    {
        float remaining = amount;

        for (int i = 0; i < segments.Length && remaining > 0f; i++)
        {
            if (segments[i] == null || segments[i].IsFullyCharged) continue;

            float space = segments[i].MaxMana - segments[i].CurrentMana;

            if (remaining >= space)
            {
                // Fill this segment to the brim, carry leftover forward
                segments[i].AddMana(space);
                remaining -= space;
            }
            else
            {
                // Partial fill — mana is used up here
                segments[i].AddMana(remaining);
                remaining = 0f;
            }
        }
    }

    /// Split mana evenly across all currently incomplete segments.
    private void AddManaDistributed(float amount)
    {
        int incomplete = 0;
        foreach (var seg in segments)
            if (seg != null && !seg.IsFullyCharged) incomplete++;

        if (incomplete == 0) return;
        float share = amount / incomplete;

        foreach (var seg in segments)
            if (seg != null && !seg.IsFullyCharged)
                seg.AddMana(share);
    }

    private IEnumerator HandleRitualComplete()
    {
        onRitualComplete?.Invoke();

        if (spellEffectPrefab != null && ritualCenter != null)
            Instantiate(spellEffectPrefab, ritualCenter.position, Quaternion.identity);

        if (resetDelay > 0f)
        {
            yield return new WaitForSeconds(resetDelay);
            ResetRitual();
        }
    }
}