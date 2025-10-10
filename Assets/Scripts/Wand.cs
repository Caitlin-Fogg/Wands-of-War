using UnityEngine;

public class Wand : MonoBehaviour
{
    public bool eternalWand = false;
    private bool isPickedUp = false;
    public Transform playerHand;
    public float rotationSpeed = 50f;
    private Vector3 startPos;

    private static Wand current;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //rotate when not picked up.
        if (!isPickedUp)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        }

        //is player is in range and presses 'E' wand is picked up
        if (Vector3.Distance(transform.position, playerHand.position) <= 2f)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                PickUp();

            }
        }
        
    }

    void PickUp()
    {
        if (!playerHand) return;

        //if player has another wand, return it.
        if (current != null)
        {
            current.ReturnToPos();
        }

        //moves wand to players hand
        transform.SetParent(playerHand);
        transform.localPosition = Vector3.zero;
        //transform.Rotate

        GameMemory.Instance.setWand(true);
        GameMemory.Instance.setEternalWand(eternalWand);
        isPickedUp=true;
        current = this;
    }

    void ReturnToPos()
    {
        transform.SetParent(null);
        transform.position = startPos;
        isPickedUp = false;
        GameMemory.Instance.setWand(false);
        GameMemory.Instance.setEternalWand(false);
        if (current == this)
        {
            current = null;
        }
    }
}
