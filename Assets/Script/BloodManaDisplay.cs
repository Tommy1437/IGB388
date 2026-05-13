using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BloodManaDisplay : MonoBehaviour
{
    [Header("References")]
    public BloodMana bloodMana;       // Player BloodMana component
    public Image manaFillImage;       // UI Image using Filled mode
    public TextMeshPro manaText;      // Optional text display

    void Update()
    {
        if (bloodMana == null)
        {
            return;
        }

        float percent = 0f;

        if (bloodMana.maxMana > 0)
        {
            percent = (float)bloodMana.currentMana / bloodMana.maxMana;
        }

        // Update mana bar fill amount
        if (manaFillImage != null)
        {
            manaFillImage.fillAmount = percent;
        }

        // Update optional mana text
        if (manaText != null)
        {
            manaText.text = bloodMana.currentMana + " / " + bloodMana.maxMana;
        }
    }
}