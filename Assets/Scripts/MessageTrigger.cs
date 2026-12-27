using UnityEngine;

public class MessageTrigger : MonoBehaviour
{
    public UIManager uiManager;

    [TextArea]
    public string message = "Default message";

    private bool playerInside = false;

    void Start()
    {
        if (uiManager == null)
        {
            Debug.LogWarning("UIManager is not assigned on MessageTrigger attached to: " + gameObject.name);
        }
    }

    void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            if (uiManager != null)
            {
                uiManager.HidePrompt();
                uiManager.ShowMessage(message);
            }

            Debug.Log("Player pressed E inside trigger. Message shown: " + message);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;

            if (uiManager != null)
            {
                uiManager.ShowPrompt();
            }

            Debug.Log("Player entered message trigger on: " + gameObject.name);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;

            if (uiManager != null)
            {
                uiManager.HidePrompt();
                uiManager.HideMessage();
            }

            Debug.Log("Player left message trigger on: " + gameObject.name);
        }
    }
}