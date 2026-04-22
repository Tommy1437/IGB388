using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagementLogic: MonoBehaviour
{
    [SerializeField] private int sceneNumber;
    [SerializeField] private float loadDelay;
    
    public void LoadScene()
    {
        StartCoroutine(LoadSceneDelayed());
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
