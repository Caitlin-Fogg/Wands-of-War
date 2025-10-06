using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GroundsManager : Manager
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        MusicPlayer.Instance.PlayForest();
    }

    // Update is called once per frame
    protected override void Update()
    {

    }
}
