using System;
using UnityEngine;

public class GuardAI : MonoBehaviour
{
    public static event Action onPlayerDied;

    public Transform[] waypoints;
    public Transform player;
    public float detectionRange = 8f;
    public float attackRange = 2f;

    public float patrolSpeed = 2f; // walking
    public float chaseSpeed = 7f;  // running

    public float attackCooldown = 1.5f;

    private int currentWaypoint = 0;
    private GuardController _controller;
    private Animator _animator;

    private float _lastAttackTime = 0f;

    private enum State { Patrol, Chase, Attack }
    private State _state = State.Patrol;

    void Start()
    {
        _controller = GetComponent<GuardController>();
        _animator = GetComponent<Animator>();
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // --- Decide AI state ---
        if (distanceToPlayer < attackRange)
            _state = State.Attack;
        else if (distanceToPlayer < detectionRange)
            _state = State.Chase;
        else
            _state = State.Patrol;

        Vector3 moveDir = Vector3.zero;
        Quaternion lookRot = transform.rotation;
        float speed = 0f;

        switch (_state)
        {
            case State.Patrol:
                if (waypoints.Length > 0)
                {
                    Transform target = waypoints[currentWaypoint];
                    moveDir = (target.position - transform.position).normalized;
                    lookRot = Quaternion.LookRotation(moveDir);

                    if (Vector3.Distance(transform.position, target.position) < 0.5f)
                        currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
                }
                speed = patrolSpeed;
                break;

            case State.Chase:
                moveDir = (player.position - transform.position).normalized;
                lookRot = Quaternion.LookRotation(moveDir);
                speed = chaseSpeed;
                break;

            case State.Attack:
                moveDir = Vector3.zero;
                lookRot = Quaternion.LookRotation(player.position - transform.position);
                speed = 0f;

                // Only trigger attack if cooldown has passed
                if (Time.time - _lastAttackTime >= attackCooldown)
                {
                    _animator.SetTrigger("attack");  // matches Animator trigger
                    _lastAttackTime = Time.time;
                    onPlayerDied.Invoke();
                }
                break;
        }

        _controller.SetInputs(moveDir, lookRot, speed);
    }
}
