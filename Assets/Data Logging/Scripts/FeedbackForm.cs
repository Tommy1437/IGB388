using UnityEngine;
using TMPro;
using JetBrains.Annotations;
using System.Text;

public class FeedbackForm : MonoBehaviour
{
    public TMP_InputField feedbackInputField;
    
    public void OnSubmitPressed ()
    {
        DiscordWebhooks.SendMessage($"```User Feedback: {feedbackInputField.text}```");
        feedbackInputField.text = "";
    }
}
