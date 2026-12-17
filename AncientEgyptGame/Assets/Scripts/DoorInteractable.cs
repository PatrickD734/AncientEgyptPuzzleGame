using UnityEngine;
using UnityEngine.Events;

public class DoorInteractable : Interactable
{
    [TextArea(2, 5)] public string[] lines;         // last page should ask "Go through?"
    [TextArea(2, 5)] public string[] endingLines;   // shown on black after choosing Yes
    public UnityEvent onEndingFinished;             // e.g. load a scene or quit

    public override void Interact()
    {
        DialogueUI.Instance.ShowChoice(lines, onYes: () =>
            DialogueUI.Instance.PlayEnding(endingLines, () => onEndingFinished.Invoke()));
    }
}