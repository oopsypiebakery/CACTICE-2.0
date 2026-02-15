using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 7f;

    [Header("Anti-Jitter")]
    public bool enablePositionSnap = true;
    public float snapStrength = 1000f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // --- New Input System (WASD) ---
        Vector2 input = Vector2.zero;

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed) input.y += 1;
            if (kb.sKey.isPressed) input.y -= 1;
            if (kb.dKey.isPressed) input.x += 1;
            if (kb.aKey.isPressed) input.x -= 1;
        }

        Vector3 move = new Vector3(input.x, 0f, input.y);
        if (move.sqrMagnitude > 1f) move.Normalize();

        // Convert input to be relative to the main camera's forward/right
        Transform cam = Camera.main != null ? Camera.main.transform : null;
        Vector3 moveDir;
        if (cam != null)
        {
            Vector3 camForward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            Vector3 camRight = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
            moveDir = (camRight * move.x + camForward * move.z).normalized;
        }
        else
        {
            moveDir = move.normalized;
        }

        // Move via physics velocity (smooth + stable)
        Vector3 desiredVelocity = moveDir * moveSpeed;
        rb.linearVelocity = new Vector3(desiredVelocity.x, 0f, desiredVelocity.z);

        // --- Anti-jitter snap ---
        if (enablePositionSnap)
        {
            Vector3 p = rb.position;
            float s = Mathf.Max(1f, snapStrength);

            p.x = Mathf.Round(p.x * s) / s;
            p.z = Mathf.Round(p.z * s) / s;

            rb.position = p;
        }
    }
}
