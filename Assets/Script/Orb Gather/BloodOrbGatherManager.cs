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
        if (gatherPoint == null)
        {
            return;
        }

        BloodOrb[] bloodOrbs = FindObjectsOfType<BloodOrb>();

        foreach (BloodOrb orb in bloodOrbs)
        {
            if (orb == null)
            {
                continue;
            }

            // Ignore orbs already collected by the player
            if (!orb.canBeGathered)
            {
                continue;
            }

            Transform orbTransform = orb.transform;

            float distanceToGatherPoint = Vector3.Distance(
                orbTransform.position,
                gatherPoint.position
            );

            // Only gather nearby orbs
            if (distanceToGatherPoint > detectionRadius)
            {
                continue;
            }

            if (distanceToGatherPoint > stoppingDistance)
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