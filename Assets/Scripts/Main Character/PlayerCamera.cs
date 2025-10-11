using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private LayerMask wallLayerMask; // Assign walls only
    [SerializeField]
    private float _defaultDistance = 5f,
                          _minDistance = 3f,
                          _maxDistance = 10f,
                          _distanceMovementSharpness = 10f,
                          _rotationSpeed = 10f,
                          _rotationSharpness = 10000f,
                          _followSharpness = 10000f,
                          _minVerticalAngle = -45f,
                          _maxVerticalAngle = 45f,
                          _defaultVerticalAngle = 20f;

    private Transform _followTransform;
    private Vector3 _currentFollowPosition, _planarDirection;
    private float _targetVerticalAngle;
    private float _currentDistance, _targetDistance;

    private bool _canRotate = true; // Controls mouse rotation

    private void Awake()
    {
        _currentDistance = _defaultDistance;
        _targetDistance = _currentDistance;
        _targetVerticalAngle = _defaultVerticalAngle;
        _planarDirection = Vector3.forward;
    }

    /// <summary>
    /// Set the target for the camera to follow
    /// </summary>
    public void SetFollowTransform(Transform t)
    {
        _followTransform = t;
        _currentFollowPosition = t.position;
        _planarDirection = t.forward;

        // Ensure the camera starts near the player
        transform.position = _currentFollowPosition - _planarDirection * _currentDistance;
        transform.rotation = Quaternion.LookRotation(_planarDirection);
    }

    private void OnValidate()
    {
        _defaultDistance = Mathf.Clamp(_defaultDistance, _minDistance, _maxDistance);
        _defaultVerticalAngle = Mathf.Clamp(_defaultVerticalAngle, _minVerticalAngle, _maxVerticalAngle);
    }

    /// <summary>
    /// Stop the camera from rotating with the mouse
    /// </summary>
    public void StopRotation()
    {
        _canRotate = false;
    }

    /// <summary>
    /// Resume camera rotation with the mouse
    /// </summary>
    public void ResumeRotation()
    {
        _canRotate = true;
    }

    private void HandleRotationInput(float deltaTime, Vector3 rotationInput, out Quaternion targetRotation)
    {
        if (_followTransform == null)
        {
            targetRotation = transform.rotation;
            return;
        }

        if (_canRotate)
        {
            // Horizontal rotation
            Quaternion rotationFromInput = Quaternion.Euler(_followTransform.up * (rotationInput.x * _rotationSpeed));
            _planarDirection = rotationFromInput * _planarDirection;
        }

        // Vertical rotation
        if (_canRotate)
        {
            _targetVerticalAngle -= rotationInput.y * _rotationSpeed;
            _targetVerticalAngle = Mathf.Clamp(_targetVerticalAngle, _minVerticalAngle, _maxVerticalAngle);
        }

        Quaternion planarRot = Quaternion.LookRotation(_planarDirection, _followTransform.up);
        Quaternion verticalRot = Quaternion.Euler(_targetVerticalAngle, 0, 0);

        targetRotation = Quaternion.Slerp(transform.rotation, planarRot * verticalRot, _rotationSharpness * deltaTime);
        transform.rotation = targetRotation;
    }

    private void HandlePosition(float deltaTime, float zoomInput, Quaternion targetRotation)
    {
        _targetDistance += zoomInput * _distanceMovementSharpness;
        _targetDistance = Mathf.Clamp(_targetDistance, _minDistance, _maxDistance);

        _currentFollowPosition = Vector3.Lerp(_currentFollowPosition, _followTransform.position,
            1f - Mathf.Exp(-_followSharpness * deltaTime));

        Vector3 desiredPosition = _currentFollowPosition - ((targetRotation * Vector3.forward) * _currentDistance);

        // Check collisions with walls
        if (Physics.Linecast(_currentFollowPosition, desiredPosition, out RaycastHit hit, wallLayerMask))
        {
            desiredPosition = hit.point + hit.normal * 0.2f;
        }

        _currentDistance = Mathf.Lerp(_currentDistance, _targetDistance,
            1 - Mathf.Exp(-_distanceMovementSharpness * deltaTime));

        transform.position = desiredPosition;
    }

    /// <summary>
    /// Call this every frame to update camera movement
    /// </summary>
    public void UpdateWithInput(float deltaTime, float zoomInput, Vector3 rotationInput)
    {
        if (_followTransform == null) return;

        HandleRotationInput(deltaTime, rotationInput, out Quaternion targetRotation);
        HandlePosition(deltaTime, zoomInput, targetRotation);
    }
}
