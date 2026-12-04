using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackBlocker : MonoBehaviour
{
    public static readonly List<TrackBlocker> All = new List<TrackBlocker>();

    public float radius = 0.5f;

    private void OnEnable(){
        All.Add(this);
    }
    private void OnDisable()
    {
        All.Remove(this);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
