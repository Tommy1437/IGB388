using TMPro;
using UnityEngine;

public class HandHPUI : MonoBehaviour
{
    public TextMeshPro textMesh;
    public PlayerHealth playerHealth;

    void Update()
    {
        if (textMesh != null && playerHealth != null)
        {
            textMesh.text = "HP: " + playerHealth.currentHealth + " / " + playerHealth.maxHealth;
        }
    }
}