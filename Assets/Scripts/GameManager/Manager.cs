using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class Manager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        BaseGuardAI.onPlayerDied += OnGameOver;
        //ensures grand escape always starts from hallways
        if (GameMemory.Instance.getScene() == 8)
        {
            GameMemory.Instance.setScene(8);
        }
        else
        {
            GameMemory.Instance.setScene(SceneManager.GetActiveScene().buildIndex);
        }
        
    }

    // Update is called once per frame
    protected abstract void Update();
    

    protected virtual void OnGameOver()
    {

        SceneManager.LoadScene(0);
    }

}
