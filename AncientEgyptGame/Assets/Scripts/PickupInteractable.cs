using UnityEngine;
using UnityEngine.Events;

public class PickupInteractable : Interactable
{
    [TextArea(2, 5)] public string[] lines;   // one entry per page of the text box
    public Sprite image;                      // optional: leave empty for pots
    public UnityEvent onCollected;            // e.g. tell the falcon puzzle a piece was found

    public override void Interact()
    {
        if (lines.Length > 0)
            DialogueUI.Instance.Show(lines, image);

        onCollected.Invoke();
        gameObject.SetActive(false);          // it disappears
    }
}