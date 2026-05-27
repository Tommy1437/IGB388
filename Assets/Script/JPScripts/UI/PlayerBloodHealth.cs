using UnityEngine;

public class PlayerBloodHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth = 4;

    //Death
    [SerializeField] private GameObject deathUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        //deathUI.SetActive(false);
    }

    public void takeDamage(int amount)
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.Play(SFXManager.Instance.playerDamagedClip);

        if (DamageVignette.Instance != null)
            DamageVignette.Instance.TriggerFlash();

        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            //deathUI.SetActive(true);

            //debug
            Debug.Log("Player died");

            //ADD MORE CODE FOR FEEDBACK?
            // e.g. SFX, VFX, flashing fangs to indicate 0 health
        }
    }

    public void healHealth(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

    }

    public void hurtHealth(int amount)
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.Play(SFXManager.Instance.playerDamagedClip);
        if(DamageVignette.Instance != null)
            DamageVignette.Instance.TriggerFlash();

        currentHealth -= amount;
        if (currentHealth <= 0)
            Debug.Log("Player Died");
    }
}
