using UnityEngine;

public class BloodOrb : MonoBehaviour
{
    public int healAmount = 20;

    [Header("Highlight")]
    public Renderer orbRenderer;
    public Material normalMaterial;
    public Material highlightMaterial;

    [Header("Movement")]
    public float moveSpeed = 6f;

    [HideInInspector] public bool isSelected = false;
    [HideInInspector] public bool isMovingToHand = false;

    private Transform targetHand;

    public void SetHighlight(bool highlighted)
    {
        isSelected = highlighted;

        if (orbRenderer != null && normalMaterial != null && highlightMaterial != null)
        {
            orbRenderer.material = highlighted ? highlightMaterial : normalMaterial;
        }
    }

    public void MoveToHand(Transform handTarget)
    {
        targetHand = handTarget;
        isMovingToHand = true;
    }

    void Update()
    {
        if (isMovingToHand && targetHand != null)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetHand.position,
                moveSpeed * Time.deltaTime
            );
        }
    }
}