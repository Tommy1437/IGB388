using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WandGestureCaster : MonoBehaviour
{
    // =========================
    // REFERENCES
    // =========================
    [Header("References")]
    public Transform drawPoint;                 // The wand tip used for drawing and spell casting
    public Transform drawingPlaneReference;     // Reference plane used to convert 3D points into 2D gesture data
    public LineRenderer lineRenderer;           // Line renderer used to draw the spell symbol
    public SpellCaster spellCaster;             // Script responsible for spawning spells
    public SpellDisplayUI spellUI;              // UI text that shows the recognized spell name
    public WandRayAim wandRayAim;               // Aiming ray shown only when spell is ready to cast

    // =========================
    // INPUT
    // =========================
    [Header("Input")]
    public InputActionProperty drawAction;      // Trigger input used for drawing symbols
    public InputActionProperty castAction;      // Grip input used for casting the stored spell

    // =========================
    // DRAWING SETTINGS
    // =========================
    [Header("Drawing Settings")]
    public float minPointDistance = 0.01f;      // Minimum distance between drawing points
    public int maxPoints = 200;                 // Maximum amount of points stored in one gesture
    public float clearDelay = 0.5f;             // Delay before clearing the drawn line

    // =========================
    // SPELL READY PARTICLE EFFECTS
    // =========================
    [Header("Spell Ready Effect Point")]
    public Transform spellEffectPoint;          // Position where the ready effect appears on the weapon

    [Header("Spell Ready Effect Prefabs")]
    public GameObject bloodBallReadyEffect;     // Circle gesture effect
    public GameObject bloodWaveReadyEffect;     // W gesture effect
    public GameObject sanguineSpikeReadyEffect; // Vertical line gesture effect
    public GameObject bloodSlashesReadyEffect;  // Horizontal line gesture effect
    public GameObject pulsingBloodReadyEffect;  // Upside-down U gesture effect

    // =========================
    // INTERNAL STATE
    // =========================
    private List<Vector3> worldPoints = new List<Vector3>();

    private bool isDrawing = false;             // True while the player is drawing
    private bool castButtonHeld = false;        // Prevents repeated casting while holding the button
    private bool drawingLocked = false;         // Locks drawing after a valid spell is recognized

    private GestureType lastRecognizedGesture = GestureType.None;
    private bool hasStoredGesture = false;

    private GameObject activeReadyEffect;       // Current particle effect attached to the weapon

    // =========================
    // ENABLE INPUT
    // =========================
    private void OnEnable()
    {
        if (drawAction.action != null)
            drawAction.action.Enable();

        if (castAction.action != null)
            castAction.action.Enable();

        // Hide ray when the game starts
        if (wandRayAim != null)
            wandRayAim.SetRayVisible(false);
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

        ClearReadyEffect();
    }

    // =========================
    // MAIN UPDATE LOOP
    // =========================
    private void Update()
    {
        HandleDrawing();
        HandleCasting();
    }

    // =========================
    // HANDLE DRAWING
    // =========================
    private void HandleDrawing()
    {
        // If drawing is locked, the player cannot draw a new symbol
        // until the stored spell has been cast.
        if (drawingLocked)
            return;

        if (drawAction.action == null || drawPoint == null)
            return;

        float drawValue = drawAction.action.ReadValue<float>();

        // Start drawing when trigger is pressed
        if (drawValue > 0.5f && !isDrawing)
        {
            StartDrawing();
        }
        // Continue drawing while trigger is held
        else if (drawValue > 0.5f && isDrawing)
        {
            UpdateDrawing();
        }
        // Stop drawing and recognize when trigger is released
        else if (drawValue <= 0.5f && isDrawing)
        {
            StopDrawingAndRecognize();
        }
    }

    // =========================
    // HANDLE CASTING
    // =========================
    private void HandleCasting()
    {
        if (castAction.action == null || spellCaster == null || drawPoint == null)
            return;

        float castValue = castAction.action.ReadValue<float>();
        bool pressed = castValue > 0.5f;

        // When player presses cast button, show aiming ray if a spell is ready
        if (pressed && !castButtonHeld)
        {
            castButtonHeld = true;

            if (hasStoredGesture && lastRecognizedGesture != GestureType.None)
            {
                if (wandRayAim != null)
                    wandRayAim.SetRayVisible(true);
            }
        }

        // When player releases cast button, cast the stored spell
        if (!pressed && castButtonHeld)
        {
            castButtonHeld = false;

            if (hasStoredGesture && lastRecognizedGesture != GestureType.None)
            {
                spellCaster.CastSpell(
                    lastRecognizedGesture,
                    drawPoint.position,
                    drawPoint.forward
                );

                Debug.Log("Cast Spell: " + lastRecognizedGesture);

                // After casting, clear stored spell and unlock drawing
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

        // Clear UI when starting a new drawing
        if (spellUI != null)
            spellUI.Clear();

        // Hide ray while drawing to keep the screen clean
        if (wandRayAim != null)
            wandRayAim.SetRayVisible(false);

        // Clear old spell-ready effect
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
    // =========================
    private void StopDrawingAndRecognize()
    {
        isDrawing = false;

        // If too few points were drawn, ignore the gesture
        if (worldPoints.Count < 5)
        {
            lastRecognizedGesture = GestureType.None;
            hasStoredGesture = false;
            drawingLocked = false;

            if (spellUI != null)
                spellUI.ShowGesture(GestureType.None);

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

        // If the gesture is valid, lock the drawing system
        // and spawn the correct weapon particle effect.
        if (hasStoredGesture)
        {
            drawingLocked = true;
            SpawnReadyEffect(gesture);
        }
        else
        {
            drawingLocked = false;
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
}