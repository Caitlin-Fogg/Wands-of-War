using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MusicPlayer.Instance.PlayMainMenu();
    }

    // Update is called once per frame
    public void Restart()
    {
        SceneManager.LoadScene(4);
        GameMemory.Instance.setWand(-1);
        GameMemory.Instance.setEternalWand(false);
        GameMemory.Instance.setScene(4);
    }

    public void Retry()
    {
        SceneManager.LoadScene(GameMemory.Instance.getScene());
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(1);
    }
}
