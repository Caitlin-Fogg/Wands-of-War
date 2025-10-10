using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GroundsManager : Manager
{
    public Transform player;
    public Transform castle;
    public Door villageDoor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        MusicPlayer.Instance.PlayForest();
        
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (player == null) return;
        //loads Main Hall scene if player walks through castle gates
        if (Vector3.Distance(castle.position, player.position) <= 25f)
        {
            SceneManager.LoadScene(5);
        }

        //load an end scene if player return to village with a wand
        if (villageDoor.getOpen())
        {
            if (GameMemory.Instance.getEternalWand())
            {
                //load win scene
                SceneManager.LoadScene(9);
            }
            else if (GameMemory.Instance.getWand())
            {
                //load lose scene
                SceneManager.LoadScene(10);
            }
                
        }
    }
}
