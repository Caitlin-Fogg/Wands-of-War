using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class IntroTextTyper : MonoBehaviour
{
    public TextMeshProUGUI introTextUI;
    [TextArea] public string fullText;
    public float delay = 0.05f; // speed
    public Button continueButton;

    void Start()
    {
        introTextUI.text = "";
        continueButton.gameObject.SetActive(false);
        StartCoroutine(TypeLetters());
        MusicPlayer.Instance.PlayMainMenu();
    }

    IEnumerator TypeLetters()
    {
        foreach (char letter in fullText)
        {
            introTextUI.text += letter;
            yield return new WaitForSeconds(delay);
        }

        // Show buttonn when writing stops
        continueButton.gameObject.SetActive(true);
    }
}



