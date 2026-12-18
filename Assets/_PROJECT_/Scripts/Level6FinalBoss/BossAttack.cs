using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BossAttack : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public ParticleSystem gasSpray;
    public BossHealth bossHealth;

    [Header("Arm")]
    public Transform upperArm;
    public Transform hand;

    [Header("Attack Timing")]
    public float aimTime = 2f;
    public float sprayTime = 3f;
    public float recoveryTime = 3f;

    [Header("Movement")]
    public float stoppingDistance = 8f;
    public float turnSpeed = 180f;

    private NavMeshAgent agent;
    private Animator animator;

    private bool fightStarted;
    private bool aiming;
    private bool spraying;

    private Vector3 attackDirection;
    private float armWeight;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    [ContextMenu("Test Attack")]
    public void StartFight()
    {
        if (!Application.isPlaying || fightStarted ||
            bossHealth.isDefeated)
            return;

        fightStarted = true;

        agent.stoppingDistance = stoppingDistance;
        agent.updateRotation = false;

        StartCoroutine(AttackCycle());
    }

    IEnumerator AttackCycle()
    {
        while (!bossHealth.isDefeated)
        {
            // Phase 1: Chase and aim
            aiming = true;
            float timer = 0f;

            while (timer < aimTime && !bossHealth.isDefeated)
            {
                FollowPlayer();

                timer += Time.deltaTime;
                yield return null;
            }

            aiming = false;

            if (agent.enabled && agent.isOnNavMesh)
                agent.isStopped = true;

            if (bossHealth.isDefeated)
                break;

            // Phase 2: Spray
            attackDirection =
                (player.position - gasSpray.transform.position).normalized;

            spraying = true;
            gasSpray.transform.rotation =
                Quaternion.LookRotation(attackDirection);

            gasSpray.Play();

            timer = 0f;

            while (timer < sprayTime && !bossHealth.isDefeated)
            {
                FollowPlayer();

                timer += Time.deltaTime;
                yield return null;
            }

            spraying = false;
            gasSpray.Stop();

            // Phase 3: Recover
            // Phase 3: Recover
            if (agent.enabled && agent.isOnNavMesh)
                agent.isStopped = true;

            yield return new WaitForSeconds(recoveryTime);
        }

        aiming = false;
        spraying = false;

        gasSpray.Stop();

        if (agent.enabled && agent.isOnNavMesh)
            agent.isStopped = true;

        fightStarted = false;
    }

    void FollowPlayer()
    {
        Vector3 target = player.position;
        target.y = transform.position.y;

        if (agent.enabled && agent.isOnNavMesh)
        {
            if (NavMesh.SamplePosition(
                target, out NavMeshHit hit, 5f, agent.areaMask))
            {
                agent.isStopped = false;
                agent.SetDestination(hit.position);
            }
            else
            {
                agent.isStopped = true;
            }
        }

        Vector3 direction = target - transform.position;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.LookRotation(direction),
                turnSpeed * Time.deltaTime
            );
        }
    }

   void LateUpdate()
    {
        if (!fightStarted || bossHealth.isDefeated)
            return;

        animator.SetFloat("Speed",
            agent.velocity.magnitude / Mathf.Max(agent.speed, 0.01f));

        armWeight = Mathf.MoveTowards(
            armWeight,
            aiming || spraying ? 1f : 0f,
            Time.deltaTime * 3f
        );

        if (armWeight <= 0)
            return;

        // Aim the arm from the shoulder instead of the bottle
        Vector3 targetDirection =
            player.position - upperArm.position;

        Vector3 armDirection =
            hand.position - upperArm.position;

        if (targetDirection.sqrMagnitude > 0.01f &&
            armDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.FromToRotation(
                    armDirection,
                    targetDirection
                ) * upperArm.rotation;

            upperArm.rotation = Quaternion.Slerp(
                upperArm.rotation,
                targetRotation,
                armWeight
            );
        }

        // Aim the gas AFTER moving the arm
        attackDirection =
            player.position - gasSpray.transform.position;

        if (attackDirection.sqrMagnitude > 0.01f)
        {
            gasSpray.transform.rotation =
                Quaternion.LookRotation(attackDirection);
        }
    }

    public void StopFight()
    {
        StopAllCoroutines();

        fightStarted = false;
        aiming = false;
        spraying = false;
        armWeight = 0f;

        gasSpray.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        if (agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        if (animator != null && animator.enabled)
        {
            animator.SetFloat("Speed", 0f);
        }
    }
}