using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public bool interactionEnabled = true;

    public bool CanInteract => interactionEnabled;

    // Hook these up to a UnityEvent to lock/unlock something
    public void EnableInteraction() { interactionEnabled = true; }
    public void DisableInteraction() { interactionEnabled = false; }

    public abstract void Interact();
}