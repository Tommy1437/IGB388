using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// Advanced gesture system:
/// Draw ¡ú recognize ¡ú store ¡ú press button to cast.
/// </summary>
public class WandGestureCaster : MonoBehaviour
{
    [Header("References")]
    public Transform drawPoint;
    public Transform drawingPlaneReference;
    public LineRenderer lineRenderer;
    public SpellCaster spellCaster;

    [Header("Input")]
    public InputActionProperty drawAction;
    public InputActionProperty castAction;

    [Header("Drawing Settings")]
    public float minPointDistance = 0.01f;
    public int maxPoints = 200;
    public float clearDelay = 0.5f;

    public SpellDisplayUI spellUI;

    private List<Vector3> worldPoints = new List<Vector3>();
    private bool isDrawing = false;
    private bool castButtonHeld = false;

    private GestureType lastRecognizedGesture = GestureType.None;
    private bool hasStoredGesture = false;

    private void OnEnable()
    {
        if (drawAction.action != null) drawAction.action.Enable();
        if (castAction.action != null) castAction.action.Enable();
    }

    private void OnDisable()
    {
        if (drawAction.action != null) drawAction.action.Disable();
        if (castAction.action != null) castAction.action.Disable();
    }

    private void Update()
    {
        HandleDrawing();
        HandleCasting();
    }
    /// Handle drawing input.
    void HandleDrawing()
    {
        if (drawAction.action == null || drawPoint == null) return;

        float drawValue = drawAction.action.ReadValue<float>();

        if (drawValue > 0.5f && !isDrawing)
        {
            StartDrawing();
        }
        else if (drawValue > 0.5f && isDrawing)
        {
            UpdateDrawing();
        }
        else if (drawValue <= 0.5f && isDrawing)
        {
            StopDrawingAndRecognize();
        }
    }
    /// Handle casting input.
    void HandleCasting()
    {
        if (castAction.action == null || spellCaster == null || drawPoint == null) return;

        float castValue = castAction.action.ReadValue<float>();

        if (castValue > 0.5f && !castButtonHeld)
        {
            castButtonHeld = true;
            // Cast stored gesture
            if (hasStoredGesture && lastRecognizedGesture != GestureType.None)
            {
                spellCaster.CastSpell(
                    lastRecognizedGesture,
                    drawPoint.position,
                    drawPoint.forward
                );

                Debug.Log("Cast Stored Gesture: " + lastRecognizedGesture);

                if (spellUI != null)
                {
                    spellUI.Clear();
                }

                hasStoredGesture = false;
                lastRecognizedGesture = GestureType.None;
            }
        }
        else if (castValue <= 0.5f)
        {
            castButtonHeld = false;
        }
    }

    void StartDrawing()
    {
        isDrawing = true;
        worldPoints.Clear();
        lineRenderer.positionCount = 0;

        AddPoint(drawPoint.position);

        hasStoredGesture = false;
        lastRecognizedGesture = GestureType.None;

        Debug.Log("Start Drawing");
    }

    void UpdateDrawing()
    {
        Vector3 currentPos = drawPoint.position;

        if (worldPoints.Count == 0 || Vector3.Distance(worldPoints[worldPoints.Count - 1], currentPos) >= minPointDistance)
        {
            AddPoint(currentPos);
        }
    }
    /// Recognize and store gesture.
    void StopDrawingAndRecognize()
    {
        isDrawing = false;

        if (worldPoints.Count < 5)
        {
            lastRecognizedGesture = GestureType.None;
            hasStoredGesture = false;
            Invoke(nameof(ClearLine), clearDelay);
            return;
        }

        List<Vector2> points2D = ConvertTo2D(worldPoints);
        GestureType gesture = GestureRecognizer.Recognize(points2D);

        if (spellUI != null)
        {
            spellUI.ShowGesture(gesture);
        }

        lastRecognizedGesture = gesture;
        hasStoredGesture = gesture != GestureType.None;

        Debug.Log("Stored Gesture: " + gesture);

        Invoke(nameof(ClearLine), clearDelay);
    }

    void AddPoint(Vector3 point)
    {
        if (worldPoints.Count >= maxPoints) return;

        worldPoints.Add(point);
        lineRenderer.positionCount = worldPoints.Count;
        lineRenderer.SetPosition(worldPoints.Count - 1, point);
    }

    void ClearLine()
    {
        worldPoints.Clear();
        lineRenderer.positionCount = 0;
    }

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