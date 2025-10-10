using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class PlayCreditsAfterVideo : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string creditsSceneName = "EndCredits"; 

    void Start()
    {
         
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        
        SceneManager.LoadScene(creditsSceneName);
    }
}

