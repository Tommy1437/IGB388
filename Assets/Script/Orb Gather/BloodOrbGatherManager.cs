using UnityEngine;

public class BloodOrbGatherManager : MonoBehaviour
{
    [Header("Gather Settings")]
    public Transform gatherPoint;

    public float gatherSpeed = 3f;
    public float stoppingDistance = 0.2f;

    [Header("Orb Detection")]
    public float detectionRadius = 100f;

    void Update()
    {
        // Find every BloodOrb currently in the scene
        BloodOrb[] bloodOrbs = FindObjectsOfType<BloodOrb>();

        foreach (BloodOrb orb in bloodOrbs)
        {
            if (orb == null)
                continue;

            Transform orbTransform = orb.transform;

            float distance = Vector3.Distance(
                orbTransform.position,
                gatherPoint.position
            );

            // Stop moving once close enough
            if (distance > stoppingDistance)
            {
                orbTransform.position = Vector3.MoveTowards(
                    orbTransform.position,
                    gatherPoint.position,
                    gatherSpeed * Time.deltaTime
                );
            }
        }
    }
}