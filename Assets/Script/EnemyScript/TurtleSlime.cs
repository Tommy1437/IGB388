using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class TurtleSlime : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Movement")]
    public float moveSpeed = 2f;

    // NavMesh stopping distance should stay small.
    public float stopDistance = 0.4f;

    // Attack range can be larger so all nearby slimes can attack.
    public float attackRange = 1.8f;

    [Header("NavMesh Avoidance")]
    public float agentRadius = 0.25f;
    public float agentHeight = 0.8f;
    public float personalOffsetAmount = 0.8f;

    [Header("Attack")]
    public float attackDelay = 1.3f;
    public float attackAnimationTime = 1f;

    [Header("External Push / Slow")]
    public float pushResistance = 1f;           // Lower = easier to push
    public float pushDecaySpeed = 4f;           // How quickly push force fades
    public float minimumSlowMultiplier = 0.2f;  // Prevents full stop
    public bool stopAgentWhilePushed = true;    // Prevents NavMeshAgent from instantly fighting push

    [Header("Audio")]
    public AudioSource movementAudioSource;
    public AudioSource attackAudioSource;

    public AudioClip SlimeMoving;
    public AudioClip SlimeAttack;
    public AudioClip Dodge;

    private NavMeshAgent agent;
    private Rigidbody rb;

    private float attackTimer = 0f;
    private bool hasReachedPlayer = false;
    private bool isAttacking = false;
    private bool finishingWalk = false;

    private float personalOffsetX;

    private Animator anim;
    private string currentAnim = "";

    private Vector3 externalPushVelocity = Vector3.zero;
    private float slowMultiplier = 1f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
            agent = gameObject.AddComponent<NavMeshAgent>();

        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");

            if (foundPlayer != null)
                player = foundPlayer.transform;
            else
                Debug.LogWarning("TurtleSlime could not find object tagged Player.");
        }

        anim = GetComponentInChildren<Animator>();

        personalOffsetX = Random.Range(-personalOffsetAmount, personalOffsetAmount);

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.RegisterSFXSource(movementAudioSource);
            SFXManager.Instance.RegisterSFXSource(attackAudioSource);
        }

        if (movementAudioSource != null)
        {
            movementAudioSource.clip = SlimeMoving;
            movementAudioSource.loop = true;
        }

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.stoppingDistance = stopDistance;

            agent.radius = agentRadius;
            agent.height = agentHeight;

            agent.acceleration = 12f;
            agent.angularSpeed = 720f;
            agent.autoBraking = false;

            agent.updatePosition = true;
            agent.updateRotation = true;

            agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            agent.avoidancePriority = Random.Range(20, 80);
        }

        // Prevent Rigidbody physics from fighting the NavMeshAgent.
        // Because this Rigidbody is kinematic, normal AddForce will not push it.
        // External push is handled manually with ApplyExternalPush().
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        PlayAnim("WalkFWD");
    }

    void Update()
    {
        UpdateExternalPush();

        if (player == null || agent == null)
            return;

        Vector3 targetPosition = new Vector3(
            player.position.x + personalOffsetX,
            transform.position.y,
            player.position.z
        );

        targetPosition = GetNearestNavMeshPosition(targetPosition);

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Move until close enough to attack the player.
        if (distanceToPlayer > attackRange)
        {
            MoveTowardsPlayer(targetPosition);
            return;
        }

        StopAndAttack();
    }

    void UpdateExternalPush()
    {
        if (externalPushVelocity.sqrMagnitude <= 0.001f)
        {
            externalPushVelocity = Vector3.zero;
            return;
        }

        if (stopAgentWhilePushed && agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        Vector3 nextPosition = transform.position + externalPushVelocity * Time.deltaTime;

        // Keep pushed enemy on NavMesh.
        nextPosition = GetNearestNavMeshPosition(nextPosition);

        transform.position = nextPosition;

        if (agent != null && agent.isOnNavMesh)
        {
            agent.nextPosition = transform.position;
        }

        externalPushVelocity = Vector3.Lerp(
            externalPushVelocity,
            Vector3.zero,
            pushDecaySpeed * Time.deltaTime
        );
    }

    void MoveTowardsPlayer(Vector3 targetPosition)
    {
        hasReachedPlayer = false;
        attackTimer = 0f;
        isAttacking = false;
        finishingWalk = false;

        PlayAnim("WalkFWD");

        if (movementAudioSource != null && SlimeMoving != null && !movementAudioSource.isPlaying)
        {
            movementAudioSource.clip = SlimeMoving;
            movementAudioSource.loop = true;
            movementAudioSource.Play();
        }

        if (agent.isOnNavMesh)
        {
            agent.isStopped = false;

            // Slow affects NavMeshAgent speed.
            agent.speed = moveSpeed * slowMultiplier;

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

        if (!hasReachedPlayer)
        {
            hasReachedPlayer = true;
            attackTimer = 0f;

            if (!finishingWalk)
                StartCoroutine(FinishWalkThenIdle());

            return;
        }

        if (finishingWalk)
            return;

        if (isAttacking)
            return;

        PlayAnim("IdleBattle");

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackDelay)
        {
            attackTimer = 0f;
            StartCoroutine(AttackRoutine());
        }
    }

    IEnumerator FinishWalkThenIdle()
    {
        finishingWalk = true;

        if (anim != null)
        {
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

            float currentLoopProgress = stateInfo.normalizedTime % 1f;
            float remainingTime = stateInfo.length * (1f - currentLoopProgress);

            yield return new WaitForSeconds(remainingTime);
        }

        finishingWalk = false;

        PlayAnim("IdleBattle");
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;

        PlayAnim("Attack01");

        if (DodgeProvider.Dodge)
        {
            if (attackAudioSource != null && Dodge != null)
            {
                attackAudioSource.PlayOneShot(Dodge);
            }

            Debug.Log("damage blocked from turtle slime");
        }
        else
        {
            if (attackAudioSource != null && SlimeAttack != null)
            {
                attackAudioSource.PlayOneShot(SlimeAttack);
            }

            PlayerBloodHealth playerHealth = player.GetComponent<PlayerBloodHealth>();

            if (playerHealth == null)
                playerHealth = player.GetComponentInParent<PlayerBloodHealth>();

            if (playerHealth != null)
            {
                playerHealth.takeDamage(1);
            }

            Debug.Log("damage taken from turtle slime");
        }

        yield return new WaitForSeconds(attackAnimationTime);

        isAttacking = false;

        PlayAnim("IdleBattle");
    }

    // Called by SpellEnemyTemporaryEffect when Blood Wave hits this enemy.
    public void ApplyExternalPush(Vector3 direction, float force, float duration)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
            return;

        direction.Normalize();

        float finalForce = force / Mathf.Max(pushResistance, 0.01f);

        externalPushVelocity += direction * finalForce;

        Debug.Log("TurtleSlime pushed with force: " + finalForce);
    }

    // Called by SpellEnemyTemporaryEffect when slow starts.
    public void SetSlowMultiplier(float multiplier)
    {
        slowMultiplier = Mathf.Clamp(multiplier, minimumSlowMultiplier, 1f);

        if (agent != null)
        {
            agent.speed = moveSpeed * slowMultiplier;
        }

        Debug.Log("TurtleSlime slow multiplier: " + slowMultiplier);
    }

    // Called by SpellEnemyTemporaryEffect when slow ends.
    public void ResetSlowMultiplier()
    {
        slowMultiplier = 1f;

        if (agent != null)
        {
            agent.speed = moveSpeed;
        }

        Debug.Log("TurtleSlime slow reset");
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

        if (animName != "Attack01" && currentAnim == animName)
            return;

        currentAnim = animName;
        anim.Play("Base Layer." + animName, 0, 0f);
    }
}