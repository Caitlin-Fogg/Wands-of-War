using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HallManager : Manager
{
    public Transform exitDoor;
    public Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        MusicPlayer.Instance.PlayMainHall();
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (Vector3.Distance(exitDoor.position, player.position) <= 4f)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                SceneManager.LoadScene(7);
            }
        }
    }
}
