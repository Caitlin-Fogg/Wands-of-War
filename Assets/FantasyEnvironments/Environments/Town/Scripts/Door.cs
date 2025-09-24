using UnityEngine;

public class Door : MonoBehaviour
{
    public Animator anim;

    void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Press Enter (Return or Keypad Enter) to toggle door
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            bool isOpen = anim.GetBool("DoorOpen");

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
    }
}
