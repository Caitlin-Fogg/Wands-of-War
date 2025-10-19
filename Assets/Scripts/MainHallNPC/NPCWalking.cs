using UnityEngine;
using UnityEngine.AI;

public class NPCWalking : MonoBehaviour
{
    [Header("Roaming Settings")]
    public float roamRadius = 10f;
    public float roamDelay = 3f;

    // Add these missing fields
    private NavMeshAgent agent;
    private Animator animator;
    private float roamTimer;
    private Vector3 startPosition;

   

    protected void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        // Force placement on NavMesh with better error handling
        ForcePlaceOnNavMesh();
    }

    private void ForcePlaceOnNavMesh()
    {
        // Temporarily disable the agent
        agent.enabled = false;

        // Try to find the nearest NavMesh position
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        {
            transform.position = hit.position;
            startPosition = hit.position;
            Debug.Log($"? NPC placed on NavMesh at: {hit.position}");
        }
        else
        {
            // If no NavMesh found nearby, try at world center or specific coordinates
            Vector3[] fallbackPositions = {
            Vector3.zero,
            new Vector3(0, 0, 0),
            new Vector3(5, 0, 5),
            new Vector3(-5, 0, -5)
        };

            foreach (Vector3 pos in fallbackPositions)
            {
                if (NavMesh.SamplePosition(pos, out NavMeshHit fallbackHit, 10f, NavMesh.AllAreas))
                {
                    transform.position = fallbackHit.position;
                    startPosition = fallbackHit.position;
                    Debug.Log($"? NPC placed on NavMesh at fallback position: {fallbackHit.position}");
                    break;
                }
            }
        }

        // Re-enable the agent
        agent.enabled = true;

        // Final verification
        if (!agent.isOnNavMesh)
        {
            Debug.LogError($"? {gameObject.name} FAILED to place on NavMesh! Please bake NavMesh first.");
            enabled = false; // Disable the script
        }
    }

    protected void Update()
    {
        Walk();
    }
    protected void Walk()
    {
        if (!agent.isOnNavMesh)
        {
            Debug.Log("Not on Nav Mesh");
            return;
        }
       

        agent.isStopped = false;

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