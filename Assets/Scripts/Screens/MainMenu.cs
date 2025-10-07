using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    void Start()
    {
        MusicPlayer.Instance.PlayMainMenu();
    }

    public void PlayGame()
    {
        Debug.Log("PlayGame clicked!");
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
        SceneManager.LoadScene(6);
    }

    public void QuitGame()
    {
        Debug.Log("QuitGame clicked!");
        Application.Quit();
    }
  
}
