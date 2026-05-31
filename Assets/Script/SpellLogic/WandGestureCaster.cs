using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WandGestureCaster : MonoBehaviour
{
    // =========================
    // REFERENCES
    // =========================
    [Header("References")]
    public Transform drawPoint;
    public Transform drawingPlaneReference;
    public LineRenderer lineRenderer;
    public SpellCaster spellCaster;
    public SpellDisplayUI spellUI;
    public WandRayAim wandRayAim;

    // =========================
    // INPUT
    // =========================
    [Header("Input")]
    public InputActionProperty drawAction;
    public InputActionProperty castAction;

    // =========================
    // DRAWING SETTINGS
    // =========================
    [Header("Drawing Settings")]
    public float minPointDistance = 0.01f;
    public int maxPoints = 200;
    public float clearDelay = 0.5f;

    // =========================
    // AUDIO SETTINGS
    // =========================
    [Header("Gesture Audio")]
    public AudioSource audioSource;                 // AudioSource used to play gesture sounds
    public AudioClip gestureSuccessSound;           // Played when a valid gesture is recognized
    public AudioClip gestureFailSound;              // Played when the gesture is invalid
    public float gestureSuccessVolume = 1f;
    public float gestureFailVolume = 0.7f;

    // =========================
    // SPELL READY PARTICLE EFFECTS
    // =========================
    [Header("Spell Ready Effect Point")]
    public Transform spellEffectPoint;

    [Header("Spell Ready Effect Prefabs")]
    public GameObject bloodBallReadyEffect;
    public GameObject bloodWaveReadyEffect;
    public GameObject sanguineSpikeReadyEffect;
    public GameObject bloodSlashesReadyEffect;
    public GameObject pulsingBloodReadyEffect;

    // =========================
    // INTERNAL STATE
    // =========================
    private List<Vector3> worldPoints = new List<Vector3>();

    private bool isDrawing = false;
    private bool castButtonHeld = false;
    private bool drawingLocked = false;

    private GestureType lastRecognizedGesture = GestureType.None;
    private bool hasStoredGesture = false;

    private GameObject activeReadyEffect;

    // =========================
    // BASIC ATTACK INTEGRATION
    // BasicAttack reads these to know whether grip is owned by the spell system.
    //
    // IsDrawing         ¡ª true while trigger is held and gesture is being drawn
    // HasStoredGesture ¡ª true after a valid gesture is recognised, until cast or cleared
    // DrawingLocked    ¡ª true after a valid gesture locks the draw system until cast
    // JustCastSpell    ¡ª true for one frame when a spell is fired on grip release,
    //                    preventing BasicAttack from firing on that same release
    // =========================
    public bool IsDrawing => isDrawing;
    public bool HasStoredGesture => hasStoredGesture;
    public bool DrawingLocked => drawingLocked;
    public bool JustCastSpell { get; private set; }

    // =========================
    // ENABLE INPUT
    // =========================
    private void OnEnable()
    {
        if (drawAction.action != null)
            drawAction.action.Enable();

        if (castAction.action != null)
            castAction.action.Enable();

        if (wandRayAim != null)
            wandRayAim.SetRayVisible(false);

        if (audioSource != null && SFXManager.Instance != null)
            SFXManager.Instance.RegisterSFXSource(audioSource);
    }

    // =========================
    // DISABLE INPUT
    // =========================
    private void OnDisable()
    {
        if (drawAction.action != null)
            drawAction.action.Disable();

        if (castAction.action != null)
            castAction.action.Disable();

        if (wandRayAim != null)
            wandRayAim.SetRayVisible(false);

        if (audioSource != null && SFXManager.Instance != null)
            SFXManager.Instance.UnregisterSFXSource(audioSource);

        ClearReadyEffect();
    }

    // =========================
    // MAIN UPDATE LOOP
    // =========================
    private void Update()
    {
        // Clear the one-frame flag at the start of each frame.
        JustCastSpell = false;

        HandleDrawing();
        HandleCasting();
    }

    // =========================
    // HANDLE DRAWING
    // =========================
    private void HandleDrawing()
    {
        // If a valid spell is already stored, do not allow drawing again
        // until the stored spell has been cast.
        if (drawingLocked)
            return;

        if (drawAction.action == null || drawPoint == null)
            return;

        float drawValue = drawAction.action.ReadValue<float>();

        if (drawValue > 0.5f && !isDrawing)
            StartDrawing();
        else if (drawValue > 0.5f && isDrawing)
            UpdateDrawing();
        else if (drawValue <= 0.5f && isDrawing)
            StopDrawingAndRecognize();
    }

    // =========================
    // HANDLE CASTING
    // Spell fires on grip RELEASE, not press.
    // BasicAttack also fires on grip release ¡ª JustCastSpell blocks it
    // on the same frame a spell is cast.
    // =========================
    private void HandleCasting()
    {
        if (castAction.action == null || spellCaster == null || drawPoint == null)
            return;

        float castValue = castAction.action.ReadValue<float>();
        bool pressed = castValue > 0.5f;

        // Grip pressed ¡ª show aiming ray if a spell is ready.
        if (pressed && !castButtonHeld)
        {
            castButtonHeld = true;

            if (hasStoredGesture && lastRecognizedGesture != GestureType.None)
            {
                if (wandRayAim != null)
                    wandRayAim.SetRayVisible(true);
            }
        }

        // Grip released ¡ª cast the stored spell.
        if (!pressed && castButtonHeld)
        {
            castButtonHeld = false;

            if (hasStoredGesture && lastRecognizedGesture != GestureType.None)
            {
                if (SFXManager.Instance == null)
                    Debug.Log("No SFXManager found");

                if (SFXManager.Instance != null)
                    SFXManager.Instance.Play(SFXManager.Instance.spellCastClip);

                spellCaster.CastSpell(
                    lastRecognizedGesture,
                    drawPoint.position,
                    drawPoint.forward
                );

                // Set for one frame so BasicAttack knows this grip release
                // was used for a spell and should not also fire a projectile.
                JustCastSpell = true;

                Debug.Log("Cast Spell: " + lastRecognizedGesture);

                ClearStoredSpell();
            }

            if (wandRayAim != null)
                wandRayAim.SetRayVisible(false);
        }
    }

    // =========================
    // START DRAWING
    // =========================
    private void StartDrawing()
    {
        isDrawing = true;
        worldPoints.Clear();

        if (lineRenderer != null)
            lineRenderer.positionCount = 0;

        hasStoredGesture = false;
        lastRecognizedGesture = GestureType.None;

        if (spellUI != null)
            spellUI.Clear();

        if (wandRayAim != null)
            wandRayAim.SetRayVisible(false);

        ClearReadyEffect();

        AddPoint(drawPoint.position);

        Debug.Log("Start Drawing");
    }

    // =========================
    // UPDATE DRAWING
    // =========================
    private void UpdateDrawing()
    {
        Vector3 currentPos = drawPoint.position;

        if (worldPoints.Count == 0 ||
            Vector3.Distance(worldPoints[worldPoints.Count - 1], currentPos) >= minPointDistance)
        {
            AddPoint(currentPos);
        }
    }

    // =========================
    // STOP DRAWING AND RECOGNIZE
    // This is where the "finished drawing" sound is played.
    // =========================
    private void StopDrawingAndRecognize()
    {
        isDrawing = false;

        // If too few points were drawn, treat it as an invalid gesture.
        if (worldPoints.Count < 5)
        {
            lastRecognizedGesture = GestureType.None;
            hasStoredGesture = false;
            drawingLocked = false;

            if (spellUI != null)
                spellUI.ShowGesture(GestureType.None);

            PlayGestureFailSound();

            Invoke(nameof(ClearLine), clearDelay);
            return;
        }

        List<Vector2> points2D = ConvertTo2D(worldPoints);
        GestureType gesture = GestureRecognizer.Recognize(points2D);

        lastRecognizedGesture = gesture;
        hasStoredGesture = gesture != GestureType.None;

        if (spellUI != null)
            spellUI.ShowGesture(gesture);

        Debug.Log("Recognized Gesture: " + gesture);

        if (hasStoredGesture)
        {
            // Valid gesture:
            // Lock drawing, play success sound, and spawn the matching ready effect.
            drawingLocked = true;

            PlayGestureSuccessSound();

            SpawnReadyEffect(gesture);
        }
        else
        {
            // Invalid gesture:
            // Do not lock drawing. Player can draw again.
            drawingLocked = false;

            PlayGestureFailSound();

            ClearReadyEffect();
        }

        Invoke(nameof(ClearLine), clearDelay);
    }

    // =========================
    // ADD POINT TO LINE
    // =========================
    private void AddPoint(Vector3 point)
    {
        if (lineRenderer == null)
            return;

        if (worldPoints.Count >= maxPoints)
            return;

        worldPoints.Add(point);

        lineRenderer.positionCount = worldPoints.Count;
        lineRenderer.SetPosition(worldPoints.Count - 1, point);
    }

    // =========================
    // CLEAR DRAWN LINE
    // =========================
    private void ClearLine()
    {
        worldPoints.Clear();

        if (lineRenderer != null)
            lineRenderer.positionCount = 0;
    }

    // =========================
    // CONVERT 3D POINTS TO 2D
    // =========================
    private List<Vector2> ConvertTo2D(List<Vector3> points)
    {
        List<Vector2> result = new List<Vector2>();

        if (drawingPlaneReference == null)
            return result;

        foreach (Vector3 worldPoint in points)
        {
            Vector3 local = drawingPlaneReference.InverseTransformPoint(worldPoint);
            result.Add(new Vector2(local.x, local.y));
        }

        return result;
    }

    // =========================
    // SPAWN READY PARTICLE EFFECT
    // =========================
    private void SpawnReadyEffect(GestureType gesture)
    {
        ClearReadyEffect();

        GameObject prefab = GetReadyEffectPrefab(gesture);

        if (prefab == null)
            return;

        Transform spawnPoint = spellEffectPoint != null ? spellEffectPoint : drawPoint;

        if (spawnPoint == null)
            return;

        activeReadyEffect = Instantiate(
            prefab,
            spawnPoint.position,
            spawnPoint.rotation,
            spawnPoint
        );

        Debug.Log("Spawn Ready Effect: " + gesture);
    }

    // =========================
    // GET EFFECT PREFAB BY GESTURE
    // =========================
    private GameObject GetReadyEffectPrefab(GestureType gesture)
    {
        switch (gesture)
        {
            case GestureType.Circle:
                return bloodBallReadyEffect;

            case GestureType.WShape:
                return bloodWaveReadyEffect;

            case GestureType.VerticalLine:
                return sanguineSpikeReadyEffect;

            case GestureType.HorizontalLine:
                return bloodSlashesReadyEffect;

            case GestureType.UpsideDownU:
                return pulsingBloodReadyEffect;

            default:
                return null;
        }
    }

    // =========================
    // CLEAR READY EFFECT
    // =========================
    private void ClearReadyEffect()
    {
        if (activeReadyEffect != null)
        {
            Destroy(activeReadyEffect);
            activeReadyEffect = null;
        }
    }

    // =========================
    // CLEAR STORED SPELL
    // =========================
    private void ClearStoredSpell()
    {
        hasStoredGesture = false;
        lastRecognizedGesture = GestureType.None;
        drawingLocked = false;

        ClearReadyEffect();

        if (spellUI != null)
            spellUI.Clear();
    }

    // =========================
    // GESTURE AUDIO
    // =========================
    private void PlayGestureSuccessSound()
    {
        if (gestureSuccessSound == null)
            return;

        if (audioSource != null)
        {
            audioSource.PlayOneShot(gestureSuccessSound, gestureSuccessVolume);
        }
        else
        {
            AudioSource.PlayClipAtPoint(
                gestureSuccessSound,
                drawPoint != null ? drawPoint.position : transform.position,
                gestureSuccessVolume
            );
        }
    }

    private void PlayGestureFailSound()
    {
        if (gestureFailSound == null)
            return;

        if (audioSource != null)
        {
            audioSource.PlayOneShot(gestureFailSound, gestureFailVolume);
        }
        else
        {
            AudioSource.PlayClipAtPoint(
                gestureFailSound,
                drawPoint != null ? drawPoint.position : transform.position,
                gestureFailVolume
            );
        }
    }
}