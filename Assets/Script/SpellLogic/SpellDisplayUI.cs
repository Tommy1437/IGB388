using TMPro;
using UnityEngine;
/// <summary>
/// Displays current recognized gesture on UI.
/// </summary>
public class SpellDisplayUI : MonoBehaviour
{
    public TextMeshPro textUI;
    /// Show gesture name on screen.
    public void ShowGesture(GestureType gesture)
    {
        if (textUI == null) return;

        switch (gesture)
        {
            case GestureType.HorizontalLine:
                textUI.text = "BloodSlash";
                break;

            case GestureType.Circle:
                textUI.text = "BloodOrb";
                break;

            case GestureType.VShape:
                textUI.text = "Shield";
                break;

            default:
                textUI.text = "healEffect";
                break;
        }
    }
    /// Clear UI text.
    public void Clear()
    {
        if (textUI != null)
            textUI.text = "";
    }
}