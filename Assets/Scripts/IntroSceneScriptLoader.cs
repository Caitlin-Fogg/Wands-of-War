using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadGameplayScene(string sceneName)
    {
        // Stop music if its playing
        MusicPlayer music = FindObjectOfType<MusicPlayer>();
        if (music != null)
        {
            Destroy(music.gameObject);
        }

        // Load the  game
        SceneManager.LoadScene(sceneName);
    }
}



