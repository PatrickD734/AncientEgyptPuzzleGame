using UnityEngine;
using UnityEngine.Events;

public class FalconPuzzle : MonoBehaviour
{
    public int piecesNeeded = 4;

    [TextArea(2, 5)] public string[] completeLines;
    public Sprite completeImage;              // the full falcon
    public UnityEvent onComplete;

    private int collected;

    public void CollectPiece()
    {
        collected++;
        if (collected != piecesNeeded) return;

        DialogueUI.Instance.Show(completeLines, completeImage);
        onComplete.Invoke();
    }
}