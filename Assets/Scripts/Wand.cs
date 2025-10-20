using UnityEngine;

public class Wand : MonoBehaviour
{
    public bool eternalWand = false;
    public int wandType;
    private bool isPickedUp = false;
    public Transform playerHand;
    private float rotationSpeed = 50f;
    private float floatAmplititude = 0.1f;
    private float floatSpeed = 1f;
    private Vector3 startPos;

    private static Wand current;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        //pick up wand if the scene starts with a wand
        if (GameMemory.Instance.getWand() == this.wandType)
        {
            this.PickUp();
        }
    }

    // Update is called once per frame
    void Update()
    {
        //rotate when not picked up.
        if (!isPickedUp)
        {
            //rotate
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);

            //float up and down
            float targetPos = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplititude;
            transform.position = new Vector3(transform.position.x, targetPos, transform.position.z);
        }
        else
        {
            //rotate around players head
            transform.RotateAround(transform.parent.position,Vector3.up, rotationSpeed * Time.deltaTime);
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
        transform.localPosition = new Vector3(0.7f,0f,0f);
        //transform.Rotate

        GameMemory.Instance.setWand(wandType);
        GameMemory.Instance.setEternalWand(eternalWand);
        isPickedUp=true;
        current = this;
    }

    void ReturnToPos()
    {
        transform.SetParent(null);
        transform.position = startPos;
        isPickedUp = false;
        GameMemory.Instance.setWand(-1);
        GameMemory.Instance.setEternalWand(false);
        if (current == this)
        {
            current = null;
        }
    }
}
