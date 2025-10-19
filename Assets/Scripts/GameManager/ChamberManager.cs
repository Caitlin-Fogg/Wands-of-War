using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ChamberManager : Manager
{
    public Door COMRDoor;
    public Door OutsideDoor;
    public Door DeathDoor;
    public Transform player;
    public Transform outsidePlane;
    public Transform portal;
    private bool escapeStart = false;
    public TextMeshProUGUI portalHint;
    public float hintCooldown = 1.5f;
    private float lastHintTime = -999f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        MusicPlayer.Instance.PlayHallway();
        GameMemory.Instance.setWand(-1); //ensures that player does not have wand even if they retry the level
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
        if (GameMemory.Instance.getWand()>0)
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

        //use portal, can only escape with the correct wand
        if (Vector3.Distance(portal.position, player.position) <= 2.5f)
        {
            if (Time.time - lastHintTime >= hintCooldown)
            {
                portalHint.text = "Press Enter to use the portal";
            }

            if (!portalHint.gameObject.activeSelf)
            {
                portalHint.gameObject.SetActive(true);
            }

            if (Input.GetKeyDown(KeyCode.Return))
            {
                if (GameMemory.Instance.getEternalWand())
                {
                    SceneManager.LoadScene(9);
                }
                else if (GameMemory.Instance.getWand() > 0)
                {
                    //display incorrect wand
                    portalHint.text = "Incorrect wand, cannot use portal";
                    lastHintTime = Time.time;
                }
                else
                {
                    //display select a wand
                    portalHint.text = "Select a wand to use the portal";
                    lastHintTime = Time.time;
                }
                
            }
            
        }
        else
        {
            if (portalHint.gameObject.activeSelf)
            {
                portalHint.gameObject.SetActive(false);
            }
        }
    }
}
