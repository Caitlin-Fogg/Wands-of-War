using UnityEngine;
using KinematicCharacterController;

public class SceneSkipManager : MonoBehaviour
{
    [Header("Scene Shortcuts")]
    [Tooltip("Where the player should be teleported to in this scene.")]
    public Transform teleportTarget;

    [Tooltip("Reference to the main player object")]
    public GameObject player;

    [Header("Shortcut Key")]
    public KeyCode skipKey = KeyCode.Tab;

    void Update()
    {
        if (Input.GetKeyDown(skipKey))
        {
            HandleSkip();
        }
    }

    void HandleSkip()
    {
        if (teleportTarget == null || player == null)
        {
            return;
        }

        var motor = player.GetComponentInChildren<KinematicCharacterMotor>();
        if (motor == null)
        {
            return;
        }

        // Safely teleport using KCC
        motor.SetPositionAndRotation(teleportTarget.position, teleportTarget.rotation);
    }
}
