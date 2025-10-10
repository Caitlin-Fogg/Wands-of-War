using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    void Start()
    {
        MusicPlayer.Instance.PlayMainMenu();
    }
    public void LoadGameplayScene(string sceneName)
    {
        // Load the  game
        SceneManager.LoadScene(sceneName);
    }
}



