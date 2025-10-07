using System;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Animator anim;
    public Transform player;
    public float openRange = 8f;

    void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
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
    }

    public bool getOpen()
    {
        return anim.GetBool("DoorOpen");
    }
}
