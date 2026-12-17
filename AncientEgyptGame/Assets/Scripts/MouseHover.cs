using UnityEngine;
using UnityEngine.InputSystem;

public class MouseHover : MonoBehaviour
{
    public LayerMask interactableLayer;
    public float maxDistance = 5f;

    public GameObject interactText;
    [HideInInspector] public GameObject hoverObject;
    [HideInInspector] public bool hideText;      // set by the obelisk interactor while dragging

    private void Update()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableLayer))
            hoverObject = hit.collider.gameObject;
        else
            hoverObject = null;

        bool show = hoverObject != null && !hideText && !DialogueUI.Blocking && IsInteractable(hoverObject);
        if (interactText != null)
            interactText.SetActive(show);
    }

    // Locked interactables (like the ankh in its cube) show no prompt.
    // Anything else on the layer, such as obelisks, behaves as before.
    private static bool IsInteractable(GameObject obj)
    {
        Interactable i = obj.GetComponentInParent<Interactable>();
        return i == null || i.CanInteract;
    }
}