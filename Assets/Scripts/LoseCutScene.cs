using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class LoseCutScene : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string creditsSceneName = "EndCredits";

    void Start()
    {

        videoPlayer.loopPointReached += OnVideoEnd;
        MusicPlayer.Instance.PlayMainMenu();
    }

    void OnVideoEnd(VideoPlayer vp)
    {

        SceneManager.LoadScene(creditsSceneName);
    }
}
