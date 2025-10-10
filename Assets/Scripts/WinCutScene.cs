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
        MusicPlayer.Instance.PlayWinCutScene();
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        
        SceneManager.LoadScene(creditsSceneName);
    }
}

