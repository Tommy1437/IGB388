using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Interaction.Toolkit.AR;

public class VRGestureDrawer : MonoBehaviour
{
    [Header("References")]
    public Transform controllerTransform;
    public Transform drawingPlaneReference;
    public LineRenderer lineRenderer;
    public SpellCaster spellCaster;

    [Header("Input")]
    public InputActionProperty drawAction; // ∞Û∂®”“ ÷ trigger ªÚ grip

    [Header("Drawing Settings")]
    public float minPointDistance = 0.01f;
    public int maxPoints = 200;

    private List<Vector3> worldPoints = new List<Vector3>();
    private bool isDrawing = false;

    private void OnEnable()
    {
        drawAction.action.Enable();
    }

    private void OnDisable()
    {
        drawAction.action.Disable();
    }

    private void Update()
    {
        float inputValue = drawAction.action.ReadValue<float>();

        if (inputValue > 0.5f && !isDrawing)
        {
            StartDrawing();
        }
        else if (inputValue > 0.5f && isDrawing)
        {
            UpdateDrawing();
        }
        else if (inputValue <= 0.5f && isDrawing)
        {
            StopDrawing();
        }
    }

    void StartDrawing()
    {
        isDrawing = true;
        worldPoints.Clear();
        lineRenderer.positionCount = 0;

        AddPoint(controllerTransform.position);
    }

    void UpdateDrawing()
    {
        Vector3 currentPos = controllerTransform.position;

        if (worldPoints.Count == 0 || Vector3.Distance(worldPoints[worldPoints.Count - 1], currentPos) >= minPointDistance)
        {
            AddPoint(currentPos);
        }
    }

    void StopDrawing()
    {
        isDrawing = false;

        if (worldPoints.Count < 5)
        {
            ClearLine();
            return;
        }

        List<Vector2> points2D = ConvertTo2D(worldPoints);
        GestureType gesture = GestureRecognizer.Recognize(points2D);

        Debug.Log("Detected Gesture: " + gesture);

        if (spellCaster != null)
        {
            spellCaster.CastSpell(gesture, controllerTransform.position, controllerTransform.forward);
        }

        Invoke(nameof(ClearLine), 0.5f);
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