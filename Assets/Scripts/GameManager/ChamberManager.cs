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
    public Transform portal;
    private bool escapeStart = false;
    public GameObject userPrompt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        MusicPlayer.Instance.PlayHallway();
        GameMemory.Instance.setWand(false); //ensures that player does not have wand even if they retry the level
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
            if (!escapeStart)
            {
                MusicPlayer.Instance.PlayEscape();
                escapeStart = true;
            }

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

        //use portal, can only escape with the correct wand
        if (Vector3.Distance(portal.position, player.position) <= 1f)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                if (GameMemory.Instance.getEternalWand())
                {
                    SceneManager.LoadScene(9);
                }
                else if (GameMemory.Instance.getWand())
                {
                    //display incorrect wand
                }
                else
                {
                    //display select a wand
                }
                
            }
            
        }
    }
}
