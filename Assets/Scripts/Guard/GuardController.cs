using UnityEngine;
using KinematicCharacterController;

[RequireComponent(typeof(KinematicCharacterMotor))]
[RequireComponent(typeof(Animator))]
public class GuardController : MonoBehaviour, ICharacterController
{
    public KinematicCharacterMotor Motor;

    private Vector3 _moveInput = Vector3.zero;
    private Quaternion _lookRotation = Quaternion.identity;
    private float _speed = 0f;
    private Animator _animator;

    void Awake()
    {
        Motor = GetComponent<KinematicCharacterMotor>();
        Motor.CharacterController = this;
        _animator = GetComponent<Animator>();
    }

    // Called by AI to feed movement
    public void SetInputs(Vector3 moveInput, Quaternion lookRotation, float speed)
    {
        _moveInput = moveInput;
        _lookRotation = lookRotation;
        _speed = speed;

        _animator.SetFloat("speed", _speed); // Blend Tree parameter
    }

    #region ICharacterController Implementation

    public void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
    {
        if (_lookRotation != Quaternion.identity)
            currentRotation = Quaternion.Slerp(currentRotation, _lookRotation, deltaTime * 10f);
    }

    public void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
    {
        currentVelocity = _moveInput * _speed; // Use speed from AI
    }

    public void BeforeCharacterUpdate(float deltaTime) { }
    public void AfterCharacterUpdate(float deltaTime) { }
    public void PostGroundingUpdate(float deltaTime) { }
    public bool IsColliderValidForCollisions(Collider coll) => true;
    public void OnGroundHit(Collider hitCollider, Vector3 normal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport) { }
    public void OnMovementHit(Collider hitCollider, Vector3 normal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport) { }
    public void ProcessHitStabilityReport(Collider hitCollider, Vector3 normal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport) { }


    public void OnDiscreteCollisionDetected(Collider hitCollider)
    {
        // optional
    }
    #endregion
}



