using UnityEngine;
using UnityEngine.InputSystem;

public class ObeliskDragger : MonoBehaviour
{
    public MouseHover hover;          // your existing script
    public Transform player;          // the player root that actually moves
    public Collider playerCollider;   // the player's CharacterController / capsule
    public float extraBreakDistance = 1.5f;   // let go if the player gets this much farther away

    private TrackObelisk grabbed;
    private Collider[] grabbedColliders;
    private Vector3 lastPlayerPos;
    private float breakDistance;

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && hover.hoverObject != null && !DialogueUI.Blocking)
        {
            TrackObelisk o = hover.hoverObject.GetComponentInParent<TrackObelisk>();
            if (o != null) Grab(o);
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Release();
        }
            
    }

    // LateUpdate so the player's own movement this frame has already happened
    private void LateUpdate()
    {
        if (grabbed == null) return;

        Vector3 delta = player.position - lastPlayerPos;
        lastPlayerPos = player.position;
        grabbed.Move(delta);

        if (FlatDistance(player.position, grabbed.transform.position) > breakDistance)
        {
            Release();
        }
            
    }

    private void Grab(TrackObelisk o)
    {
        Debug.Log("Grabbed Obelisk");
        grabbed = o;
        hover.hideText = true;
        lastPlayerPos = player.position;
        breakDistance = FlatDistance(player.position, o.transform.position) + extraBreakDistance;

        // Otherwise the player gets blocked by the obelisk's collider while pushing it
        grabbedColliders = o.GetComponentsInChildren<Collider>();
        foreach (var c in grabbedColliders)
            Physics.IgnoreCollision(playerCollider, c, true);
    }

    private void Release()
    {
        if (grabbed == null) return;
        hover.hideText = false;
        Debug.Log("Obelisk released");
        foreach (var c in grabbedColliders)
            Physics.IgnoreCollision(playerCollider, c, false);
        grabbed = null;
    }

    private static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }
}