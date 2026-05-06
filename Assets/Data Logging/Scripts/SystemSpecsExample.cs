using System.Collections.Generic;
using UnityEngine;

public class SystemSpecsExample : MonoBehaviour
{
    void Start()
    {
       DiscordWebhooks.SendMessage(BuildSystemInfoString()); 
    }

    public static string BuildSystemInfoString()
    {
        List<string> lines = new List<string>
        {
            $"System Specs",
            $"Device Name: {SystemInfo.deviceUniqueIdentifier}",
            $"OS: {SystemInfo.operatingSystem}",
            $"Processor: {SystemInfo.processorType}",
            $"Processor Cores: {SystemInfo.processorCount}",
            $"System Memory: {SystemInfo.systemMemorySize}MB",
            $"GPU: {SystemInfo.graphicsDeviceName}",
            $"GPU Memory: {SystemInfo.graphicsMemorySize}MB",
            $"Graphics Version: {SystemInfo.graphicsDeviceVersion}",
            $"Screen Resolution: {Screen.width} x {Screen.height}",
            "In Editor: " + (Application.isEditor ? "Yes" : "No")
        };
        return $"```{string.Join("\n", lines)}```";
    }
}
