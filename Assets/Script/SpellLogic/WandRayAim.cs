using UnityEngine;
/// <summary>
/// Draws a laser ray from wand using LineRenderer.
/// </summary>
public class WandRayAim : MonoBehaviour
{
    public Transform wandTip;
    public LineRenderer lineRenderer;

    public float maxDistance = 10f;
    public LayerMask hitLayers = ~0;

    void Update()
    {
        if (wandTip == null || lineRenderer == null) return;

        Vector3 start = wandTip.position;
        Vector3 direction = wandTip.forward;
        // Start point
        lineRenderer.SetPosition(0, start);

        if (Physics.Raycast(start, direction, out RaycastHit hit, maxDistance, hitLayers))
        {
            lineRenderer.SetPosition(1, hit.point);
        }
        else
        {
            lineRenderer.SetPosition(1, start + direction * maxDistance);
        }
    }
}