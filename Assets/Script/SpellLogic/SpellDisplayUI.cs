using TMPro;
using UnityEngine;

public class SpellDisplayUI : MonoBehaviour
{
    public TextMeshPro textUI;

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

    public void Clear()
    {
        if (textUI != null)
            textUI.text = "";
    }
}