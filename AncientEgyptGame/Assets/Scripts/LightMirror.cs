using UnityEngine;

public class LightMirror : MonoBehaviour
{
    public float nodeTolerance = 0.2f;    // how close to a node counts as "on it"

    private TrackObelisk obelisk;

    private void Awake() { obelisk = GetComponentInParent<TrackObelisk>(); }

    // True if the obelisk is on a node that reflects light; gives that node's direction
    public bool TryGetReflection(out Vector3 direction)
    {
        direction = Vector3.zero;
        if (obelisk == null) return false;

        int node = obelisk.NodeIndexNear(nodeTolerance);
        if (node < 0) return false;

        LightNode lightNode = obelisk.track.GetNodeTransform(node).GetComponent<LightNode>();
        if (lightNode == null) return false;

        direction = lightNode.OutDirection;
        return true;
    }
}