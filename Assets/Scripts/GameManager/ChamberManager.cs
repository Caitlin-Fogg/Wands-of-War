using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChamberManager : Manager
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        MusicPlayer.Instance.PlayHallway();
    }

    // Update is called once per frame
    protected override void Update()
    {
        
    }
}
