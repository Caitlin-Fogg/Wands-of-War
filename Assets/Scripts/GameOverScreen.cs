using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Restart()
    {
        SceneManager.LoadScene(1);
    }

    public void Retry()
    {

    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
