using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class WizardAttacker : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 3f;
    public float damage = 10f;
    public float health = 100f;

    [Header("Target")]
    public Transform player;

    [Header("Movement")]
    public float stopDistance = 8f;
    public float personalOffsetAmount = 1.5f;
    public float attackRange = 8f;

    [Header("Projectile")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 5f;

    [Header("Attack")]
    public float attackCooldown = 4f;
    public float attackStartTime = 0.8f;
    public float attackMaintainTime = 1f;

    [Header("Audio")]
    public AudioSource movementAudioSource;
    public AudioSource attackAudioSource;

    public AudioClip Footsteps;
    public AudioClip MagicSpell;

    private NavMeshAgent agent;
    private Rigidbody rb;

    private float attackTimer = 0f;
    private float personalOffsetX;
    private float personalOffsetZ;

    private bool isAttacking = false;

    private Animator anim;
    private string currentAnim = "";

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
            agent = gameObject.AddComponent<NavMeshAgent>();

        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        FindPlayerAgain();

        anim = GetComponentInChildren<Animator>();

        personalOffsetX = Random.Range(-personalOffsetAmount, personalOffsetAmount);
        personalOffsetZ = Random.Range(-personalOffsetAmount, personalOffsetAmount);

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.RegisterSFXSource(movementAudioSource);
            SFXManager.Instance.RegisterSFXSource(attackAudioSource);
        }

        if (movementAudioSource != null)
        {
            movementAudioSource.clip = Footsteps;
            movementAudioSource.loop = true;
        }

        if (projectilePrefab != null)
        {
            projectilePrefab.SetActive(false);
        }

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.stoppingDistance = stopDistance;

            agent.radius = 0.25f;
            agent.height = 1.8f;

            agent.acceleration = 12f;
            agent.angularSpeed = 720f;
            agent.autoBraking = false;

            agent.updatePosition = true;
            agent.updateRotation = true;

            agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            agent.avoidancePriority = Random.Range(20, 80);
        }

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        PlayAnim("BattleWalkForward");
    }

    void Update()
    {
        if (player == null)
        {
            FindPlayerAgain();
            return;
        }

        if (agent == null)
            return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer > attackRange)
        {
            MoveTowardsPlayer();
            return;
        }

        StopAndAttack();
    }

    void MoveTowardsPlayer()
    {
        if (isAttacking)
            return;

        PlayAnim("BattleWalkForward");

        if (movementAudioSource != null && Footsteps != null && !movementAudioSource.isPlaying)
        {
            movementAudioSource.clip = Footsteps;
            movementAudioSource.loop = true;
            movementAudioSource.Play();
        }

        Vector3 targetPosition = new Vector3(
            player.position.x + personalOffsetX,
            transform.position.y,
            player.position.z + personalOffsetZ
        );

        targetPosition = GetNearestNavMeshPosition(targetPosition);

        if (agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(targetPosition);
        }
    }

    void StopAndAttack()
    {
        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        if (movementAudioSource != null && movementAudioSource.isPlaying)
        {
            movementAudioSource.Stop();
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

        WizardProjectile projectileScript = projectileClone.GetComponent<WizardProjectile>();

        if (projectileScript == null)
        {
            projectileScript = projectileClone.AddComponent<WizardProjectile>();
        }

        projectileScript.player = player;
        projectileScript.speed = projectileSpeed;
        projectileScript.damage = 1;
    }

    void FindPlayerAgain()
    {
        GameObject foundPlayer = GameObject.FindWithTag("Player");

        if (foundPlayer != null)
        {
            player = foundPlayer.transform;
        }
    }

    Vector3 GetNearestNavMeshPosition(Vector3 position)
    {
        NavMeshHit hit;

        if (NavMesh.SamplePosition(position, out hit, 2f, NavMesh.AllAreas))
            return hit.position;

        return position;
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
