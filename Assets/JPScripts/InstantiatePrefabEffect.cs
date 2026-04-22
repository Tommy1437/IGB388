using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR;

public class InstantiatePrefabEffect : MonoBehaviour
{
    [SerializeField] private GameObject effect;
    [SerializeField] private float RumbleStrength;
    [SerializeField] private float RumbleDuration;

    public void SpawnEffect()
    {
        //Trigger particle effects
        Instantiate(effect, transform.position, Quaternion.identity);
    }

    public void ActivateBothControllerRumble()
    {
        InputDevice leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        InputDevice rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        leftController.SendHapticImpulse(0, RumbleStrength, RumbleDuration);
        rightController.SendHapticImpulse(0, RumbleStrength, RumbleDuration);
    }

    public void ActivateLeftControllerRumble()
    {
        InputDevice leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);

        leftController.SendHapticImpulse(0, RumbleStrength, RumbleDuration);
    }

    public void ActivateRightControllerRumble()
    {
        InputDevice rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        rightController.SendHapticImpulse(0, RumbleStrength, RumbleDuration);
    }
}
