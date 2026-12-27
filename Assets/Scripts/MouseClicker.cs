using UnityEngine;
using UnityEngine.InputSystem;

public class MouseClicker : MonoBehaviour
{
    [SerializeField]
    private Camera m_Camera;

    private bool mousePress = false;


    public LayerMask clickableMask;
    public float clickDistance = 10f;

    void Awake()
    {
        m_Camera = Camera.main;
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse.leftButton.wasPressedThisFrame)
        {
            mousePress = true;
        }
    }

    void FixedUpdate()
    {
        if (mousePress)
        {
            mousePress = false;

            Mouse mouse = Mouse.current;
            Vector3 mousePosition = mouse.position.ReadValue();
            Ray ray = m_Camera.ScreenPointToRay(mousePosition);

           
            if (Physics.Raycast(ray, out RaycastHit hit, clickDistance, clickableMask))
            {
                Debug.Log("Clicked on: " + hit.collider.gameObject.name);

                GOInteraction aGOI = hit.collider.gameObject.GetComponent<GOInteraction>();
                if (aGOI)
                {
                    aGOI.Interaction = true;
                }
            }
        }
    }
}