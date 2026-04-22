using UnityEngine;
using System.Collections;

public class DelayShowGameObject : MonoBehaviour
{
    [SerializeField] private GameObject gameObjectToShow;
    [SerializeField] private float showDelay;


    // true to allow activate automatically
    [SerializeField] bool isActive = false;
    [SerializeField] bool showObject = false; // true = show object, false = hide object!!!!!!!!!!!!!

    void Update() //maybe change this to start for better performance AND to avoid extra code - isActive = false?????? maybe
    {
        if(isActive == true)
        {
            if(showObject == true)
            {
                ShowObject();
                isActive = false; //so it only triggers ONCE!!!
            }

            else
            {
                HideObject();
                isActive = false;
            }
        }
    }


    //requires a button or similar to activate
    public void ShowObject()
    {
        StartCoroutine(DelayObject(true));
    }

    public void HideObject()
    {
        StartCoroutine(DelayObject(false));
    }

    public IEnumerator DelayObject(bool showOrNo)
    {
        yield return new WaitForSeconds(showDelay);
        gameObjectToShow.SetActive(showOrNo);
    }
}
