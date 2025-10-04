using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (SceneManager.GetActiveScene().buildIndex == 4)
        {
            MusicPlayer.Instance.PlayForest();
        }
        else if (SceneManager.GetActiveScene().buildIndex == 6)
        {
            MusicPlayer.Instance.PlayHallway();
        }
            BaseGuardAI.onPlayerDied += OnGameOver;
    }

    void OnEnable()
    {
        
    }

    void OnGameOver()
    {

        SceneManager.LoadScene(0);
    }
}

