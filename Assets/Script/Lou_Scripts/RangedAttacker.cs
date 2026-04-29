using UnityEngine;

public class RangedAttacker : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float damage = 10f;
    public float health = 100f;

    public Transform player;

    public GameObject projectilePrefab;
    public float projectileSpeed = 5f;

    private float targetX;
    private float attackTimer = 0f;
    private float attackCooldown = 4f;

    void Start()
    {
        if (player != null)
        {
            targetX = Mathf.Lerp(transform.position.x, player.position.x, 0.25f);
        }

        if (projectilePrefab != null)
        {
            projectilePrefab.SetActive(false);
        }
    }

    void Update()
    {
        if (player == null)
            return;

        Vector3 targetPosition = new Vector3(
            targetX,
            transform.position.y,
            -13f
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        //  ATTACKING LOGIC SETUP

        if (Vector3.Distance(transform.position, targetPosition) <= 0.05f)
        {
            attackTimer += Time.deltaTime;

            if (attackTimer >= attackCooldown)
            {
                attackTimer = 0f;
                ShootProjectile();
            }
        }
    }

    //set / confirm a projectile

    void ShootProjectile()
    {
        if (projectilePrefab == null || player == null)
            return;

        GameObject projectileClone = Instantiate(
            projectilePrefab,
            projectilePrefab.transform.position,
            projectilePrefab.transform.rotation
        );

        projectileClone.SetActive(true);

        ProjectileAttack projectileScript = projectileClone.AddComponent<ProjectileAttack>();
        projectileScript.player = player;
        projectileScript.speed = projectileSpeed;
    }
}

//ATTACK LOGIC

public class ProjectileAttack : MonoBehaviour
{
    public Transform player;
    public float speed = 5f;

    void Update()
    {
        if (player == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPosition = new Vector3(
            player.position.x,
            transform.position.y,   // keep same Y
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
                Debug.Log("player dodged projectile");
            else
                Debug.Log("player took damage from projectile");

            Destroy(gameObject);
        }
    }
}