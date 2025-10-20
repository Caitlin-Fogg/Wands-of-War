using UnityEngine;
using KinematicCharacterController;

public struct PlayerInputs
{
    public float MoveAxisForward;
    public float MoveAxisRight;
    public Quaternion CameraRotation;
    public bool JumpPressed;
    public bool RunPressed;
}

public class CharacterController : MonoBehaviour, ICharacterController
{
    public bool canRun = true;

    [SerializeField]
    private KinematicCharacterMotor _motor;

    [SerializeField]
    private Vector3 _gravity = new Vector3(0f, -30f, 0f);

    [SerializeField]
    private float walkSpeed = 5f;

    [SerializeField]
    private float runSpeed = 10f;

    //Fallback
    [SerializeField]
    private float _stableMovementSharpness = 15f, _orientationSharpness = 10f;

    [SerializeField]
    private float _jumpSpeed = 10f;

    private Vector3 _moveInputVector, _lookInputVector;
    private bool _jumpRequested;
    private bool _runPressed;

    [Header("Animations")]
    [SerializeField]
    private Animator _animator;

    private void Start()
    {
        _motor.CharacterController = this;
    }

    public void SetInputs(ref PlayerInputs inputs)
    {
        Vector3 moveInputVector = Vector3.ClampMagnitude(new Vector3(inputs.MoveAxisRight, 0f, inputs.MoveAxisForward), 1f);
        Vector3 cameraPlanarDirection = Vector3.ProjectOnPlane(inputs.CameraRotation * Vector3.forward, _motor.CharacterUp).normalized;

        if (cameraPlanarDirection.sqrMagnitude == 0f)
        {
            cameraPlanarDirection = Vector3.ProjectOnPlane(inputs.CameraRotation * Vector3.up, _motor.CharacterUp).normalized;
        }

        Quaternion cameraPlanarRotation = Quaternion.LookRotation(cameraPlanarDirection, _motor.CharacterUp);

        _moveInputVector = cameraPlanarRotation * moveInputVector;
        _lookInputVector = _moveInputVector.normalized;

        if (inputs.JumpPressed)
        {
            _jumpRequested = true;
            _animator.SetTrigger("jump");
        }

        _runPressed = inputs.RunPressed;
    }

    public void UpdateRotation(ref Quaternion currentQuaternion, float deltaTime)
    {
        Vector3 smoothedLookInputDirection = _motor.CharacterForward;

        if (_lookInputVector.sqrMagnitude > 0f && _orientationSharpness > 0f)
        {
            smoothedLookInputDirection = Vector3.Slerp(
                _motor.CharacterForward,
                _lookInputVector,
                1 - Mathf.Exp(-_orientationSharpness * deltaTime)
            ).normalized;
        }

        currentQuaternion = Quaternion.LookRotation(smoothedLookInputDirection, _motor.CharacterUp);
    }


    public void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
    {
        // TODO: implement your movement logic
        if (_motor.GroundingStatus.IsStableOnGround)
        {
            float currentVelocityMagnitude = currentVelocity.magnitude;
            Vector3 effectiveGroundNormal = _motor.GroundingStatus.GroundNormal;

            currentVelocity = _motor.GetDirectionTangentToSurface(currentVelocity, effectiveGroundNormal) * currentVelocityMagnitude;

            Vector3 inputRight = Vector3.Cross(_moveInputVector, _motor.CharacterUp);
            Vector3 reorientedInput = Vector3.Cross(effectiveGroundNormal, inputRight).normalized * _moveInputVector.magnitude;

            // Walk vs Run
            float currentSpeed;
            if (_runPressed && canRun)
            {
                currentSpeed = runSpeed;

            }
            else
            {
                currentSpeed = walkSpeed;
            }

            Vector3 targetMovementVelocity = reorientedInput * currentSpeed;

            currentVelocity = Vector3.Lerp(currentVelocity, targetMovementVelocity, 1f - Mathf.Exp(-_stableMovementSharpness * deltaTime));
        }
        else
        {
            currentVelocity += _gravity * deltaTime;
        }

        if (_jumpRequested)
        {
            if (_motor.GroundingStatus.IsStableOnGround)
            {
                // Reset velocity along the up axis so jump is consistent
                currentVelocity = Vector3.ProjectOnPlane(currentVelocity, _motor.CharacterUp);
                currentVelocity += _motor.CharacterUp * _jumpSpeed;

                _motor.ForceUnground(); // ensures character leaves ground
            }

            _jumpRequested = false; // always reset request
        }

        // Calculate forward direction
        float forwardValue = Vector3.Dot(currentVelocity, _motor.CharacterForward);

        _animator.SetFloat("forward", forwardValue);

    }

    public void BeforeCharacterUpdate(float deltaTime)
    {
        // Called before KCC updates
    }

    public void PostGroundingUpdate(float deltaTime)
    {
        // Called after character is grounded
    }

    public void AfterCharacterUpdate(float deltaTime)
    {
        // Called after KCC updates
    }

    public void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStability)
    {
        // Called when character hits ground
    }

    public void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStability)
    {
        // Called when character collides with something
    }

    public bool IsColliderValidForCollisions(Collider collider)
    {
        return true; // If we don't do this our character won't collide with anything
    }

    public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
    {
        // optional
    }

    public void OnDiscreteCollisionDetected(Collider hitCollider)
    {
        // optional
    }

    public bool IsPlayerRunning()
    {
        return _runPressed;
    }
}
