using UnityEngine;
using UnityEngine.InputSystem;

public class LeftHandOrbCollector : MonoBehaviour
{
    [Header("References")]
    public Transform leftHandAimPoint;
    public Transform leftHandHoldPoint;
    public Transform mouthPoint;
    public Collider mouthTrigger;
    public PlayerHealth playerHealth;
    public InputActionProperty collectAction;

    [Header("Detection")]
    public float maxSelectDistance = 8f;
    public LayerMask orbLayerMask = ~0;

   

    [Header("UI")]
    public GameObject healTextPrefab;

    private BloodOrb currentTargetOrb;
    private BloodOrb heldOrb;
    private bool collectPressedLastFrame = false;

    public BloodMana bloodMana;

    void OnEnable()
    {
        if (collectAction.action != null)
            collectAction.action.Enable();
    }

    void OnDisable()
    {
        if (collectAction.action != null)
            collectAction.action.Disable();
    }

    void Update()
    {
        UpdateSelection();
        HandleCollectInput();
        HandleConsume();
    }

    void UpdateSelection()
    {
        if (heldOrb != null)
        {
            ClearCurrentTarget();
            return;
        }

        Ray ray = new Ray(leftHandAimPoint.position, leftHandAimPoint.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxSelectDistance, orbLayerMask))
        {
            BloodOrb orb = hit.collider.GetComponent<BloodOrb>();

            if (orb != null)
            {
                if (currentTargetOrb != orb)
                {
                    ClearCurrentTarget();
                    currentTargetOrb = orb;
                    currentTargetOrb.SetHighlight(true);
                }
                return;
            }
        }

        ClearCurrentTarget();
    }

    void HandleCollectInput()
    {
        if (collectAction.action == null) return;

        float value = collectAction.action.ReadValue<float>();
        bool pressed = value > 0.5f;

        if (pressed && !collectPressedLastFrame)
        {
            if (currentTargetOrb != null && heldOrb == null)
            {
                heldOrb = currentTargetOrb;
                heldOrb.SetHighlight(false);
                heldOrb.MoveToHand(leftHandHoldPoint);
                currentTargetOrb = null;
            }
        }

        collectPressedLastFrame = pressed;
    }

    void HandleConsume()
    {
        if (heldOrb == null || mouthTrigger == null) return;

        Collider orbCollider = heldOrb.GetComponent<Collider>();
        if (orbCollider == null) return;

        Vector3 closestPoint = mouthTrigger.ClosestPoint(heldOrb.transform.position);

        float distance = Vector3.Distance(heldOrb.transform.position, closestPoint);

        if (distance <= 0.01f)
        {
            int healAmount = heldOrb.healAmount;

            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);
            }

            if (bloodMana != null)
            {
                bloodMana.RestoreMana(heldOrb.manaRestoreAmount);
            }

            Destroy(heldOrb.gameObject);
            heldOrb = null;
        }

        
    }

    void ClearCurrentTarget()
    {
        if (currentTargetOrb != null)
        {
            currentTargetOrb.SetHighlight(false);
            currentTargetOrb = null;
        }
    }
}