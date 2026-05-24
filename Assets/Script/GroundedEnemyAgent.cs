using UnityEngine;
using UnityEngine.AI;

public class GroundedEnemyAgent : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public float stoppingDistance = 1.5f;

    [Header("Attack")]
    public float attackCooldown = 2f;
    public float waitBeforeFirstAttack = 1f;

    [Header("Animation")]
    public Animator animator;
    public string idleAnimation = "IdleNormal";
    public string moveAnimation = "BattleWalkForward";
    public string attackAnimation = "Attack01";

    [Header("Audio")]
    public AudioSource movementAudioSource;
    public AudioSource attackAudioSource;
    public AudioClip movementClip;
    public AudioClip attackClip;

    private NavMeshAgent agent;
    private float attackTimer;
    private bool hasReachedPlayer;
    private bool waitingToAttack;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            agent = gameObject.AddComponent<NavMeshAgent>();
        }
    }

    void Start()
    {
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");

            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        agent.speed = moveSpeed;
        agent.stoppingDistance = stoppingDistance;
        agent.updatePosition = true;
        agent.updateRotation = true;

        attackTimer = 0f;
        waitingToAttack = false;

        PlayAnimation(idleAnimation);
    }

    void Update()
    {
        if (player == null || agent == null)
        {
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer > stoppingDistance)
        {
            MoveToPlayer();
            return;
        }

        StopAndAttack();
    }

    void MoveToPlayer()
    {
        hasReachedPlayer = false;
        waitingToAttack = false;
        attackTimer = 0f;

        if (agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }

        PlayAnimation(moveAnimation);

        if (movementAudioSource != null && movementClip != null && !movementAudioSource.isPlaying)
        {
            movementAudioSource.clip = movementClip;
            movementAudioSource.loop = true;
            movementAudioSource.Play();
        }
    }

    void StopAndAttack()
    {
        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }

        if (movementAudioSource != null && movementAudioSource.isPlaying)
        {
            movementAudioSource.Stop();
        }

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

    void PerformAttack()
    {
        PlayAnimation(attackAnimation);

        if (attackAudioSource != null && attackClip != null)
        {
            attackAudioSource.PlayOneShot(attackClip);
        }

        if (DodgeProvider.Dodge)
        {
            Debug.Log("damage blocked from melee");
        }
        else
        {
            Debug.Log("damage taken from melee");
        }
    }

    void PlayAnimation(string animationName)
    {
        if (animator == null || string.IsNullOrEmpty(animationName))
        {
            return;
        }

        animator.Play("Base Layer." + animationName, 0, 0f);
    }
}