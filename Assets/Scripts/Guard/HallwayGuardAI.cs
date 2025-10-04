using UnityEngine;
using UnityEngine.AI;

public class HallwayGuardAI : BaseGuardAI
{
    [Header("Waypoint Settings")]
    public Transform[] waypoints;
    private Transform currentTarget;

    protected override void Awake()
    {
        base.Awake();

        if (waypoints.Length > 0)
        {
            // Pick an initial random waypoint
            currentTarget = waypoints[Random.Range(0, waypoints.Length)];
            agent.SetDestination(currentTarget.position);
        }
    }

    protected override void Patrol()
    {
        if (!agent.isOnNavMesh || waypoints.Length == 0) return;

        agent.isStopped = false;
        agent.speed = patrolSpeed;

        // If we’ve reached the current waypoint: choose a new random one
        if (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance)
        {
            currentTarget = waypoints[Random.Range(0, waypoints.Length)];
            agent.SetDestination(currentTarget.position);
        }
    }
}
