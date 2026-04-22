using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR;

public class JPPot : MonoBehaviour
{
    [HideInInspector] public XRGrabInteractable grabbable;
    [HideInInspector] public Rigidbody rigid;
    [HideInInspector] public Vector3 velocity;

    [SerializeField] private float forceToBreak = 1.0f;
    [SerializeField] private GameObject potSmashEffect;

    private Vector3 lastPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grabbable = GetComponent<XRGrabInteractable>();
        rigid = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateVelocity();
    }

    private void OnTriggerEnter(Collider other)
    {
        JPPot collidingPot = other.gameObject.GetComponent<JPPot>();

        //Check all guard conditions
        if (collidingPot == null) return; //checks if the pot is colliding with another pot, and if it isn’t, it immediately stops executing the breaking logic.
        if (!grabbable.isSelected) return; // check to ensure that the two pots are both currently being grabbed. If either is not being grabbed, execution is halted.
        if (!collidingPot.grabbable.isSelected) return;
        if (velocity.magnitude + collidingPot.velocity.magnitude < forceToBreak) return; //checks to ensure that the combined velocity of the pots is sufficient to break them (so small changes won’t cause an issue)
        
        // ADD MORE CODE HERE LATER!

        //JUICE
        // Trigger the Controller Haptic Feedback
        InputDevice leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        InputDevice rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        leftController.SendHapticImpulse(0, 1.0f, 0.1f);
        rightController.SendHapticImpulse(0, 1.0f, 0.1f);

        //Trigger particle effects
        Instantiate(potSmashEffect, transform.position, Quaternion.identity);
        Instantiate(potSmashEffect, collidingPot.transform.position, Quaternion.identity);

        // Smash the pots.
        Destroy(gameObject);
        Destroy(other.gameObject);
    }

    private void UpdateVelocity()
    {
        // a very simple method for keeping track of the current velocity (Lines 43-48). This currently has no smoothing
        // included though, so very large brief motions may still incorrectly trigger the pot breaking
        Vector3 currentPosition = transform.position;
        velocity = (currentPosition - lastPosition) / Time.fixedDeltaTime;
        lastPosition = currentPosition;
    }
}
