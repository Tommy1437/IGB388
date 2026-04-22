using Unity.Mathematics;
using UnityEngine;

public class JPFireLauncher : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab = null;
    [SerializeField] private Transform startPoint = null;
    [SerializeField] private float projectileSpeed = 500.0f;

    public void Fire()
    {
        GameObject newObject = Instantiate(projectilePrefab, startPoint.position, startPoint.rotation, null); //why null?

        //Apply force to projectile
        if (newObject.TryGetComponent(out Rigidbody rigidbody)) //what?
            rigidbody.AddForce(startPoint.forward * projectileSpeed);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
