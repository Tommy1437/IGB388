using UnityEngine;
using UnityEngine.XR;

public class DodgeProvider : MonoBehaviour
{
    [Header("References")]
    public Transform xrOrigin;
    public Transform mainCamera;

    [Header("Manual Dodge")]
    public float dodgeDepth = .3f;

    [Header("Physical Crouch Dodge")]
    public float crouchYThreshold = 1.6f;

    public static bool Dodge = false;

    private Vector3 originalPosition;
    private InputDevice leftController;

    void Start()
    {
        if (xrOrigin != null)
            originalPosition = xrOrigin.position;

        leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
    }

    void Update()
    {
        if (!leftController.isValid)
            leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);

        bool xPressed = false;
        leftController.TryGetFeatureValue(CommonUsages.primaryButton, out xPressed);

        bool physicallyCrouching = false;

        if (mainCamera != null)
        {
            // If the player's headset/main camera is below this height, count as dodging
            physicallyCrouching = mainCamera.position.y < crouchYThreshold;
        }

        bool shouldDodge = xPressed || physicallyCrouching;

        if (shouldDodge)
        {
            if (!Dodge)
            {
                Dodge = true;

                // Only move the XR Origin down if using button dodge.
                // Physical crouch already moves the headset down naturally.
                if (xPressed && !physicallyCrouching && xrOrigin != null)
                {
                    xrOrigin.position = new Vector3(
                        xrOrigin.position.x,
                        originalPosition.y - dodgeDepth,
                        xrOrigin.position.z
                    );
                }

                Debug.Log("Dodging");
            }
        }
        else
        {
            if (Dodge)
            {
                Dodge = false;

                if (xrOrigin != null)
                {
                    xrOrigin.position = new Vector3(
                        xrOrigin.position.x,
                        originalPosition.y,
                        xrOrigin.position.z
                    );
                }

                Debug.Log("Stopped Dodging");
            }
        }
    }
}