using TMPro;
using UnityEngine;

public class SpellDisplayUI : MonoBehaviour
{
    public TextMeshPro textUI;

    // Display the recognized spell name
    public void ShowGesture(GestureType gesture)
    {
        if (textUI == null)
            return;

        switch (gesture)
        {
            case GestureType.Circle:
                textUI.text = "Blood Ball";
                break;

            case GestureType.WShape:
                textUI.text = "Blood Wave";
                break;

            case GestureType.VerticalLine:
                textUI.text = "Sanguine Spike";
                break;

            case GestureType.HorizontalLine:
                textUI.text = "Blood Slashes";
                break;

            case GestureType.UpsideDownU:
                textUI.text = "Pulsing Blood";
                break;

            default:
                textUI.text = "Invalid Spell";
                break;
        }
    }

    // Clear spell display
    public void Clear()
    {
        if (textUI != null)
            textUI.text = "";
    }
}