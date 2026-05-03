using UnityEngine;
using UnityEngine.XR;

public class DodgeProvider : MonoBehaviour //retry
{
    public Transform xrOrigin;
    public float dodgeDepth = .3f;  // change public

    public static bool Dodge = false;

    private Vector3 originalPosition;
    private InputDevice leftController;  //assuming we are using the Xnode??

    void Start()
    {
        if (xrOrigin != null)
        {
            originalPosition = xrOrigin.position;
        }

        leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
    }

    void Update()
    {
        if (!leftController.isValid)
        {
            leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            
        }

        bool xPressed = false;

        leftController.TryGetFeatureValue(CommonUsages.primaryButton, out xPressed);



                               //console debugging
        if (xPressed)
        {
            if (!Dodge)
            {
                Dodge = true;

                if (xrOrigin != null)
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