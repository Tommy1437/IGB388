using UnityEngine;
using UnityEngine.InputSystem;

public class LeftHandOrbCollector : MonoBehaviour
{
    [Header("References")]
    public Transform leftHandAimPoint;      // The point used to aim at Blood Orbs
    public Transform leftHandHoldPoint;     // The point where the Blood Orb moves after being collected
    public Transform mouthPoint;            // The player's mouth position
    public Collider mouthTrigger;           // Trigger area used to detect when the orb reaches the mouth
    public PlayerBloodHealth playerHealth;  // Player health system
    public BloodMana bloodMana;             // Player blood mana system
    public InputActionProperty collectAction; // Left hand trigger input

    [Header("Detection")]
    public float maxSelectDistance = 8f;    // Maximum distance for detecting Blood Orbs
    public LayerMask orbLayerMask = ~0;     // Layers that can be detected by the raycast

    [Header("Consume Settings")]
    public float consumeDistance = 0.05f;   // Distance required to consume the orb near the mouth

    [Header("UI")]
    public GameObject healTextPrefab;       // Floating text prefab used to show healing feedback
    public Transform healTextPoint;         // Custom position where the floating heal text will appear

    public WandRayAim leftHandRayAim;

    private BloodOrb currentTargetOrb;      // The Blood Orb currently selected by the left hand ray
    private BloodOrb heldOrb;               // The Blood Orb currently moving to or held by the left hand
    private bool collectPressedLastFrame = false; // Prevents repeated input while holding the trigger

    void OnEnable()
    {
        // Enable the input action when this script becomes active
        if (collectAction.action != null)
        {
            collectAction.action.Enable();
        }
    }

    void OnDisable()
    {
        // Disable the input action when this script becomes inactive
        if (collectAction.action != null)
        {
            collectAction.action.Disable();
        }
    }

    void Update()
    {
        UpdateLeftHandRay();
        UpdateSelection();
        HandleCollectInput();
        HandleConsume();
    }

    void UpdateLeftHandRay()
    {
        if (leftHandRayAim == null || collectAction.action == null)
            return;

        bool isPressed = collectAction.action.ReadValue<float>() > 0.5f;
        leftHandRayAim.SetRayVisible(isPressed);
    }

    void UpdateSelection()
    {
        // If the player is already holding an orb, do not select another one
        if (heldOrb != null)
        {
            ClearCurrentTarget();
            return;
        }

        // Stop if the aim point is not assigned
        if (leftHandAimPoint == null)
        {
            return;
        }

        // Cast a ray from the left hand aim point forward
        Ray ray = new Ray(leftHandAimPoint.position, leftHandAimPoint.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxSelectDistance, orbLayerMask))
        {
            BloodOrb orb = hit.collider.GetComponent<BloodOrb>();

            // If the ray hits a Blood Orb, highlight it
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

        // If no Blood Orb is detected, clear selection
        ClearCurrentTarget();
    }

    void HandleCollectInput()
    {
        // Stop if the input action is not assigned
        if (collectAction.action == null)
        {
            return;
        }

        float value = collectAction.action.ReadValue<float>();
        bool pressed = value > 0.5f;

        // Trigger collection only once when the button is pressed
        if (pressed && !collectPressedLastFrame)
        {
            if (currentTargetOrb != null && heldOrb == null)
            {
                heldOrb = currentTargetOrb;

                // Remove highlight after collecting
                heldOrb.SetHighlight(false);

                // Move the orb to the left hand hold point
                heldOrb.MoveToHand(leftHandHoldPoint);

                currentTargetOrb = null;
            }
        }

        collectPressedLastFrame = pressed;
    }

    void HandleConsume()
    {
        // Stop if there is no held orb or no mouth trigger
        if (heldOrb == null || mouthTrigger == null)
        {
            return;
        }

        // Check if the held orb is close enough to the mouth trigger
        Vector3 closestPoint = mouthTrigger.ClosestPoint(heldOrb.transform.position);
        float distance = Vector3.Distance(heldOrb.transform.position, closestPoint);

        if (distance <= consumeDistance)
        {
            int healAmount = heldOrb.healAmount;

            // Restore player health
            if (playerHealth != null)
            {
                playerHealth.healHealth(healAmount);
            }

            // Restore blood mana
            if (bloodMana != null)
            {
                bloodMana.RestoreMana(heldOrb.manaRestoreAmount);
            }

            // Spawn floating heal text at the custom display point
            if (healTextPrefab != null && healTextPoint != null)
            {
                GameObject textObj = Instantiate(
                    healTextPrefab,
                    healTextPoint.position,
                    Quaternion.identity
                );

                FloatingHealText healText = textObj.GetComponent<FloatingHealText>();

                if (healText != null)
                {
                    healText.SetText("+" + healAmount + " HP");
                }
            }

            // Destroy the consumed orb
            Destroy(heldOrb.gameObject);
            heldOrb = null;
        }
    }

    void ClearCurrentTarget()
    {
        // Remove highlight from the currently selected orb
        if (currentTargetOrb != null)
        {
            currentTargetOrb.SetHighlight(false);
            currentTargetOrb = null;
        }
    }
}