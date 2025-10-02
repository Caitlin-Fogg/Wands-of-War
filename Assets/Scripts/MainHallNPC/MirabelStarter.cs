using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DialogueEditor;

public class MirabelStarter : MonoBehaviour
{
    [SerializeField] private NPCConversation myConversation;

    private void OnTriggerStay(Collider other)
    {

        Debug.Log("Trigger detected with: " + other.name);

        if (other.CompareTag("Player"))
        {
            if (Input.GetKey(KeyCode.E))
            {
                Debug.Log("Interact");
                ConversationManager.Instance.StartConversation(myConversation);
            }
        }

    }
}
