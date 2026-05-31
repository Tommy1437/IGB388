using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ExamplePanelLogic : MonoBehaviour
{
    private Light sun;

    void Start()
    {
        foreach (Slider slider in GetComponentsInChildren<Slider>(true))
        {
            if (slider.gameObject.name == "SFX Slider")
            {
                slider.value = 1f;
                slider.onValueChanged.AddListener(SetSFXVolume);
            }
            else if (slider.gameObject.name == "Slider")
            {
                slider.value = 1f;
                slider.onValueChanged.AddListener(SetMasterVolume);
            }
        }
    }

    void OnEnable()
    {
        sun = FindFirstObjectByType<Light>();
    }

    public void SetSFXVolume(float volume)
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.SetSFXVolume(volume);
    }

    public void SetMasterVolume(float volume)
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.SetMasterVolume(volume);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ChangeLightIntensity(float intensity)
    {
        if (sun != null)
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
