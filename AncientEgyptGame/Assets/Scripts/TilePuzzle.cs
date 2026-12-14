using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TilePuzzle : MonoBehaviour
{
    public FloorTile[] sequence;            // the correct order: Element 0 is stepped on first
    public GameObject[] objectsToHide;      // disappear when solved
    public UnityEvent onSolved;             // optional: sounds, etc.

    private int progress;
    private bool solved;

    private void Start()
    {
        foreach (FloorTile tile in new HashSet<FloorTile>(sequence))
            tile.Stepped += HandleStep;
    }

    private void HandleStep(FloorTile tile)
    {
        if (solved || tile.IsLit) return;       // ignore stepping on a tile that's already lit

        if (tile == sequence[progress])
        {
            tile.SetLit(true);
            progress++;

            if (progress >= sequence.Length)
                Solve();
        }
        else
        {
            ResetPuzzle();                      // wrong tile: everything goes dark
        }
    }

    private void ResetPuzzle()
    {
        progress = 0;
        foreach (FloorTile tile in sequence)
            tile.SetLit(false);
    }

    private void Solve()
    {
        solved = true;
        foreach (GameObject obj in objectsToHide)
            obj.SetActive(false);
        onSolved.Invoke();
    }
}