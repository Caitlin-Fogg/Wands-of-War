using UnityEngine;

[RequireComponent(typeof(GLBMeshDrawer))]
public class CatFollower : MonoBehaviour
{
    [Header("Target to follow")]
    public Transform target;

    [Header("Movement Settings")]
    public float moveSpeed = 10f;        // How fast the cat moves
    public float rotationSpeed = 5f;    // How fast it turns toward the target
    public float followDistance = 1.5f; // Distance to keep from the target

    private GLBMeshDrawer drawer;

    void Start()
    {
        drawer = GetComponent<GLBMeshDrawer>();
        if (target == null)
        {
            Debug.LogWarning($"[{name}] No target assigned for CatFollower!");
        }
    }

    void Update()
    {
        if (target == null) return;

        // Vector from cat to player
        Vector3 direction = target.position - transform.position;
        //direction.y = 0; // Keep horizontal movement only
        float distance = direction.magnitude;

        // Only move if we're farther than followDistance
        if (distance > followDistance)
        {
            // Rotate smoothly toward target
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Move forward continuously
            transform.position += transform.forward * moveSpeed * Time.deltaTime;

            // Optional: advance animation frame in GLBMeshDrawer for walking
            // drawer.AdvanceAnimation(Time.deltaTime);
        }
        else
        {
            // Still rotate to face the target even when stopping
            if (distance > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
    }
}