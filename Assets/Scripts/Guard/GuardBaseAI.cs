using System;
using UnityEngine;
using UnityEngine.AI;

public abstract class BaseGuardAI : MonoBehaviour
{
    public static event Action onPlayerDied;
    public enum GuardState { Patrolling, Chasing, Attacking }
    protected GuardState currentState = GuardState.Patrolling;

    [Header("References")]
    public Transform player;   // must assign manually in Inspector
    protected NavMeshAgent agent;
    protected Animator animator;

    [Header("Stats")]
    public float detectionRange = 8f;
    public float attackRange = 2.5f;
    public float patrolSpeed = 2f;
    public float chaseSpeed = 7f;
    public float attackCooldown = 1.5f;

    private float lastAttackTime = -999f;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    protected virtual void Update()
    {
        if (player == null) return;  // Guard won't do anything until player is assigned

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Decide state
        if (distanceToPlayer <= attackRange)
            currentState = GuardState.Attacking;
        else if (distanceToPlayer <= detectionRange)
            currentState = GuardState.Chasing;
        else
            currentState = GuardState.Patrolling;

        //if player has wand, all guards chase player
        if (GameMemory.Instance.getWand()>0 && currentState==GuardState.Patrolling)
        {
            currentState = GuardState.Chasing;
        }
        // Execute behavior
        switch (currentState)
        {
            case GuardState.Patrolling:
                Patrol();
                break;
            case GuardState.Chasing:
                Chase();
                break;
            case GuardState.Attacking:
                Attack();
                break;
        }

        UpdateAnimations();
    }

    protected abstract void Patrol();

    protected virtual void Chase()
    {
        if (!agent.isOnNavMesh) return;

        agent.isStopped = false;
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
        MusicPlayer.Instance.PlayGuardTrigger();
    }

    protected virtual void Attack()
    {
        if (!agent.isOnNavMesh) return;

        agent.isStopped = true;
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            animator.SetTrigger("attack");
            lastAttackTime = Time.time;
            StartCoroutine(LoadPlayerDied());
            
        }
    }

    private System.Collections.IEnumerator LoadPlayerDied()
    {
        //delay for animation, check player is still in range after attack
        yield return new WaitForSeconds(1.5f);
        if (Vector3.Distance(transform.position, player.position) <= attackRange)
        {
            MusicPlayer.Instance.PlayGuardAttack();
            onPlayerDied?.Invoke();
        }
    }

    protected void UpdateAnimations()
    {
        if (animator != null && agent.isOnNavMesh)
        {
            float speedPercent = agent.velocity.magnitude;
            animator.SetFloat("speed", speedPercent);
        }
    }
}
