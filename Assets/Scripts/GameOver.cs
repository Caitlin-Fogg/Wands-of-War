using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BaseGuardAI.onPlayerDied += OnGameOver;
    }

    
    void OnGameOver()
    {
        SceneManager.LoadScene(4);
    }
}

