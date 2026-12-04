using UnityEngine;

public class LightMirror : MonoBehaviour
{
    public float nodeTolerance = 0.2f;    // how close to a node counts as "on it"

    private TrackObelisk obelisk;

    private void Awake() { obelisk = GetComponentInParent<TrackObelisk>(); }

    public bool IsActive => obelisk == null || obelisk.IsAtNode(nodeTolerance);

    // The direction the beam leaves this obelisk: this object's forward (blue arrow)
    public Vector3 OutDirection
    {
        get
        {
            Vector3 d = transform.forward;
            d.y = 0f;
            return d.normalized;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, OutDirection * 1.5f);
    }
}