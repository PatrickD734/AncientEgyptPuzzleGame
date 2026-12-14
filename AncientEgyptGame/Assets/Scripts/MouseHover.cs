using UnityEngine;
using UnityEngine.InputSystem;

public class MouseHover : MonoBehaviour
{
    public LayerMask interactableLayer;
    public float maxDistance = 5f;

    public GameObject interactText;
    [HideInInspector] public GameObject hoverObject;
    [HideInInspector] public bool hideText;      // set by the interactor while dragging

    private void Update()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableLayer))
            hoverObject = hit.collider.gameObject;
        else
            hoverObject = null;

        if (interactText != null)
            interactText.SetActive(hoverObject != null && !hideText);
    }
}