using UnityEngine;
using UnityEngine.XR;

public class ControllerRumble : MonoBehaviour
{
    [SerializeField] private bool rumbleOnStart = false;

    [SerializeField] private bool leftRumble = false;
    [SerializeField] private bool rightRumble = false;

    //s
    [SerializeField] private float rumbleStrength;
    [SerializeField] private float rumbleDuration;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //get devices
        InputDevice leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        InputDevice rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        if(rumbleOnStart == true)
        {
            if (leftRumble == true)
                leftController.SendHapticImpulse(0, rumbleStrength, rumbleDuration);
            
            if (rightRumble == true)
                rightController.SendHapticImpulse(0, rumbleStrength, rumbleDuration);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
