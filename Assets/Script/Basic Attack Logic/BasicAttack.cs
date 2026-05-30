using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// BasicAttack — Fires a projectile on grip RELEASE when no spell system
/// activity is detected. Mirrors the grip-release casting logic in
/// WandGestureCaster so both systems fire on the same input event
/// but never at the same time.
/// </summary>
public class BasicAttack : MonoBehaviour
{
    [Header("References")]
    public GameObject projectilePrefab;

    [Tooltip("The WandGestureCaster on the Gesture Manager GameObject.")]
    public WandGestureCaster gestureCaster;

    public Transform spawnPoint;

    [Header("Input")]
    [Tooltip("Assign the same grip Input Action used by WandGestureCaster's castAction.")]
    public InputActionProperty gripAction;

    [Header("Attack Settings")]
    public float projectileSpeed = 15f;
    public float fireCooldown = 0.3f;

    [Header("Damage")]
    [Tooltip("Damage passed to OnSpellHit() via SpellHitData on hit.")]
    public int damageAmount = 10;
    public string attackName = "Basic Attack";

    [Header("Haptics")]
    [Range(0f, 1f)]
    public float hapticAmplitude = 0.4f;
    public float hapticDuration = 0.08f;

    private float _cooldownTimer;
    private bool _gripWasPressed;
    private UnityEngine.XR.InputDevice _rightController;

    private void OnEnable()
    {
        if (gripAction.action != null)
            gripAction.action.Enable();
    }

    private void OnDisable()
    {
        if (gripAction.action != null)
            gripAction.action.Disable();
    }

    private void Start()
    {
        _rightController = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);
        Debug.Log("[BasicAttack] Started. Prefab: " + (projectilePrefab != null ? projectilePrefab.name : "NULL"));
    }

    private void Update()
    {
        if (!_rightController.isValid)
            _rightController = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);

        if (_cooldownTimer > 0f)
            _cooldownTimer -= Time.deltaTime;

        HandleGripInput();
    }

    private void HandleGripInput()
    {
        if (gripAction.action == null) return;

        float gripValue = gripAction.action.ReadValue<float>();
        bool gripPressed = gripValue > 0.5f;

        // Fire on grip RELEASE (same as WandGestureCaster) so both
        // systems respond to the same input event consistently
        if (!gripPressed && _gripWasPressed)
        {
            Debug.Log("[BasicAttack] Grip released — checking fire conditions.");
            TryFire();
        }

        _gripWasPressed = gripPressed;
    }

    private void TryFire()
    {
        // Block while trigger is held and gesture is being drawn
        if (gestureCaster != null && gestureCaster.IsDrawing)
        {
            Debug.Log("[BasicAttack] Blocked — drawing gesture.");
            return;
        }

        // Block while a valid gesture is stored waiting to be cast
        if (gestureCaster != null && gestureCaster.HasStoredGesture)
        {
            Debug.Log("[BasicAttack] Blocked — spell stored.");
            return;
        }

        // Block while drawing is locked (gesture recognised, not yet cast)
        if (gestureCaster != null && gestureCaster.DrawingLocked)
        {
            Debug.Log("[BasicAttack] Blocked — drawing locked.");
            return;
        }

        // Block if a spell fired on this exact same grip release
        if (gestureCaster != null && gestureCaster.JustCastSpell)
        {
            Debug.Log("[BasicAttack] Blocked — spell just cast this frame.");
            return;
        }

        if (_cooldownTimer > 0f)
        {
            Debug.Log("[BasicAttack] Blocked — on cooldown.");
            return;
        }

        if (projectilePrefab == null)
        {
            Debug.LogWarning("[BasicAttack] No projectile prefab assigned.", this);
            return;
        }

        Fire();
    }

    private void Fire()
    {
        Transform origin = spawnPoint != null ? spawnPoint : transform;

        GameObject proj = Instantiate(
            projectilePrefab,
            origin.position,
            Quaternion.LookRotation(origin.forward)
        );

        // Override damage values from BasicAttack Inspector so you can tune
        // them here without modifying the prefab directly
        ProjectileSpell ps = proj.GetComponent<ProjectileSpell>();
        if (ps != null)
        {
            ps.damageAmount = damageAmount;
            ps.attackName = attackName;
            ps.Initialize(origin.forward * projectileSpeed);
        }
        else
        {
            Rigidbody rb = proj.GetComponent<Rigidbody>();
            if (rb != null)
                rb.linearVelocity = origin.forward * projectileSpeed;
            else
                Debug.LogWarning("[BasicAttack] Projectile has neither Rigidbody nor ProjectileSpell.");
        }

        _cooldownTimer = fireCooldown;
        TryHaptic();

        // Play fire sound through SFXManager
        if (SFXManager.Instance != null)
            SFXManager.Instance.Play(SFXManager.Instance.basicAttackFireClip);

        Debug.Log("[BasicAttack] Fired.");
    }

    private void TryHaptic()
    {
        if (_rightController.isValid)
            _rightController.SendHapticImpulse(0, hapticAmplitude, hapticDuration);
    }
}
