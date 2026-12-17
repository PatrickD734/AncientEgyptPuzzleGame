using UnityEngine;
using UnityEngine.InputSystem;

public class InteractableClicker : MonoBehaviour
{
    public MouseHover hover;

    private void Update()
    {
        if (DialogueUI.Blocking) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame || hover.hoverObject == null) return;

        Interactable target = hover.hoverObject.GetComponentInParent<Interactable>();
        if (target != null && target.CanInteract)
            target.Interact();
    }
}