using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class PentagramSegment : MonoBehaviour
{
    // ─── Inspector ────────────────────────────────────────────────────────────

    [Header("Visuals")]
    [Tooltip("Base (empty) color of the line.")]
    public Color emptyColor = new Color(0.1f, 0f, 0f, 0.4f);

    [Tooltip("Fully charged blood glow color.")]
    public Color fullColor = new Color(0.8f, 0f, 0f, 1f);

    [Tooltip("Width of the line when empty.")]
    public float emptyWidth = 0.05f;

    [Tooltip("Width of the line when fully charged.")]
    public float fullWidth = 0.1f;

    [Tooltip("Emission intensity multiplier at full charge (HDR color boost).")]
    public float maxEmissionIntensity = 3f;

    [Tooltip("How smoothly the glow transitions. Higher = snappier.")]
    public float lerpSpeed = 4f;

    [Header("Pulse Effect")]
    [Tooltip("When fully charged, the segment pulses. This is the pulse speed.")]
    public float pulseSpeed = 2f;

    [Tooltip("How much width fluctuates during pulse (fraction of fullWidth).")]
    public float pulseAmount = 0.2f;

    // ─── Public State ─────────────────────────────────────────────────────────

    public float CurrentMana { get; private set; }
    public float MaxMana { get; private set; }
    public float FillFraction => MaxMana > 0f ? Mathf.Clamp01(CurrentMana / MaxMana) : 0f;
    public bool IsFullyCharged => FillFraction >= 0.999f;
    public bool WasFullyCharged { get; private set; }
    public int SegmentIndex { get; private set; }

    // ─── Private ──────────────────────────────────────────────────────────────

    private LineRenderer _line;
    private Material _ownMaterial; // each segment owns its own instance — never shared
    private float _visualFill;
    private float _pulseTimer;
    private bool _initialized;

    // ─── Lifecycle ────────────────────────────────────────────────────────────

    private void Awake()
    {
        // Only cache the LineRenderer reference here.
        // Full setup runs in Initialize() so the material is created
        // AFTER the component exists, preventing shared-instance bleed.
        _line = GetComponent<LineRenderer>();
        _line.positionCount = 2;
        _line.useWorldSpace = true;
        _line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        _line.receiveShadows = false;
    }

    private void Update()
    {
        if (!_initialized) return;

        WasFullyCharged = IsFullyCharged;

        _visualFill = Mathf.Lerp(_visualFill, FillFraction, Time.deltaTime * lerpSpeed);

        if (IsFullyCharged)
        {
            _pulseTimer += Time.deltaTime * pulseSpeed;
            float pulse = 1f + Mathf.Sin(_pulseTimer) * pulseAmount;
            ApplyVisual(1f, pulse);
        }
        else
        {
            _pulseTimer = 0f;
            ApplyVisual(_visualFill, 1f);
        }
    }

    // ─── Public API ───────────────────────────────────────────────────────────

    public void Initialize(int index, float maxMana)
    {
        SegmentIndex = index;
        MaxMana = maxMana;
        CurrentMana = 0f;
        _visualFill = 0f;
        _pulseTimer = 0f;

        // Safety: grab LineRenderer here too in case Awake hasn't fired yet
        // (can happen when AddComponent and Initialize are called same frame)
        if (_line == null)
        {
            _line = GetComponent<LineRenderer>();
            _line.positionCount = 2;
            _line.useWorldSpace = true;
            _line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _line.receiveShadows = false;
        }

        // Instantiate a brand-new material for this segment specifically.
        // This is the critical fix — without new Material(...) every segment
        // references the same asset and all glow together.
        _ownMaterial = CreateBloodMaterial();
        _line.material = _ownMaterial;
        _line.startWidth = emptyWidth;
        _line.endWidth = emptyWidth;

        ApplyVisual(0f);
        _initialized = true;
    }

    public void AddMana(float amount)
    {
        CurrentMana = Mathf.Clamp(CurrentMana + amount, 0f, MaxMana);
    }

    public void Reset()
    {
        CurrentMana = 0f;
        _visualFill = 0f;
        _pulseTimer = 0f;
        WasFullyCharged = false;
        ApplyVisual(0f);
    }

    /// <summary>
    /// Set the world-space start and end points of this segment's LineRenderer.
    /// </summary>
    public void SetPoints(Vector3 start, Vector3 end)
    {
        if (_line == null) _line = GetComponent<LineRenderer>();
        _line.SetPosition(0, start);
        _line.SetPosition(1, end);
    }

    // ─── Private ──────────────────────────────────────────────────────────────

    private void ApplyVisual(float t, float pulseMult = 1f)
    {
        if (_line == null) return;

        // Interpolate color
        Color c = Color.Lerp(emptyColor, fullColor, t);

        // Apply HDR emission boost
        float emissionBoost = Mathf.Pow(t, 1.5f) * maxEmissionIntensity;
        Color emissive = c * Mathf.Pow(2f, emissionBoost);
        _line.startColor = emissive;
        _line.endColor = emissive;

        // Update material color directly too (for non-HDR pipelines)
        _line.material.SetColor("_EmissionColor", emissive);
        _line.material.SetColor("_Color", c);

        // Width
        float w = Mathf.Lerp(emptyWidth, fullWidth, t) * pulseMult;
        _line.startWidth = w;
        _line.endWidth = w;
    }

    private Material CreateBloodMaterial()
    {
        // Works in URP, HDRP, and Built-in.
        // In URP: swap shader name to "Universal Render Pipeline/Particles/Unlit"
        // In HDRP: swap to "HDRP/Unlit"
        Shader shader = Shader.Find("Particles/Standard Unlit")
                     ?? Shader.Find("Universal Render Pipeline/Particles/Unlit")
                     ?? Shader.Find("Unlit/Color");

        Material mat = new Material(shader);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_Color", emptyColor);
        mat.SetColor("_EmissionColor", Color.black);
        mat.renderQueue = 3000; // transparent queue for glow layering
        return mat;
    }
}