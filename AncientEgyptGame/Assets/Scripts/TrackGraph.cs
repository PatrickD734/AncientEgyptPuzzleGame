using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackGraph : MonoBehaviour
{
    public float connectDistance = 1.5f;
    public struct Edge { public int a, b; public float length; }

    public List<Edge> edges = new List<Edge>();
    private Vector3[] nodePos;
    private List<int>[] connected;
    private List<int>[] edgesAtNode;

    public Transform GetNodeTransform(int node) => transform.GetChild(node);


    // Start is called before the first frame update
    private void Awake()
    {
        nodePos = new Vector3[transform.childCount];
        for(int i = 0; i < nodePos.Length; i++)
        {
            nodePos[i] = transform.GetChild(i).position;
        }
        for (int i = 0; i < nodePos.Length; i++)
        {
            for (int j = i + 1; j < nodePos.Length; j++)
            {
                float dist = Vector3.Distance(nodePos[i], nodePos[j]);
                if (dist < connectDistance)
                {
                    edges.Add(new Edge { a = i, b = j, length = dist });
                }
            }
        }
        connected = new List<int>[edges.Count];
        for(int e = 0; e < edges.Count; e++)
        {
            connected[e] = new List<int>();
            for(int f = 0; f < edges.Count; f++)
            {
                if (SharedNode(e, f) >= 0)  connected[e].Add(f);
            }
        }

        edgesAtNode = new List<int>[nodePos.Length];
        for (int n = 0; n < nodePos.Length; n++) edgesAtNode[n] = new List<int>();
        for (int e = 0; e < edges.Count; e++)
        {
            edgesAtNode[edges[e].a].Add(e);
            edgesAtNode[edges[e].b].Add(e);
        }
    }

    public List<int> GetConnectedEdges(int edge) => connected[edge];

    public int SharedNode(int e, int f)
    {
        Edge x = edges[e], y = edges[f];
        if (x.a == y.a || x.a == y.b) return x.a;
        if (x.b == y.a || x.b == y.b) return x.b;
        return -1;
    }

    public Vector3 GetPoint(int edge, float s)
    {
        Edge e = edges[edge];
        return Vector3.Lerp(nodePos[e.a], nodePos[e.b], s / e.length);
    }

    //Closest point n one edge to p. Returns s = distance from edge.a
    public float ClosestOnEdge(int edge, Vector3 p, out float s)
    {
        Edge e = edges[edge];
        Vector3 a = nodePos[e.a];
        Vector3 dir = (nodePos[e.b] - a) / e.length;
        s = Mathf.Clamp(Vector3.Dot(p - a, dir), 0f, e.length);
        return (p - (a + dir * s)).sqrMagnitude;
    }

    //Snap any world position onto the nearest spot
    public void Snap(Vector3 p, out int bestEdge, out float bestS)
    {
        bestEdge = 0; bestS = 0f;
        float best = float.MaxValue;
        for (int i = 0; i < edges.Count; i++)
        {
            float sqr = ClosestOnEdge(i, p, out float s);
            if (sqr < best)
            {
                best = sqr;
                bestS = s;
                bestEdge = i;
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        for (int i = 0; i < transform.childCount; i++)
        {
            for (int j = i+1; j < transform.childCount; j++)
            {
                Vector3 a = transform.GetChild(i).position;
                Vector3 b = transform.GetChild(j).position;
                if (Vector3.Distance(a, b) <= connectDistance)
                    Gizmos.DrawLine(a, b);
            }
        }
    }

    public List<int> GetEdgesAtNode(int node) => edgesAtNode[node];

    // Flat direction from node a to node b of an edge
    public Vector3 EdgeDirection(int edge)
    {
        Edge e = edges[edge];
        Vector3 d = nodePos[e.b] - nodePos[e.a];
        d.y = 0f;
        return d.normalized;
    }


}
