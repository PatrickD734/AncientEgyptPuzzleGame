using UnityEngine;

public class TrackObelisk : MonoBehaviour
{
    public TrackGraph track;

    private int edge;
    private float s;                 // distance from the edge's 'a' node
    private const float Eps = 0.001f;
    private const float MinAlign = 0.25f;   // how closely a branch must match the push direction
    private Vector3 offset; //obelisk position relative to its point on the track
    private TrackBlocker self;

    private void Awake()
    {
        self = GetComponent<TrackBlocker>();
        if (self == null) self = gameObject.AddComponent<TrackBlocker>();
    }

    private void Start()
    {
        track.Snap(transform.position, out edge, out s);
        //Track original position of each obelisk and move it there
        offset = transform.position - track.GetPoint(edge, s);
    }

    // delta: how far the player moved this frame (world space)
    public void ApplyMove(Vector3 delta)
    {
        delta.y = 0f;

        for (int i = 0; i < 4 && delta.sqrMagnitude > 1e-8f; i++)
        {
            // At a junction: pick the branch that best matches the push direction
            int node = JunctionNode();
            if (node >= 0)
            {
                int branch = BestBranch(node, delta);
                if (branch < 0) break;               // nothing lines up (corner/dead end)
                edge = branch;
                s = (track.edges[edge].a == node) ? 0f : track.edges[edge].length;
            }

            // Slide along the current edge as far as the push allows
            Vector3 dir = track.EdgeDirection(edge);
            float newS = Mathf.Clamp(s + Vector3.Dot(delta, dir), 0f, track.edges[edge].length);
            delta -= dir * (newS - s);               // leftover push, if we hit an end
            s = newS;

            if (JunctionNode() < 0) break;           // stopped mid-edge, done

        }

        transform.position = track.GetPoint(edge, s) + offset;
    }

    //Tries the full move, then smaller ones if something is in the way
    public void Move(Vector3 delta)
    {
        int startEdge = edge;
        float startS = s;
        Vector3 startPos = transform.position;

        for(int attempt = 0; attempt < 6; attempt++)
        {
            ApplyMove(delta);
            if (!IsBlocked(startPos)) return;

            edge = startEdge;
            s = startS;
            transform.position = startPos;
            delta *= 0.5f;
        }
    }

    private bool IsBlocked(Vector3 oldPos)
    {
        foreach (TrackBlocker other in TrackBlocker.All)
        {
            if (other == self) continue;

            float minDist = self.radius + other.radius;
            float newDist = FlatDistance(transform.position, other.transform.position);
            if (newDist >= minDist) continue;

            float oldDist = FlatDistance(oldPos, other.transform.position);
            if (newDist < oldDist) return true;
;
        }
        return false;
    }

    private static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }

    // Returns the node we're sitting on, or -1 if we're mid-edge
    private int JunctionNode()
    {
        var e = track.edges[edge];
        if (s <= Eps) return e.a;
        if (s >= e.length - Eps) return e.b;
        return -1;
    }

    // Of all edges at this node (including the one we're on, i.e. reversing),
    // pick the one pointing most in the push direction
    private int BestBranch(int node, Vector3 delta)
    {
        Vector3 push = delta.normalized;
        int best = -1;
        float bestDot = MinAlign;

        foreach (int e in track.GetEdgesAtNode(node))
        {
            Vector3 outward = track.EdgeDirection(e);
            if (track.edges[e].b == node) outward = -outward;   // point away from the node

            float d = Vector3.Dot(push, outward);
            if (d > bestDot) { bestDot = d; best = e; }
        }
        return best;
    }

    // Index of the node we're sitting on, or -1 if we're mid-edge
    public int NodeIndexNear(float tolerance)
    {
        var e = track.edges[edge];
        if (s <= tolerance) return e.a;
        if (s >= e.length - tolerance) return e.b;
        return -1;
    }
}