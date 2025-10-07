using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GroundsManager : Manager
{
    public Transform player;
    public Transform castle;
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
        if (Vector3.Distance(castle.position, player.position) <= 30f)
        {
            SceneManager.LoadScene(5);
        }
    }
}
