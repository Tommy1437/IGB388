using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WandGestureCaster : MonoBehaviour
{
    // =========================
    // REFERENCES (Assigned in Inspector)
    // =========================
    [Header("References")]
    public Transform drawPoint;                 // Tip of the wand (used for drawing and casting position)
    public Transform drawingPlaneReference;     // Reference plane for converting 3D points to 2D space
    public LineRenderer lineRenderer;           // Renders the gesture line
    public SpellCaster spellCaster;             // Handles spell execution
    public SpellDisplayUI spellUI;              // Displays recognized gesture in UI
    public GameObject aimRayObject;             // Visual aiming ray (activated when spell is ready)

    // =========================
    // INPUT SETTINGS (XR Controller)
    // =========================
    [Header("Input")]
    public InputActionProperty drawAction;      // Trigger input (used for drawing gesture)
    public InputActionProperty castAction;      // Grip input (used for casting spell)

    // =========================
    // DRAWING SETTINGS
    // =========================
    [Header("Drawing Settings")]
    public float minPointDistance = 0.01f;      // Minimum distance between points to reduce noise
    public int maxPoints = 200;                 // Maximum number of points allowed in a gesture
    public float clearDelay = 0.5f;             // Delay before clearing the line after drawing

    // =========================
    // INTERNAL STATE VARIABLES
    // =========================
    private List<Vector3> worldPoints = new List<Vector3>(); // Stores drawn points in world space
    private bool isDrawing = false;                          // Whether the user is currently drawing
    private bool castButtonHeld = false;                     // Prevents repeated casting

    private GestureType lastRecognizedGesture = GestureType.None; // Last detected gesture
    private bool hasStoredGesture = false;                        // Whether a valid gesture is stored

    public WandRayAim wandRayAim;
    // =========================
    // ENABLE INPUT
    // =========================
    private void OnEnable()
    {
        if (drawAction.action != null) drawAction.action.Enable();
        if (castAction.action != null) castAction.action.Enable();

        // Disable aiming ray at start to avoid distraction
        if (aimRayObject != null)
            aimRayObject.SetActive(false);
    }

    // =========================
    // DISABLE INPUT
    // =========================
    private void OnDisable()
    {
        if (drawAction.action != null) drawAction.action.Disable();
        if (castAction.action != null) castAction.action.Disable();
    }

    // =========================
    // MAIN UPDATE LOOP
    // =========================
    private void Update()
    {
        HandleDrawing();   // Handle gesture drawing
        HandleCasting();   // Handle spell casting
    }

    // =========================
    // HANDLE DRAWING INPUT
    // =========================
    void HandleDrawing()
    {
        if (drawAction.action == null || drawPoint == null) return;

        float drawValue = drawAction.action.ReadValue<float>();

        // Start drawing when trigger is pressed
        if (drawValue > 0.5f && !isDrawing)
        {
            StartDrawing();
        }
        // Continue drawing while holding trigger
        else if (drawValue > 0.5f && isDrawing)
        {
            UpdateDrawing();
        }
        // Stop drawing when trigger is released
        else if (drawValue <= 0.5f && isDrawing)
        {
            StopDrawingAndRecognize();
        }
    }

    // =========================
    // HANDLE CASTING INPUT
    // =========================
    void HandleCasting()
    {
        if (castAction.action == null || spellCaster == null || drawPoint == null)
            return;

        float castValue = castAction.action.ReadValue<float>();
        bool pressed = castValue > 0.5f;

        if (pressed && !castButtonHeld)
        {
            castButtonHeld = true;

            if (hasStoredGesture && lastRecognizedGesture != GestureType.None)
            {
                if (wandRayAim != null)
                    wandRayAim.SetRayVisible(true);
            }
        }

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

                if (spellUI != null)
                    spellUI.Clear();

                hasStoredGesture = false;
                lastRecognizedGesture = GestureType.None;
            }

            if (wandRayAim != null)
                wandRayAim.SetRayVisible(false);
        }
    }

    // =========================
    // START DRAWING
    // =========================
    void StartDrawing()
    {
        isDrawing = true;

        worldPoints.Clear();
        lineRenderer.positionCount = 0;

        hasStoredGesture = false;
        lastRecognizedGesture = GestureType.None;

        // Clear UI display
        if (spellUI != null)
            spellUI.Clear();

        // Hide aim ray while drawing (improves focus)
        if (aimRayObject != null)
            aimRayObject.SetActive(false);

        if (wandRayAim != null)
            wandRayAim.SetRayVisible(false);

        AddPoint(drawPoint.position);

        Debug.Log("Start Drawing");
    }

    // =========================
    // UPDATE DRAWING
    // =========================
    void UpdateDrawing()
    {
        Vector3 currentPos = drawPoint.position;

        // Add point only if far enough from last point
        if (worldPoints.Count == 0 ||
            Vector3.Distance(worldPoints[worldPoints.Count - 1], currentPos) >= minPointDistance)
        {
            AddPoint(currentPos);
        }
    }

    // =========================
    // STOP DRAWING AND RECOGNIZE GESTURE
    // =========================
    void StopDrawingAndRecognize()
    {
        isDrawing = false;

        // Ignore very short gestures
        if (worldPoints.Count < 5)
        {
            lastRecognizedGesture = GestureType.None;
            hasStoredGesture = false;

            if (spellUI != null)
                spellUI.ShowGesture(GestureType.None);

            if (aimRayObject != null)
                aimRayObject.SetActive(false);

            Invoke(nameof(ClearLine), clearDelay);
            return;
        }

        // Convert to 2D for gesture recognition
        List<Vector2> points2D = ConvertTo2D(worldPoints);

        GestureType gesture = GestureRecognizer.Recognize(points2D);

        lastRecognizedGesture = gesture;
        hasStoredGesture = gesture != GestureType.None;

        // Update UI with recognized gesture
        if (spellUI != null)
            spellUI.ShowGesture(gesture);

        // Only show aim ray when a valid gesture exists
        if (aimRayObject != null)
            //aimRayObject.SetActive(hasStoredGesture);

        Debug.Log("Stored Gesture: " + gesture);

        Invoke(nameof(ClearLine), clearDelay);
    }

    // =========================
    // ADD POINT TO LINE
    // =========================
    void AddPoint(Vector3 point)
    {
        if (worldPoints.Count >= maxPoints) return;

        worldPoints.Add(point);

        lineRenderer.positionCount = worldPoints.Count;
        lineRenderer.SetPosition(worldPoints.Count - 1, point);
    }

    // =========================
    // CLEAR DRAWN LINE
    // =========================
    void ClearLine()
    {
        worldPoints.Clear();
        lineRenderer.positionCount = 0;
    }

    // =========================
    // CONVERT 3D POINTS TO 2D SPACE
    // =========================
    List<Vector2> ConvertTo2D(List<Vector3> points)
    {
        List<Vector2> result = new List<Vector2>();

        foreach (Vector3 worldPoint in points)
        {
            Vector3 local = drawingPlaneReference.InverseTransformPoint(worldPoint);
            result.Add(new Vector2(local.x, local.y));
        }

        return result;
    }
}