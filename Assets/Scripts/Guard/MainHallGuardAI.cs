using UnityEngine;

public class MainHallGuardAI : BaseGuardAI
{
    [Header("Suspicion Link")]
    public SusBar suspicionBar;

    private bool playerTooClose = false; // flag to check if player is too close to a guard

    protected override void Patrol()
    {
        // Stationary guard does not move when patrolling
        if (agent != null && agent.isOnNavMesh)
            agent.isStopped = true;

        // If the player walks up to guards it increases their suspicion
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            if (!playerTooClose)
            {
                if (suspicionBar != null)
                    suspicionBar.plusTwo(); // use SusBar method to update UI
                playerTooClose = true; // prevent further increments until player leaves
            }
        }
        else
        {
            // Reset flag when player leaves attack range
            playerTooClose = false;
        }

    }

    protected override void Chase()
    {
        if (!agent.isOnNavMesh) return;

        agent.isStopped = false;
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
        //MusicPlayer.Instance.PlayGuardTrigger();


    }

    protected override void Update()
    {
        if (player == null) return;

        // Only enter chase state if suspicion is full and not currently attacking
        if (suspicionBar != null && suspicionBar.currentSus >= suspicionBar.maxSus
            && currentState != GuardState.Attacking)
        {
            currentState = GuardState.Chasing;
        }
        // Only patrolling if not chasing or attacking
        else if (currentState != GuardState.Chasing && currentState != GuardState.Attacking)
        {
            currentState = GuardState.Patrolling;
        }

        // Execute behavior
        switch (currentState)
        {
            case GuardState.Patrolling:
                Patrol();
                break;
            case GuardState.Chasing:
                Chase();
                // Switch to attacking if close enough
                if (Vector3.Distance(transform.position, player.position) <= attackRange)
                {
                    currentState = GuardState.Attacking;
                }
                break;
            case GuardState.Attacking:
                Attack();
                if (Vector3.Distance(transform.position, player.position) > attackRange)
                {
                    currentState = GuardState.Chasing;
                }
                break;
        }

        UpdateAnimations();
    }

}
