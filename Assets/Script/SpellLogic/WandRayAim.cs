using UnityEngine;

public class WandRayAim : MonoBehaviour
{
    [Header("References")]
    public Transform rayOrigin;
    public LineRenderer lineRenderer;
    public Transform hitPointVisual;

    [Header("Ray Settings")]
    public float maxDistance = 5f;
    public LayerMask hitLayers = ~0;

    [Header("Visual Settings")]
    public Color rayColor = new Color(1f, 0f, 0f, 0.35f);
    public float rayWidth = 0.01f;

    private bool rayVisible = false;

    void Start()
    {
        SetupLineRenderer();
        SetRayVisible(false);
    }

    void Update()
    {
        if (!rayVisible)
            return;

        UpdateRay();
    }

    void SetupLineRenderer()
    {
        if (lineRenderer == null)
            return;

        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = rayWidth;
        lineRenderer.endWidth = rayWidth;
        lineRenderer.useWorldSpace = true;

        lineRenderer.startColor = rayColor;
        lineRenderer.endColor = rayColor;
    }

    public void SetRayVisible(bool visible)
    {
        rayVisible = visible;

        if (lineRenderer != null)
            lineRenderer.enabled = visible;

        if (hitPointVisual != null)
            hitPointVisual.gameObject.SetActive(visible);
    }

    void UpdateRay()
    {
        if (rayOrigin == null || lineRenderer == null)
            return;

        Vector3 start = rayOrigin.position;
        Vector3 direction = rayOrigin.forward;
        Vector3 end = start + direction * maxDistance;

        if (Physics.Raycast(start, direction, out RaycastHit hit, maxDistance, hitLayers))
        {
            end = hit.point;

            if (hitPointVisual != null)
            {
                hitPointVisual.position = hit.point;
                hitPointVisual.rotation = Quaternion.LookRotation(hit.normal);
            }
        }
        else
        {
            if (hitPointVisual != null)
            {
                hitPointVisual.position = end;
                hitPointVisual.rotation = Quaternion.identity;
            }
        }

        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
    }
}