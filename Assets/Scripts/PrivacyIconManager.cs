using UnityEngine;

public class PrivacyIconManager : MonoBehaviour
{
    public UIManager uiManager;

    [TextArea]
    public string message;

    private GOInteraction goInteraction;
    private bool messageVisible = false;

    void Start()
    {
        goInteraction = GetComponent<GOInteraction>();
    }

    void Update()
    {
        if (goInteraction != null && goInteraction.Interaction)
        {
            goInteraction.Interaction = false;

            if (!messageVisible)
            {
                if (uiManager != null)
                {
                    uiManager.ShowMessage(message);
                    messageVisible = true;
                }
            }
            else
            {
                if (uiManager != null)
                {
                    uiManager.HideMessage();
                    messageVisible = false;
                }
            }
        }
    }
}