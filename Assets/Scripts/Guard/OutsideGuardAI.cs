using UnityEngine;
using UnityEngine.AI;

public class OutsideGuardAI : BaseGuardAI
{
    [Header("Roaming Settings")]
    public float roamRadius = 10f;
    public float roamDelay = 3f;
    private float roamTimer;
    private Vector3 startPosition;

    protected override void Awake()
    {
        base.Awake();
        startPosition = transform.position;
    }

    protected override void Patrol()
    {
        if (!agent.isOnNavMesh) return;

        agent.isStopped = false;
        agent.speed = patrolSpeed;

        roamTimer += Time.deltaTime;

        // Pick a new random destination if agent has no path, reached target, or delay exceeded
        if (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance || roamTimer >= roamDelay)
        {
            Vector3 newPos = GetRandomPoint(startPosition, roamRadius);
            agent.SetDestination(newPos);
            roamTimer = 0f;
        }
    }

    private Vector3 GetRandomPoint(Vector3 center, float radius)
    {
        Vector3 randomPos = center + Random.insideUnitSphere * radius;
        if (NavMesh.SamplePosition(randomPos, out NavMeshHit hit, radius, NavMesh.AllAreas))
            return hit.position;

        return center;
    }
}
