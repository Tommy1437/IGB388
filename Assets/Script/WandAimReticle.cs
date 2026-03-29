using UnityEngine;

public class WandAimReticle : MonoBehaviour
{
    public Transform wandTip;
    public Transform reticleVisual;
    public float maxDistance = 20f;
    public LayerMask hitLayers = ~0;
    public float defaultDistance = 3f;

    void Update()
    {
        if (wandTip == null || reticleVisual == null) return;

        Ray ray = new Ray(wandTip.position, wandTip.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitLayers))
        {
            reticleVisual.position = hit.point;
            reticleVisual.rotation = Quaternion.LookRotation(hit.normal);
        }
        else
        {
            reticleVisual.position = wandTip.position + wandTip.forward * defaultDistance;
            reticleVisual.rotation = Quaternion.LookRotation(-wandTip.forward);
        }
    }
}