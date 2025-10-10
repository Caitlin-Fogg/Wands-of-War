using System;
using UnityEngine;
using UnityEngine.AI;

public class Door : MonoBehaviour
{
    public Animator anim;
    public Transform player;
    public float openRange = 8f;
    public NavMeshObstacle navObstacle;
    public bool canOpen = true;

    void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();

        // Only get the obstacle if the door actually has one
        navObstacle = GetComponent<NavMeshObstacle>();
    }

    void Update()
    {
        if (player == null) return;     // Door won't do anything until player is assigned
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        //player can only open door when within a specific range
        if (distanceToPlayer <= openRange)
        {

            // Press Enter (Return or Keypad Enter) to toggle door
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                doorAnim();
            }
        }
    }

    public void doorAnim()
    {
        bool isOpen = getOpen();

        if (!isOpen)
        {
            anim.SetBool("DoorOpen", true);
            anim.SetBool("DoorClose", false);
        }
        else
        {
            anim.SetBool("DoorOpen", false);
            anim.SetBool("DoorClose", true);
        }

        // Only toggle obstacle if it exists
        if (navObstacle != null)
            navObstacle.enabled = isOpen; // true when closing, false when opening
    }

    public bool getOpen()
    {
        return anim.GetBool("DoorOpen");
    }
}
