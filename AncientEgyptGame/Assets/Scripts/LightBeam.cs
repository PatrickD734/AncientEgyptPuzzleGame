using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LightBeam : MonoBehaviour
{
    public LayerMask beamMask;        // mirror cores, walls, pillar, receiver
    public int maxSteps = 16;         // safety cap so loops can't run forever
    public float maxLength = 50f;

    private LineRenderer line;
    private readonly List<Vector3> points = new List<Vector3>();
    private LightReceiver currentReceiver;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
    }

    // LateUpdate so the obelisks have already moved this frame
    private void LateUpdate()
    {
        points.Clear();
        Vector3 origin = transform.position;
        Vector3 dir = transform.forward;
        points.Add(origin);

        LightReceiver hitReceiver = null;

        for (int i = 0; i < maxSteps; i++)
        {
            if (!Physics.Raycast(origin, dir, out RaycastHit hit, maxLength, beamMask,
                                 QueryTriggerInteraction.Collide))
            {
                points.Add(origin + dir * maxLength);       // nothing hit: beam fades out
                break;
            }

            LightMirror mirror = hit.collider.GetComponent<LightMirror>();
            if (mirror != null)
            {
                if (!mirror.TryGetReflection(out Vector3 outDir))
                {
                    // Obelisk isn't on a node: beam passes through it
                    origin = hit.point + dir * 0.01f;
                    continue;
                }

                // Bend here: corner at the mirror's center, keep the beam level
                Vector3 corner = mirror.transform.position;
                points.Add(corner);

                origin = corner;
                dir = outDir;
                continue;
            }

            // Wall, pillar or receiver: the beam ends here
            points.Add(hit.point);
            hitReceiver = hit.collider.GetComponentInParent<LightReceiver>();
            break;
        }

        line.positionCount = points.Count;
        line.SetPositions(points.ToArray());

        if (hitReceiver != currentReceiver)
        {
            if (currentReceiver != null) currentReceiver.SetLit(false);
            if (hitReceiver != null) hitReceiver.SetLit(true);
            currentReceiver = hitReceiver;
        }
    }
}