using UnityEngine;
using DialogueEditor;

public class MirabelStarter : MonoBehaviour
{
    [SerializeField] private NPCConversation myConversation;

    private void OnTriggerStay(Collider other)
    {
        // Debug log like your original code
        Debug.Log("Trigger detected with: " + other.name);

        if (other.CompareTag("Player"))
        {
            // Use GetKeyDown so it fires once instead of every frame while holding E
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("Interact with: " + gameObject.name);

                if (myConversation == null)
                {
                    Debug.LogError("No conversation assigned to " + gameObject.name);
                    return;
                }

                if (!ConversationManager.Instance.IsConversationActive)
                {
                    Debug.Log("Starting conversation: " + myConversation.name);
                    ConversationManager.Instance.StartConversation(myConversation);
                }
                else
                {
                    Debug.Log("Conversation already active, ignoring input.");
                }
            }
        }
    }
}
