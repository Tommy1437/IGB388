using UnityEngine;
using System.Collections;

public class BoneSlime : MonoBehaviour
{
    public Transform player;

    public float moveSpeed = 2f;
    public float meleeZPosition = -2.5f;
    public float stopDistance = 1f;

    public float attackDelay = 1.3f;
    public float attackAnimationTime = 1f;

    public AudioSource movementAudioSource;
    public AudioSource attackAudioSource;

    public AudioClip SlimeMoving;
    public AudioClip SlimeAttack;
    public AudioClip Dodge;

    private float attackTimer = 0f;
    private bool hasReachedPlayer = false;
    private bool isAttacking = false;
    private bool finishingWalk = false;

    private Animator anim;
    private string currentAnim = "";


//variables set... can adjust.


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
            movementAudioSource.clip = SlimeMoving;
            movementAudioSource.loop = true;
        }

        PlayAnim("WalkFWD");
    }

    void Update()
    {
        if (player == null)
            return;

        Vector3 targetPosition = new Vector3(
            player.position.x,
            transform.position.y,
            meleeZPosition
        );

        float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

        // walking / slime moving to player (across floor)
        if (distanceToTarget > stopDistance)
        {
            hasReachedPlayer = false;
            attackTimer = 0f;
            isAttacking = false;
            finishingWalk = false;

            PlayAnim("WalkFWD");

            if (movementAudioSource != null && !movementAudioSource.isPlaying)
            {
                movementAudioSource.Play();
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            return;
        }

        // stopping audio when movement stops.
        if (movementAudioSource != null && movementAudioSource.isPlaying)
        {
            movementAudioSource.Stop();
        }

        // starting attack delay
        if (!hasReachedPlayer)
        {
            hasReachedPlayer = true;
            attackTimer = 0f;

            if (!finishingWalk)
                StartCoroutine(FinishWalkThenIdle());

            return;
        }

        // finish walk logic
        if (finishingWalk)
            return;

        // attack is valid
        if (isAttacking)
            return;

        // idle anim now not moving >> attack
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

            Debug.Log("damage blocked from bone slime");
        }
        else
        {
            if (attackAudioSource != null && SlimeAttack != null)
            {
                attackAudioSource.PlayOneShot(SlimeAttack);
            }

            Debug.Log("damage taken from bone slime");
        }

        yield return new WaitForSeconds(attackAnimationTime);

        isAttacking = false;

        PlayAnim("IdleBattle");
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