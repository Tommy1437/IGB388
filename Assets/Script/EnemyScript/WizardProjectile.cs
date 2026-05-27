using UnityEngine;

public class WizardProjectile : MonoBehaviour
{
    public Transform player;
    public float speed = 5f;
    public int damage = 1;

    void Start()
    {
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");

            if (foundPlayer != null)
                player = foundPlayer.transform;
        }
    }

    void Update()
    {
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");

            if (foundPlayer != null)
                player = foundPlayer.transform;
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        Vector3 targetPosition = new Vector3(
            player.position.x,
            transform.position.y,
            player.position.z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) <= 0.3f)
        {
            if (DodgeProvider.Dodge)
            {
                Debug.Log("player dodged wizard projectile");
            }
            else
            {
                PlayerBloodHealth playerHealth = player.GetComponentInParent<PlayerBloodHealth>();

                if (playerHealth != null)
                {
                    playerHealth.takeDamage(damage);
                }
                else
                {
                    Debug.LogWarning("Could not find PlayerBloodHealth on player or parent.");
                }

                Debug.Log("player took damage from wizard projectile");
            }

            Destroy(gameObject);
        }
    }
}