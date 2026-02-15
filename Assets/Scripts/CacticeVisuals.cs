using UnityEngine;

public class CacticeVisuals : MonoBehaviour
{
    [Header("Assign")]
    public Transform playerRoot;                  // drag Player here
    public CharacterController characterController; // optional (auto)
    public Rigidbody rigidbodySource;             // optional (auto)

    [Header("Facing")]
    public float turnSpeed = 12f;

    [Header("Bob")]
    public float bobHeight = 0.06f;
    public float bobSpeed = 6f;
    public float speedForFullBob = 3f;

    [Header("Smoothing")]
    public float speedSmooth = 12f;  // higher = snappier, lower = smoother

    Vector3 startLocalPos;
    Vector3 lastPos;
    float smoothedSpeed;
    float bobPhase;

    void Awake()
    {
        startLocalPos = transform.localPosition;

        if (playerRoot == null)
            playerRoot = transform.parent; // VisualRoot parent should be Player

        if (playerRoot != null)
        {
            characterController = playerRoot.GetComponent<CharacterController>();
            rigidbodySource = playerRoot.GetComponent<Rigidbody>();
        }
    }

    void Start()
    {
        if (playerRoot != null) lastPos = playerRoot.position;
    }

    void LateUpdate()
    {
        if (playerRoot == null) return;

        // --- Get flat velocity ---
        Vector3 flatVel = Vector3.zero;

        if (characterController != null)
        {
            Vector3 v = characterController.velocity;
            flatVel = new Vector3(v.x, 0f, v.z);
        }
        else if (rigidbodySource != null)
        {
            Vector3 v = rigidbodySource.linearVelocity;
            flatVel = new Vector3(v.x, 0f, v.z);
        }
        else
        {
            Vector3 v = (playerRoot.position - lastPos) / Mathf.Max(Time.deltaTime, 0.0001f);
            lastPos = playerRoot.position;
            flatVel = new Vector3(v.x, 0f, v.z);
        }

        float rawSpeed = flatVel.magnitude;

        // --- Smooth speed so bob doesn't vibrate ---
        smoothedSpeed = Mathf.Lerp(smoothedSpeed, rawSpeed, 1f - Mathf.Exp(-speedSmooth * Time.deltaTime));

        // --- Face direction (use rawVel so turning is responsive) ---
        if (rawSpeed > 0.05f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatVel.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        // --- Continuous bob phase (doesn't reset) ---
        bobPhase += Time.deltaTime * bobSpeed;

        float bobMult = Mathf.Clamp01(smoothedSpeed / Mathf.Max(0.01f, speedForFullBob));
        float bob = Mathf.Sin(bobPhase) * bobHeight * bobMult;

        transform.localPosition = startLocalPos + new Vector3(0f, bob, 0f);
    }
}
