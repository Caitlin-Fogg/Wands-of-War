using UnityEngine;
using TMPro; // if using TextMeshPro

public class NPCInteractionPrompt : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TMP_Text promptText; // Assign your text from HintCanvas

    private bool playerInRange = false;

    private void Start()
    {
        promptText.color = Color.white;
        if (promptText != null)
            promptText.gameObject.SetActive(false); // hide by default
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (promptText != null)
                promptText.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (promptText != null)
                promptText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        promptText.color = Color.white;
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // Player pressed E while in range
            Debug.Log("Interacted with NPC!");
            // Trigger dialogue or other interaction here
        }
    }
}
