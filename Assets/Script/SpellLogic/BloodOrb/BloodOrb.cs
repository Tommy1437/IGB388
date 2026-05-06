using UnityEngine;

public class BloodOrb : MonoBehaviour
{
    public int healAmount = 20;
    public int manaRestoreAmount = 20;

    [Header("Highlight")]
    public Renderer orbRenderer;
    public Material normalMaterial;
    public Material highlightMaterial;

    [Header("Movement")]
    public float moveSpeed = 6f;

    private Transform targetHand;
    private bool isMovingToHand = false;

    public void SetHighlight(bool highlighted)
    {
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