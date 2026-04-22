using Unity.Mathematics;
using UnityEngine;

public class TeleportPlayerLogic : MonoBehaviour
{
    [SerializeField] private GameObject teleportHere;
    [SerializeField] private GameObject player;

    void Start()
    {
        //automatically assign
        player = GameObject.FindWithTag("Player");
        teleportHere = gameObject; //assign this gameobject
        
        if (player != null)
        {
            Debug.Log("No Player found!");
        }
    }

    public void TeleportPlayerHere()
    {
        player.transform.position = teleportHere.transform.position;
    }

}
