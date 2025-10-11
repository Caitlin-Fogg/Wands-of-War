using UnityEngine;
using UnityEngine.Events; // Needed for UnityEvent
using TMPro; // if using TextMeshPro

public class NPCInteractionPrompt : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TMP_Text promptText; // Assign your text from HintCanvas

    [Header("Events")]
    public UnityEvent OnEnterTrigger;  // Triggered when player enters
    public UnityEvent OnExitTrigger;   // Triggered when player exits

    private bool playerInRange = false;

    private void Start()
    {
        if (promptText != null)
        {
            promptText.color = Color.white;
            promptText.gameObject.SetActive(false); // hide by default
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (promptText != null)
                promptText.gameObject.SetActive(true);

            // Invoke the event
            OnEnterTrigger?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (promptText != null)
                promptText.gameObject.SetActive(false);

            // Invoke the event
            OnExitTrigger?.Invoke();
        }
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Interacted with NPC!");
            // You can also add another UnityEvent here if you want an interaction event
        }
    }
}
