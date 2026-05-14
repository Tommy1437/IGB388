using UnityEngine;
using System.Collections;

public class BloodSlime : MonoBehaviour
{
    public Transform player;

    public float jumpDistance = 1.2f;
    public float jumpHeight = 0.8f;
    public float jumpDuration = 0.9f;
    public float waitBetweenJumps = 0.7f;

    public float meleeZPosition = -2.5f;
    public float stopDistance = 1f;

    public float waitBeforeFirstAttack = 1.5f;
    public float attackCooldown = 2f;

    public AudioSource bounceAudioSource;
    public AudioSource attackAudioSource;

    public AudioClip SlimeBounce;
    public AudioClip SlimeAttack;
    public AudioClip Dodge;

    private float attackTimer = 0f;
    private bool isJumping = false;
    private bool hasReachedPlayer = false;
    private bool waitingToAttack = false;

    private Animator anim;

    //adjustable varis for bloodslime

    void Start()
    {
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");

            if (foundPlayer != null)
                player = foundPlayer.transform;
        }

        anim = GetComponentInChildren<Animator>();

        if (anim != null)
            anim.Play("IdleNormal", 0, 0f);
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

        // moving towards player (jumping rather than slime walking)
        if (distanceToTarget > stopDistance)
        {
            hasReachedPlayer = false;
            waitingToAttack = false;
            attackTimer = 0f;

            if (!isJumping)
                StartCoroutine(JumpTowardsTarget(targetPosition));

            return;
        }

        // attack timer setup / set to idle
        if (!hasReachedPlayer)
        {
            hasReachedPlayer = true;
            waitingToAttack = true;
            attackTimer = 0f;

            if (anim != null)
                anim.Play("IdleNormal", 0, 0f);
        }

        // delay for attacks (adjustable)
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

        // Attacking logic
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown)
        {
            attackTimer = 0f;

            if (anim != null)
                anim.Play("Base Layer.Attack01", 0, 0f);

            if (DodgeProvider.Dodge)
            {
                if (attackAudioSource != null && Dodge != null)
                    attackAudioSource.PlayOneShot(Dodge);

                Debug.Log("damage blocked from melee");
            }
            else
            {
                if (attackAudioSource != null && SlimeAttack != null)
                    attackAudioSource.PlayOneShot(SlimeAttack);

                Debug.Log("damage taken from melee");
            }
        }
    }

    IEnumerator JumpTowardsTarget(Vector3 targetPosition)
    {
        isJumping = true;

        if (bounceAudioSource != null && SlimeBounce != null)
            bounceAudioSource.PlayOneShot(SlimeBounce);

        Vector3 startPos = transform.position;
        Vector3 direction = (targetPosition - startPos).normalized;

        Vector3 endPos = startPos + direction * jumpDistance;

        if (Vector3.Distance(startPos, targetPosition) < jumpDistance)
            endPos = targetPosition;

        float timer = 0f;

        while (timer < jumpDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / jumpDuration;

            Vector3 currentPos = Vector3.Lerp(startPos, endPos, progress);
            currentPos.y += Mathf.Sin(progress * Mathf.PI) * jumpHeight;

            transform.position = currentPos;

            yield return null;
        }

        transform.position = endPos;

        yield return new WaitForSeconds(waitBetweenJumps);

        isJumping = false;
    }
}