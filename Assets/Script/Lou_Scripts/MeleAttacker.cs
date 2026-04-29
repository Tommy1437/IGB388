using UnityEngine;

public class MeleeAttacker : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float damage = 10f;
    public float health = 100f;

    public Transform player;

    private float xOffset;
    private float attackTimer = 0f;
    private float attackCooldown = 2f;

    void Start()
    {
        xOffset = Random.Range(-1.2f, 1.2f); // offset
    }

    void Update()
    {
        if (player == null)
            return;

        Vector3 lookPos = player.position; // face player, but don't tilt
        lookPos.y = transform.position.y;
        transform.LookAt(lookPos);

        Vector3 targetPosition = new Vector3( // target player's X with slight offset
            player.position.x + xOffset,
            transform.position.y,
            -2.5f
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        // ---------------- DAMAGE LOGIC ----------------

        float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

        if (distanceToTarget <= 0.05f)
        {
            attackTimer += Time.deltaTime;

            if (attackTimer >= attackCooldown)
            {
                attackTimer = 0f;

                if (DodgeProvider.Dodge)
                {
                    Debug.Log("damage blocked from melee");
                }
                else
                {
                    Debug.Log("damage taken from melee"); //confirm health for player logic here ?? idk where player health is currently stored.
                }
            }
        }
    }
}