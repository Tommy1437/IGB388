using UnityEngine.SceneManagement;
using UnityEngine;

public class ExamplePanelLogic : MonoBehaviour
{
    private Light sun;

    void OnEnable()
    {
        sun = FindFirstObjectByType<Light>();
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ChangeLightIntensity(float intensity)
    {
        sun.intensity = intensity;
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");


     #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
     #else
     Application.Quit();
     #endif

    }
}