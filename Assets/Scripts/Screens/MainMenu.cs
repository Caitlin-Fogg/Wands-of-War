using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    void Start()
    {
        MusicPlayer.Instance.PlayMainMenu();
        GameMemory.Instance.setWand(-1);
        GameMemory.Instance.setEternalWand(false);
        GameMemory.Instance.setScene(1);
    }

    public void PlayGame()
    {
        Debug.Log("PlayGame clicked!");
        SceneManager.LoadScene(2);
        
    }

    public void QuitGame()
    {
        Debug.Log("QuitGame clicked!");
        Application.Quit();
    }
  
}
