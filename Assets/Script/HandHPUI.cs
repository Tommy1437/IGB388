using TMPro;
using UnityEngine;

public class HandHPUI : MonoBehaviour
{
    public TextMeshPro textMesh;
    public PlayerHealth playerHealth;
    public BloodMana bloodMana;

    void Update()
    {
        if (textMesh == null) return;

        string hpText = "";
        string manaText = "";

        if (playerHealth != null)
            hpText = "HP: " + playerHealth.currentHealth + " / " + playerHealth.maxHealth;

        if (bloodMana != null)
            manaText = "\nBlood: " + bloodMana.currentMana + " / " + bloodMana.maxMana;

        textMesh.text = hpText + manaText;
    }
}