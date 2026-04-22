using UnityEngine;

public class JPLightCandle : MonoBehaviour
{
    public GameObject visualToShow;

    private void OnTriggerEnter(Collider other) //on collision
    {
        if (other.name == "Flame") //if the other gameObj is flame
        {
            visualToShow.SetActive(true); //light candle
        }
    }
}
