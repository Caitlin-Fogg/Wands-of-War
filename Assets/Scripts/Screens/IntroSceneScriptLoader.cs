using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    void Start()
    {
        
    }
    public void LoadGameplayScene(string sceneName)
    {
        // Load the  game
        SceneManager.LoadScene(sceneName);
    }
}



