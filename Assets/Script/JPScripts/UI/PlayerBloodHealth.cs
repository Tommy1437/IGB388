using UnityEngine;

public class PlayerBloodHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth = 4;

    private Death deathScript;

    void Start()
    {
        currentHealth = maxHealth;

        deathScript = GetComponent<Death>();
    }

    public void takeDamage(int amount)
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.Play(SFXManager.Instance.playerDamagedClip);

        if (DamageVignette.Instance != null)
            DamageVignette.Instance.TriggerFlash();

        currentHealth -= amount;
        if (DamageVignette.Instance != null)
        {
            DamageVignette.Instance.SetLowHealthWarning(currentHealth <= maxHealth * 0.25f);
        }

        if (currentHealth <= 0)
        {
            if (DamageVignette.Instance != null)
            {
                DamageVignette.Instance.SetLowHealthWarning(false);
            }

            if (deathScript != null)
            {
                deathScript.Die();
            }
        }
    }

    public void healHealth(int amount)
    {
        currentHealth += amount;
        if (DamageVignette.Instance != null)
        {
            DamageVignette.Instance.SetLowHealthWarning(currentHealth <= maxHealth * 0.25f);
        }

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;
    }

    public void hurtHealth(int amount)
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.Play(SFXManager.Instance.playerDamagedClip);

        if (DamageVignette.Instance != null)
            DamageVignette.Instance.TriggerFlash();

        currentHealth -= amount;
        if (DamageVignette.Instance != null)
        {
            DamageVignette.Instance.SetLowHealthWarning(currentHealth <= maxHealth * 0.25f);
        }

        if (currentHealth <= 0)
        {
            if (DamageVignette.Instance != null)            
            {
                DamageVignette.Instance.SetLowHealthWarning(false);
            }
            
            if (deathScript != null)
            {
                deathScript.Die();
            }
        }
    }
}