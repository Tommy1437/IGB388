using UnityEngine;

public class LogOnScriptExample : MonoBehaviour
{
    private void OnApplicationQuit()
    {
        DiscordWebhooks.SendMessage(DataLogging.currentLog.BuildLogString());
    }
}
