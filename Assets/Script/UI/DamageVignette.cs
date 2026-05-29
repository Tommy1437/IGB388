using UnityEngine;

public class DamageVignette : MonoBehaviour
{
    public static DamageVignette Instance;

    [Header("Damage Flash")]
    public CanvasGroup damageCanvasGroup;
    public float flashInSpeed = 10f;
    public float holdDuration = 0.15f;
    public float fadeOutSpeed = 2.5f;

    [Header("Low Health Pulse")]
    public CanvasGroup lowHealthCanvasGroup;
    public float pulseSpeed = 1.5f;
    public float pulseMinAlpha = 0.1f;
    public float pulseMaxAlpha = 0.5f;

    private float holdTimer = 0f;
    private bool flashingIn = false;
    private bool isLowHealth = false;

    void Awake() 
    { 
        Instance = this;

        if (damageCanvasGroup == null)
        {
            Transform found = transform.Find("Canvas/VignetteDamage");
            if (found != null) 
            {
                damageCanvasGroup = found.GetComponent<CanvasGroup>();
            }
        }
        if (lowHealthCanvasGroup == null)
        {
            Transform found = transform.Find("Canvas/VignetteLowHealth");
            if (found != null) 
            {
                lowHealthCanvasGroup = found.GetComponent<CanvasGroup>();
            }
        }
    }

    void Update()
    {
         if (damageCanvasGroup == null || lowHealthCanvasGroup == null) 
         {
             return;
         }
         
        // Damage Flash 
        if (flashingIn)
        {
            damageCanvasGroup.alpha += Time.deltaTime * flashInSpeed;
            if (damageCanvasGroup.alpha >= 1f)
            {
                damageCanvasGroup.alpha = 1f;
                holdTimer -= Time.deltaTime;
                if (holdTimer <= 0f) flashingIn = false;
            }
        }
        else
        {
            damageCanvasGroup.alpha = Mathf.MoveTowards(
                damageCanvasGroup.alpha, 0f, Time.deltaTime * fadeOutSpeed
            );
        }

        // Low Health Pulse
        if (isLowHealth)
        {
            float pulse = (Mathf.Sin(Time.time * pulseSpeed * Mathf.PI) + 1f) / 2f;
            lowHealthCanvasGroup.alpha = Mathf.Lerp(pulseMinAlpha, pulseMaxAlpha, pulse);
        }
        else
        {
            lowHealthCanvasGroup.alpha = Mathf.MoveTowards(
                lowHealthCanvasGroup.alpha, 0f, Time.deltaTime * fadeOutSpeed
            );
        }
    }

    public void TriggerFlash()
    {
        damageCanvasGroup.alpha = 0f;
        holdTimer = holdDuration;
        flashingIn = true;
    }

    public void SetLowHealthWarning(bool active)
    {
        isLowHealth = active;
        if (!active) lowHealthCanvasGroup.alpha = 0f;
    }
}