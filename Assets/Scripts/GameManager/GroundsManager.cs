using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using KinematicCharacterController;
using TMPro;

public class GroundsManager : Manager
{
    public Transform player;
    public Transform castle;
    public Door villageDoor;
    public Transform startTarget;
    public TextMeshProUGUI castleHint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        //if player comes from the hallways then start outside castle
        if (GameMemory.Instance.getScene() == 8)
        {
            newStartPos();
        }
        base.Start();
        MusicPlayer.Instance.PlayForest();
        castleHint.gameObject.SetActive(false);
    }

    private void newStartPos()
    {
        if (startTarget == null || player == null)
        {
            return;
        }

        var motor = player.gameObject.GetComponentInChildren<KinematicCharacterMotor>();
        if (motor == null)
        {
            return;
        }

        // Safely teleport using KCC
        motor.SetPositionAndRotation(startTarget.position, startTarget.rotation);
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (player == null) return;
        
        //player cannot re-enter castle
        castleHint.gameObject.SetActive(false);
        if (Vector3.Distance(castle.position, player.position) <= 30f)
        {
            if (GameMemory.Instance.getScene() == 8)
            {
                castleHint.gameObject.SetActive(true);
            }
            else
            {
                //loads Main Hall scene if player walks through castle gates
                SceneManager.LoadScene(5);
            }
        }

        //load an end scene if player return to village with a wand
        if (villageDoor.getOpen())
        {
            if (GameMemory.Instance.getEternalWand())
            {
                //load win scene
                SceneManager.LoadScene(9);
            }
            else if (GameMemory.Instance.getWand()>0)
            {
                //load lose scene
                SceneManager.LoadScene(10);
            }
                
        }
    }
}
