using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagementLogic : MonoBehaviour
{
    [SerializeField]
    private int sceneNumber;

    [SerializeField]
    private float loadDelay;

    [Header("Scene Music")]
    [SerializeField]
    private bool playMusic = true;

    [SerializeField]
    private AudioClip sceneMusic;

    [SerializeField]
    private float musicVolume = 0.5f;

    public void LoadScene()
    {
        StartCoroutine(LoadSceneDelayed());
    }

    private AudioSource musicSource;

    void Start()
    {
        if (!playMusic)
            return;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = sceneMusic;
        musicSource.volume = musicVolume;
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        if (sceneMusic != null)
            musicSource.Play();
    }

    public IEnumerator LoadSceneDelayed()
    {
        yield return new WaitForSeconds(loadDelay);
        SceneManager.LoadScene(sceneNumber);
    }

    // public void StartTutorial()
    // {
    //     SceneManager.LoadScene(1);
    // }

    // public void StartMain()
    // {
    //     SceneManager.LoadScene(2);
    // }
}
