using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class GroundSlime : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Jump Movement")]
    public float jumpDistance = 1.2f;
    public float jumpHeight = 0.8f;
    public float jumpDuration = 0.9f;
    public float waitBetweenJumps = 0.7f;

    [Header("Positioning")]
    public float stopDistance = 0.4f;
    public float attackRange = 1.8f;

    [Header("NavMesh Avoidance")]
    public float agentRadius = 0.25f;
    public float agentHeight = 0.8f;
    public float personalOffsetAmount = 0.8f;

    [Header("Attack")]
    public float waitBeforeFirstAttack = 1.5f;
    public float attackCooldown = 2f;

    [Header("External Push / Slow")]
    public float pushResistance = 1f;           // Lower value means easier to push
    public float pushDecaySpeed = 4f;           // How quickly the push force fades
    public float minimumSlowMultiplier = 0.2f;  // Prevents the slime from fully stopping

    [Header("Audio")]
    public AudioSource bounceAudioSource;
    public AudioSource attackAudioSource;

    public AudioClip SlimeBounce;
    public AudioClip SlimeAttack;
    public AudioClip Dodge;

    [Header("Animation")]
    public Animator anim;
    public string idleAnimation = "IdleNormal";
    public string attackAnimation = "Attack01";

    private NavMeshAgent agent;
    private Rigidbody rb;

    private float attackTimer = 0f;
    private bool isJumping = false;
    private bool hasReachedPlayer = false;
    private bool waitingToAttack = false;

    private float personalOffsetX;
    private float personalOffsetZ;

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
                Debug.LogWarning("GroundSlime could not find object tagged Player.");
        }

        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        personalOffsetX = Random.Range(-personalOffsetAmount, personalOffsetAmount);
        personalOffsetZ = Random.Range(-personalOffsetAmount, personalOffsetAmount);

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.RegisterSFXSource(bounceAudioSource);
            SFXManager.Instance.RegisterSFXSource(attackAudioSource);
        }

        if (agent != null)
        {
            agent.updatePosition = false;
            agent.updateRotation = false;

            agent.speed = jumpDistance / jumpDuration;
            agent.stoppingDistance = stopDistance;

            agent.radius = agentRadius;
            agent.height = agentHeight;

            agent.acceleration = 12f;
            agent.angularSpeed = 720f;
            agent.autoBraking = false;

            agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            agent.avoidancePriority = Random.Range(20, 80);
        }

        // Stops physics from fighting the NavMesh and jump movement.
        // Because this is kinematic, normal Rigidbody AddForce will not push it.
        // Push is handled manually by ApplyExternalPush().
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        PlayAnimation(idleAnimation);
    }

    void Update()
    {
        UpdateExternalPush();

        if (player == null || agent == null)
            return;

        Vector3 targetPosition = new Vector3(
            player.position.x + personalOffsetX,
            transform.position.y,
            player.position.z + personalOffsetZ
        );

        targetPosition = GetNearestNavMeshPosition(targetPosition);

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (agent.isOnNavMesh)
        {
            agent.nextPosition = transform.position;
            agent.SetDestination(targetPosition);
        }

        // Move until close enough to attack the actual player.
        // This allows slimes to spread out but still attack.
        if (distanceToPlayer > attackRange)
        {
            hasReachedPlayer = false;
            waitingToAttack = false;
            attackTimer = 0f;

            if (!isJumping)
                StartCoroutine(JumpTowardsTarget(targetPosition));

            return;
        }

        StopAndAttack();
    }

    // Applies external push movement without using Rigidbody physics.
    void UpdateExternalPush()
    {
        if (externalPushVelocity.sqrMagnitude <= 0.001f)
        {
            externalPushVelocity = Vector3.zero;
            return;
        }

        Vector3 nextPosition = transform.position + externalPushVelocity * Time.deltaTime;

        // Keep the slime on the NavMesh after being pushed.
        nextPosition = GetNearestNavMeshPosition(nextPosition);

        transform.position = nextPosition;

        if (agent != null && agent.isOnNavMesh)
            agent.nextPosition = transform.position;

        // Slowly reduce push velocity.
        externalPushVelocity = Vector3.Lerp(
            externalPushVelocity,
            Vector3.zero,
            pushDecaySpeed * Time.deltaTime
        );
    }

    void StopAndAttack()
    {
        if (!hasReachedPlayer)
        {
            hasReachedPlayer = true;
            waitingToAttack = true;
            attackTimer = 0f;

            PlayAnimation(idleAnimation);
        }

        if (waitingToAttack)
        {
            attackTimer += Time.deltaTime;

            if (attackTimer >= waitBeforeFirstAttack)
            {
                waitingToAttack = false;
                attackTimer = attackCooldown;
            }

            return;
        }

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown)
        {
            attackTimer = 0f;
            PerformAttack();
        }
    }

    IEnumerator JumpTowardsTarget(Vector3 targetPosition)
    {
        isJumping = true;

        if (bounceAudioSource != null && SlimeBounce != null)
            bounceAudioSource.PlayOneShot(SlimeBounce);

        Vector3 startPos = transform.position;

        Vector3 direction;

        // Use NavMesh desired velocity when possible so avoidance affects jump direction.
        if (agent != null && agent.isOnNavMesh && agent.desiredVelocity.sqrMagnitude > 0.01f)
        {
            direction = agent.desiredVelocity.normalized;
        }
        else
        {
            direction = (targetPosition - startPos).normalized;
        }

        // Slow affects how far and how quickly the slime jumps.
        float adjustedJumpDistance = jumpDistance * slowMultiplier;
        float adjustedJumpDuration = jumpDuration / Mathf.Max(slowMultiplier, minimumSlowMultiplier);

        Vector3 endPos = startPos + direction * adjustedJumpDistance;

        if (Vector3.Distance(startPos, targetPosition) < adjustedJumpDistance)
            endPos = targetPosition;

        endPos = GetNearestNavMeshPosition(endPos);

        float timer = 0f;

        while (timer < adjustedJumpDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / adjustedJumpDuration;

            Vector3 currentPos = Vector3.Lerp(startPos, endPos, progress);
            currentPos.y += Mathf.Sin(progress * Mathf.PI) * jumpHeight;

            transform.position = currentPos;

            if (agent != null && agent.isOnNavMesh)
                agent.nextPosition = transform.position;

            yield return null;
        }

        transform.position = endPos;

        if (agent != null && agent.isOnNavMesh)
            agent.nextPosition = transform.position;

        float adjustedWait = waitBetweenJumps / Mathf.Max(slowMultiplier, minimumSlowMultiplier);

        yield return new WaitForSeconds(adjustedWait);

        isJumping = false;
    }

    void PerformAttack()
    {
        PlayAnimation(attackAnimation);

        if (DodgeProvider.Dodge)
        {
            if (attackAudioSource != null && Dodge != null)
                attackAudioSource.PlayOneShot(Dodge);

            Debug.Log("damage blocked from blood slime");
        }
        else
        {
            if (attackAudioSource != null && SlimeAttack != null)
                attackAudioSource.PlayOneShot(SlimeAttack);

            PlayerBloodHealth playerHealth = player.GetComponentInParent<PlayerBloodHealth>();

            if (playerHealth != null)
            {
                playerHealth.takeDamage(1);
            }
            else
            {
                Debug.LogWarning("Could not find PlayerBloodHealth on player or parent.");
            }

            Debug.Log("damage taken from blood slime");
        }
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

        Debug.Log("GroundSlime pushed with force: " + finalForce);
    }

    // Called by SpellEnemyTemporaryEffect when slow effect starts.
    public void SetSlowMultiplier(float multiplier)
    {
        slowMultiplier = Mathf.Clamp(multiplier, minimumSlowMultiplier, 1f);

        Debug.Log("GroundSlime slow multiplier: " + slowMultiplier);
    }

    // Called by SpellEnemyTemporaryEffect when slow effect ends.
    public void ResetSlowMultiplier()
    {
        slowMultiplier = 1f;

        Debug.Log("GroundSlime slow reset");
    }

    Vector3 GetNearestNavMeshPosition(Vector3 position)
    {
        NavMeshHit hit;

        if (NavMesh.SamplePosition(position, out hit, 2f, NavMesh.AllAreas))
            return hit.position;

        return position;
    }

    void PlayAnimation(string animationName)
    {
        if (anim == null || string.IsNullOrEmpty(animationName))
            return;

        anim.Play("Base Layer." + animationName, 0, 0f);
    }
}