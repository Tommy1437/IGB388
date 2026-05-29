using UnityEngine;
using UnityEngine.InputSystem;

public class LeftHandOrbCollector : MonoBehaviour
{
    [Header("References")]
    public Transform leftHandAimPoint;          // The point used for aiming at Blood Orbs
    public Transform leftHandHoldPoint;         // The point where the Blood Orb moves after being collected
    public Transform mouthPoint;                // The player's mouth position
    public Collider mouthTrigger;               // Trigger area used to detect when the orb reaches the mouth
    public PlayerBloodHealth playerHealth;      // Player health system
    public BloodMana bloodMana;                 // Player blood mana system
    public InputActionProperty collectAction;   // Left hand trigger input

    [Header("Ray")]
    public WandRayAim leftHandRayAim;           // Left hand aiming ray
    public bool showRayOnlyWhenTargetingOrb = true;

    [Header("Detection")]
    public float maxSelectDistance = 8f;        // Maximum distance for detecting Blood Orbs
    public LayerMask orbLayerMask = ~0;         // Layer mask used for Blood Orb detection

    [Header("Consume Settings")]
    public float consumeDistance = 0.05f;       // Distance required to consume the orb near the mouth
    public float heldOrbReadyDistance = 0.08f;  // Distance required before the orb is considered held in hand

    [Header("UI")]
    public GameObject healTextPrefab;           // Floating text prefab used to show healing feedback
    public GameObject manaTextPrefab;           // Optional floating text prefab used to show mana feedback
    public Transform healTextPoint;             // Position where healing text appears
    public Transform manaTextPoint;             // Position where mana text appears

    [Header("Effects")]
    public GameObject crushManaEffectPrefab;    // Particle effect played when orb is crushed for mana
    public Transform crushEffectPoint;          // Position where the crush effect appears

    [Header("Audio")]
    public AudioSource audioSource;             // AudioSource used to play orb interaction sounds
    public AudioClip collectOrbSound;           // Sound played when the orb is pulled to the left hand
    public AudioClip healSound;                 // Sound played when the orb restores health
    public AudioClip manaRestoreSound;          // Sound played when the orb is crushed to restore mana

    public float collectOrbVolume = 0.8f;
    public float healVolume = 1f;
    public float manaRestoreVolume = 1f;

    [Header("Gather Point Collection")]
    public Transform gatherPoint;               // The central point where Blood Orbs are gathered
    public float gatherCollectRadius = 1.2f;    // Player can collect orbs within this radius around gatherPoint

    private BloodOrb currentTargetOrb;          // The Blood Orb currently aimed at by the left hand
    private BloodOrb heldOrb;                   // The Blood Orb currently moving to or held by the left hand
    private bool collectPressedLastFrame = false;

    void OnEnable()
    {
        // Enable input action when this script becomes active.
        if (collectAction.action != null)
        {
            collectAction.action.Enable();
        }

        // Hide the ray at the start.
        if (leftHandRayAim != null)
        {
            leftHandRayAim.SetRayVisible(false);
        }
    }

    void OnDisable()
    {
        // Disable input action when this script becomes inactive.
        if (collectAction.action != null)
        {
            collectAction.action.Disable();
        }

        // Hide the ray when disabled.
        if (leftHandRayAim != null)
        {
            leftHandRayAim.SetRayVisible(false);
        }
    }

    void Update()
    {
        UpdateSelection();
        HandleCollectOrCrushInput();
        HandleMouthConsume();
    }

    void UpdateSelection()
    {
        // If the player is already holding an orb, do not select another orb.
        if (heldOrb != null)
        {
            ClearCurrentTarget();
            SetLeftHandRay(false);
            return;
        }

        // Stop if the aim point is missing.
        if (leftHandAimPoint == null)
        {
            SetLeftHandRay(false);
            return;
        }

        Ray ray = new Ray(leftHandAimPoint.position, leftHandAimPoint.forward);

        // Raycast from the left hand aim point.
        if (Physics.Raycast(ray, out RaycastHit hit, maxSelectDistance, orbLayerMask))
        {
            // Use GetComponentInParent because the BloodOrb script may be on the root,
            // while the collider may be on a child object.
            BloodOrb orb = hit.collider.GetComponentInParent<BloodOrb>();

            if (orb == null)
            {
                orb = hit.collider.GetComponentInChildren<BloodOrb>();
            }

            // If the ray hits a Blood Orb, highlight it and show the ray.
            if (orb != null)
            {
                if (currentTargetOrb != orb)
                {
                    ClearCurrentTarget();
                    currentTargetOrb = orb;
                    currentTargetOrb.SetHighlight(true);
                }

                SetLeftHandRay(true);
                return;
            }
        }

        // If no Blood Orb is aimed at, clear highlight and hide ray.
        ClearCurrentTarget();
        SetLeftHandRay(false);
    }

    void HandleCollectOrCrushInput()
    {
        if (collectAction.action == null)
        {
            return;
        }

        float value = collectAction.action.ReadValue<float>();
        bool pressed = value > 0.5f;

        // Only trigger once per button press.
        if (pressed && !collectPressedLastFrame)
        {
            // If the player is already holding an orb, pressing trigger crushes it for mana.
            if (heldOrb != null)
            {
                if (IsHeldOrbReady())
                {
                    CrushHeldOrbForMana();
                }
            }
            // If the player is aiming at an orb, pressing trigger pulls it to the hand.
            else if (currentTargetOrb != null)
            {
                CollectTargetOrb();
            }
            // If no orb is directly aimed at, try collecting the nearest orb from gatherPoint.
            else
            {
                CollectNearestOrbFromGatherPoint();
            }
        }

        collectPressedLastFrame = pressed;
    }

    void CollectTargetOrb()
    {
        if (currentTargetOrb == null || leftHandHoldPoint == null)
        {
            return;
        }

        heldOrb = currentTargetOrb;

        // Remove highlight after collection.
        heldOrb.SetHighlight(false);

        // Move the orb to the left hand.
        heldOrb.MoveToHand(leftHandHoldPoint);

        // Play collect sound when the orb starts moving to the hand.
        PlaySound(
            collectOrbSound,
            collectOrbVolume,
            heldOrb.transform.position
        );

        currentTargetOrb = null;

        // Hide ray after collecting the orb.
        SetLeftHandRay(false);

        Debug.Log("Collected BloodOrb by aiming.");
    }

    void CollectNearestOrbFromGatherPoint()
    {
        if (gatherPoint == null)
        {
            Debug.LogWarning("Gather Point is missing on LeftHandOrbCollector.");
            return;
        }

        if (leftHandHoldPoint == null)
        {
            Debug.LogWarning("Left Hand Hold Point is missing on LeftHandOrbCollector.");
            return;
        }

        BloodOrb[] bloodOrbs = FindObjectsOfType<BloodOrb>();

        BloodOrb nearestOrb = null;
        float nearestDistance = Mathf.Infinity;

        foreach (BloodOrb orb in bloodOrbs)
        {
            if (orb == null)
            {
                continue;
            }

            float distance = Vector3.Distance(
                orb.transform.position,
                gatherPoint.position
            );

            if (distance <= gatherCollectRadius && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestOrb = orb;
            }
        }

        if (nearestOrb == null)
        {
            Debug.Log("No BloodOrb found near gather point.");
            return;
        }

        heldOrb = nearestOrb;

        // Remove highlight after collection.
        heldOrb.SetHighlight(false);

        // Move the orb from gatherPoint to the player's left hand.
        heldOrb.MoveToHand(leftHandHoldPoint);

        PlaySound(
            collectOrbSound,
            collectOrbVolume,
            heldOrb.transform.position
        );

        ClearCurrentTarget();
        SetLeftHandRay(false);

        Debug.Log("Collected BloodOrb from gather point.");
    }

    void HandleMouthConsume()
    {
        // Stop if there is no held orb or no mouth trigger.
        if (heldOrb == null || mouthTrigger == null)
        {
            return;
        }

        // Check whether the held orb is close enough to the mouth trigger.
        Vector3 closestPoint = mouthTrigger.ClosestPoint(heldOrb.transform.position);
        float distance = Vector3.Distance(heldOrb.transform.position, closestPoint);

        if (distance <= consumeDistance)
        {
            ConsumeHeldOrbForHealth();
        }
    }

    void ConsumeHeldOrbForHealth()
    {
        if (heldOrb == null)
        {
            return;
        }

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.Play(SFXManager.Instance.orbCollectClip);
        }

        int healAmount = heldOrb.healAmount;
        Vector3 soundPosition = heldOrb.transform.position;

        // Restore health only.
        if (playerHealth != null)
        {
            playerHealth.healHealth(healAmount);

            // Play health restore sound.
            PlaySound(
                healSound,
                healVolume,
                soundPosition
            );
        }

        // Spawn healing feedback text.
        SpawnFloatingText(
            healTextPrefab,
            healTextPoint,
            "+" + healAmount + " HP"
        );

        Destroy(heldOrb.gameObject);
        heldOrb = null;
    }

    void CrushHeldOrbForMana()
    {
        if (heldOrb == null)
        {
            return;
        }

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.Play(SFXManager.Instance.orbCrushClip);
        }

        int manaAmount = heldOrb.manaRestoreAmount;
        Vector3 soundPosition = heldOrb.transform.position;

        // Restore blood mana only.
        if (bloodMana != null)
        {
            bloodMana.RestoreMana(manaAmount);

            // Play mana restore / crush sound.
            PlaySound(
                manaRestoreSound,
                manaRestoreVolume,
                soundPosition
            );
        }

        // Spawn mana feedback text.
        SpawnFloatingText(
            manaTextPrefab != null ? manaTextPrefab : healTextPrefab,
            manaTextPoint != null ? manaTextPoint : healTextPoint,
            "+" + manaAmount + " Mana"
        );

        // Spawn crush particle effect.
        SpawnCrushEffect();

        Destroy(heldOrb.gameObject);
        heldOrb = null;
    }

    bool IsHeldOrbReady()
    {
        if (heldOrb == null || leftHandHoldPoint == null)
        {
            return false;
        }

        float distance = Vector3.Distance(
            heldOrb.transform.position,
            leftHandHoldPoint.position
        );

        return distance <= heldOrbReadyDistance;
    }

    void SpawnFloatingText(GameObject prefab, Transform spawnPoint, string message)
    {
        if (prefab == null || spawnPoint == null)
        {
            return;
        }

        GameObject textObj = Instantiate(
            prefab,
            spawnPoint.position,
            Quaternion.identity
        );

        FloatingHealText floatingText = textObj.GetComponent<FloatingHealText>();

        if (floatingText != null)
        {
            floatingText.SetText(message);
        }
    }

    void SpawnCrushEffect()
    {
        if (crushManaEffectPrefab == null)
        {
            return;
        }

        Vector3 spawnPosition;

        if (crushEffectPoint != null)
        {
            spawnPosition = crushEffectPoint.position;
        }
        else if (leftHandHoldPoint != null)
        {
            spawnPosition = leftHandHoldPoint.position;
        }
        else if (heldOrb != null)
        {
            spawnPosition = heldOrb.transform.position;
        }
        else
        {
            spawnPosition = transform.position;
        }

        GameObject effect = Instantiate(
            crushManaEffectPrefab,
            spawnPosition,
            Quaternion.identity
        );

        Destroy(effect, 3f);
    }

    void SetLeftHandRay(bool visible)
    {
        if (leftHandRayAim == null)
        {
            return;
        }

        if (showRayOnlyWhenTargetingOrb)
        {
            leftHandRayAim.SetRayVisible(visible);
        }
        else
        {
            leftHandRayAim.SetRayVisible(true);
        }
    }

    void ClearCurrentTarget()
    {
        // Remove highlight from the currently selected orb.
        if (currentTargetOrb != null)
        {
            currentTargetOrb.SetHighlight(false);
            currentTargetOrb = null;
        }
    }

    void PlaySound(AudioClip clip, float volume, Vector3 position)
    {
        if (clip == null)
        {
            return;
        }

        // If an AudioSource is assigned, play through that AudioSource.
        // This is good for player-centered UI/interaction sounds.
        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
        else
        {
            // If no AudioSource is assigned, play the sound at the orb position.
            AudioSource.PlayClipAtPoint(
                clip,
                position,
                volume
            );
        }
    }
}