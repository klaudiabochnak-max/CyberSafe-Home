using UnityEngine;
using TMPro;

public class ClickPromptController : MonoBehaviour
{
    public TMP_Text prompt;
    public float checkDistance = 10f;

   
    public LayerMask clickableMask;

    void Update()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, checkDistance, clickableMask))
        {
            if (hit.collider.GetComponent<GOInteraction>() != null)
            {
                prompt.gameObject.SetActive(true);
                return;
            }
        }

        prompt.gameObject.SetActive(false);
    }
}