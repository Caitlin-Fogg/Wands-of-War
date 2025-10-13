using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class IntroTextTyper : MonoBehaviour
{
    public TextMeshProUGUI introTextUI;
    [TextArea] public string fullText;
    public float delay = 0.05f; // speed
    private bool isTyping;
    private Coroutine typingCoroutine;

    void Start()
    {
        MusicPlayer.Instance.PlayMainMenu();
        introTextUI.text = "";
        typingCoroutine = StartCoroutine(TypeLetters());
        MusicPlayer.Instance.PlayMainMenu();
    }

    IEnumerator TypeLetters()
    {
        isTyping = true;

        foreach (char letter in fullText)
        {
            introTextUI.text += letter;
            yield return new WaitForSeconds(delay);
        }

        isTyping = false;
    }

    public void OnContinueClicked(string sceneName)
    {
        if (isTyping)
        {
            //display text
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            introTextUI.text = fullText;
            isTyping = false;
        }
        else
        {
            // Load the  game
            SceneManager.LoadScene(sceneName);
        }
    }

}



