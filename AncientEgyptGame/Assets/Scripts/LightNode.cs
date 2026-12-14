using UnityEngine;

public class LightNode : MonoBehaviour
{
    public Vector3 OutDirection
    {
        get
        {
            Vector3 d = transform.forward;
            d.y = 0f;
            return d.normalized;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 p = transform.position;
        Gizmos.DrawRay(p, OutDirection * 1f);
        Gizmos.DrawSphere(p + OutDirection * 1f, 0.08f);
    }
}