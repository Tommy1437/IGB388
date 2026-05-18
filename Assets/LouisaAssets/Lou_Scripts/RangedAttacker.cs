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

    public AudioSource movementAudioSource;
    public AudioSource attackAudioSource;

    public AudioClip Footsteps;
    public AudioClip MagicSpell;

    private float targetX;
    private float attackTimer = 0f;

    private bool reachedPosition = false;
    private bool isAttacking = false;

    private Animator anim;
    private string currentAnim = "";

    void Start()
    {
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");

            if (foundPlayer != null)
                player = foundPlayer.transform;
        }

        anim = GetComponentInChildren<Animator>();

        if (movementAudioSource != null)
        {
            movementAudioSource.clip = Footsteps;
            movementAudioSource.loop = true;
        }

        if (player != null)
        {
            targetX = Mathf.Lerp(transform.position.x, player.position.x, 0.25f);
        }
        else
        {
            targetX = transform.position.x;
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
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");

            if (foundPlayer != null)
                player = foundPlayer.transform;
            else
                return;
        }

        Vector3 targetPosition = new Vector3(
            targetX,
            transform.position.y,
            -13f
        );

        // MOVING STAGE
        if (!reachedPosition)
        {
            PlayAnim("BattleWalkForward");

            if (movementAudioSource != null && !movementAudioSource.isPlaying)
            {
                movementAudioSource.Play();
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, targetPosition) <= 0.05f)
            {
                reachedPosition = true;
                attackTimer = 0f;

                if (movementAudioSource != null && movementAudioSource.isPlaying)
                {
                    movementAudioSource.Stop();
                }

                PlayAnim("Idle01");
            }

            return;
        }

        if (isAttacking)
            return;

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

        PlayAnim("Attack03Start");

        yield return new WaitForSeconds(attackStartTime);

        if (attackAudioSource != null && MagicSpell != null)
        {
            attackAudioSource.PlayOneShot(MagicSpell);
        }

        ShootProjectile();

        PlayAnim("Attack03Maintain");

        yield return new WaitForSeconds(attackMaintainTime);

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
                Debug.Log("player dodged projectile");
            else
                Debug.Log("player took damage from projectile");

            Destroy(gameObject);
        }
    }
}