using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject messagePanel;
    public TMP_Text messageText;

    [Header("Prompt")]
    public TMP_Text promptText;

    void Start()
    {
        if (messagePanel != null)
        {
            messagePanel.SetActive(false);
        }

        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }

        Debug.Log("UIManager initialised");
    }

    public void ShowMessage(string msg)
    {
        if (messagePanel != null)
        {
            messagePanel.SetActive(true);
        }

        if (messageText != null)
        {
            messageText.text = msg;
        }

        Debug.Log("ShowMessage called with: " + msg);
    }

    public void HideMessage()
    {
        if (messagePanel != null)
        {
            messagePanel.SetActive(false);
        }

        Debug.Log("HideMessage called");
    }

    public void ShowPrompt()
    {
        if (promptText != null)
        {
            promptText.gameObject.SetActive(true);
        }

        Debug.Log("ShowPrompt called");
    }

    public void HidePrompt()
    {
        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }

        Debug.Log("HidePrompt called");
    }
}