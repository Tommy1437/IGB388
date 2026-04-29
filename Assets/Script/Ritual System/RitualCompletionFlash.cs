using System.Collections;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.Rendering;

/// <summary>
/// RitualCompletionFlash — Full-screen red flash visible in both VR eyes
/// plus haptic feedback on both controllers when the ritual completes.
///
/// The previous version parented a quad to Camera.main which only covers
/// one eye in VR. This version uses GL drawing via OnRenderImage called
/// on the camera, which renders into the compositor before eye separation,
/// so both eyes see the effect correctly.
///
/// Setup:
///   1. Add this script to your VR Camera GameObject directly
///      (not a separate GameObject — it must be on the camera itself).
///   2. In RitualSystem > On Ritual Complete, call TriggerFlash().
///   Set to Editor and Runtime.
/// </summary>
[RequireComponent(typeof(Camera))]
public class RitualCompletionFlash : MonoBehaviour
{
    [Header("Flash Settings")]
    public Color flashColor = new Color(0.6f, 0f, 0f, 1f);
    public float fadeDuration = 1.5f;
    public int pulseCount = 2;

    [Header("Haptic Settings")]
    [Range(0f, 1f)]
    public float hapticAmplitude = 0.8f;
    public float hapticDuration = 0.3f;
    public int hapticPulses = 3;
    public float hapticInterval = 0.2f;

    private float _currentAlpha = 0f;
    private Material _blitMat;
    private Coroutine _flashRoutine;

    private void Awake()
    {
        // Sprites/Default works in all pipelines and is transparent by default
        _blitMat = new Material(Shader.Find("Sprites/Default"));
        _blitMat.color = Color.clear;
    }

    // Called from RitualSystem > On Ritual Complete
    public void TriggerFlash()
    {
        if (_flashRoutine != null) StopCoroutine(_flashRoutine);
        _flashRoutine = StartCoroutine(Flash());
        StartCoroutine(HapticSequence());
    }

    // OnRenderImage fires per eye in VR, so both eyes get the overlay
    private void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (_currentAlpha <= 0f)
        {
            Graphics.Blit(src, dest);
            return;
        }

        _blitMat.color = new Color(flashColor.r, flashColor.g, flashColor.b, _currentAlpha);
        Graphics.Blit(src, dest, _blitMat);
    }

    private IEnumerator Flash()
    {
        // Quick fade in
        float elapsed = 0f;
        float fadeInTime = 0.1f;
        while (elapsed < fadeInTime)
        {
            elapsed += Time.deltaTime;
            _currentAlpha = Mathf.Lerp(0f, flashColor.a, elapsed / fadeInTime);
            yield return null;
        }

        // Pulse and fade out
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            float fade = 1f - t;
            float pulse = Mathf.Abs(Mathf.Sin(t * pulseCount * Mathf.PI));
            _currentAlpha = flashColor.a * fade * pulse;
            yield return null;
        }

        _currentAlpha = 0f;
        _flashRoutine = null;
    }

    // ── Haptics ───────────────────────────────────────────────────────────────

    private IEnumerator HapticSequence()
    {
        for (int i = 0; i < hapticPulses; i++)
        {
            TryHaptic(XRNode.LeftHand);
            TryHaptic(XRNode.RightHand);
            yield return new WaitForSeconds(hapticDuration + hapticInterval);
        }
    }

    private void TryHaptic(XRNode node)
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(node);
        if (!device.isValid)
        {
            Debug.LogWarning($"[RitualCompletionFlash] {node} controller not found.");
            return;
        }
        device.SendHapticImpulse(0, hapticAmplitude, hapticDuration);
    }

    private void OnDestroy()
    {
        if (_blitMat != null) Destroy(_blitMat);
    }
}
