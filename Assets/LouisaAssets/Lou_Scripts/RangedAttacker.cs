using UnityEngine;
using System.Collections;

public class RangedAttacker : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float damage = 10f;
    public float health = 100f;

    public Transform player;

    public GameObject projectilePrefab;
    public float projectileSpeed = 5f;

    public float attackCooldown = 4f;
    public float attackStartTime = 0.8f;
    public float attackMaintainTime = 1f;

    private float targetX;
    private float attackTimer = 0f;

    private bool reachedPosition = false;
    private bool isAttacking = false;

    private Animator anim;
    private string currentAnim = "";


    //ADJUST WITH TEAM 
    //Sounds havent been added.. Pausing this until easy wave (slimes) is 100% complete...

    void Start()
    {
        anim = GetComponentInChildren<Animator>();

        if (player != null)
        {
            targetX = Mathf.Lerp(transform.position.x, player.position.x, 0.25f);
        }

        if (projectilePrefab != null)
        {
            projectilePrefab.SetActive(false);
        }

        PlayAnim("BattleWalkForward");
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

        // MOVING STAGE ()
        if (!reachedPosition)
        {
            PlayAnim("BattleWalkForward");

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, targetPosition) <= 0.05f)
            {
                reachedPosition = true;
                attackTimer = 0f;
                PlayAnim("Idle01");
            }

            return;
        }

        // DON'TT INTERRUPT ATTACK ANIMATION (ensure it finishes with hard coding cos ??? animations not my forte )
        if (isAttacking)
            return;

        // IDLE BETWEEN ATTACKS
        PlayAnim("Idle01");

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown)
        {
            attackTimer = 0f;
            StartCoroutine(AttackRoutine());
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;

        // start attack anims
        PlayAnim("Attack03Start");

        yield return new WaitForSeconds(attackStartTime);

        // shoot projectile 
        ShootProjectile();

        // Attack03Maintain 
        PlayAnim("Attack03Maintain");

        yield return new WaitForSeconds(attackMaintainTime);

        // IDLE ANIM HER3
        PlayAnim("Idle01");

        isAttacking = false;
    }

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

    void PlayAnim(string animName)
    {
        if (anim == null)
            return;

        if (currentAnim == animName)
            return;

        currentAnim = animName;
        anim.Play("Base Layer." + animName, 0, 0f);
    }
}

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
                Debug.Log("player dodged projectile");
            else
                Debug.Log("player took damage from projectile");

            Destroy(gameObject);
        }
    }
}