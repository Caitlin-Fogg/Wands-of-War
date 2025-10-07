using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChamberManager : Manager
{
    public Door COMRDoor;
    public Door OutsideDoor;
    public Door DeathDoor;
    public Door HallDoor;
    public Transform player;
    public Transform outsidePlane;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        MusicPlayer.Instance.PlayHallway();
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (player == null) return;

        //game over if player falls out of hallway
        if (player.position.y < -50)
        {
            base.OnGameOver();
        }

        //chamber door stays open when player has wand, allows guards to access chamber
        if (GameMemory.Instance.getWand())
        {
            if (COMRDoor != null)
            {
                if (!COMRDoor.getOpen())
                {
                    COMRDoor.doorAnim();
                }
            }
        }

        //loads grounds scene if player walks out through the outside door
        if (Vector3.Distance(outsidePlane.position, player.position)<=4f)
        {
            SceneManager.LoadScene(4);
        }

        //loads Main Hall scene if player walks out through the Main hall door
        //will sort out once main hall scene is complete
    }
}
