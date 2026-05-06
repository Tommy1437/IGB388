using UnityEngine;

public class MeleeAttacker : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float xMoveSpeed = 1.5f;

    public float damage = 10f;
    public float health = 100f;

    public Transform player;

    private float attackTimer = 0f;
    private float attackCooldown = 2f;

    void Update()
    {
        if (player == null)
            return;

        Vector3 targetPosition = new Vector3(
            player.position.x,      // move X closer to player,, ADD OFFSET NEXT
            transform.position.y,
            -2.5f                  // still move to melee Z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        //                  ATTACKING LOGIC >>

        if (Vector3.Distance(transform.position, targetPosition) <= 0.05f)
        {
            attackTimer += Time.deltaTime;

            if (attackTimer >= attackCooldown)
            {
                attackTimer = 0f;

                if (DodgeProvider.Dodge)
                    Debug.Log("damage blocked from melee");
                else
                    Debug.Log("damage taken from melee");
            }
        }
    }
}