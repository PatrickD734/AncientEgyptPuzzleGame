using UnityEngine;
using UnityEngine.Events;

public class LightReceiver : MonoBehaviour
{
    public UnityEvent onLit;
    public UnityEvent onUnlit;
    public bool latch = true;      // stay lit once solved, even if the beam moves away

    public bool IsLit { get; private set; }

    public void SetLit(bool lit)
    {
        if (lit == IsLit) return;
        if (!lit && latch) return;

        IsLit = lit;
        if (lit) onLit.Invoke(); else onUnlit.Invoke();
    }
}