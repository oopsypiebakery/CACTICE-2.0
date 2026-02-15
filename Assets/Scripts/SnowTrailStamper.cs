using UnityEngine;

public class SnowTrailStamper : MonoBehaviour
{
    [Header("Assign")]
    public Transform followTarget;     // Player capsule transform
    public GameObject decalPrefab;     // SnowMark prefab

    [Header("Stamping")]
    public float stepDistance = 0.25f; // lower = more continuous trail
    public float yOffset = 0.02f;      // tiny lift above ground
    public float lifetime = 10f;       // how long marks stay

    [Header("Ignore tiny jitter")]
    public float minMoveSpeed = 0.2f;

    [Header("Scale variation")]
    public float randomScaleMin = 0.85f;
    public float randomScaleMax = 1.10f;

    Vector3 lastStampPos;

    void Start()
    {
        if (followTarget == null) followTarget = transform;
        lastStampPos = followTarget.position;
    }

    void Update()
    {
        if (decalPrefab == null || followTarget == null) return;

        Vector3 p = followTarget.position;
        Vector3 delta = p - lastStampPos;
        delta.y = 0f;

        float dist = delta.magnitude;
        if (dist < stepDistance) return;

        float speed = dist / Mathf.Max(Time.deltaTime, 0.0001f);
        if (speed < minMoveSpeed) return;

        // Spawn stamp at current position
        Vector3 stampPos = new Vector3(p.x, yOffset, p.z);
        GameObject mark = Instantiate(decalPrefab, stampPos, Quaternion.identity);

        // Rotate to match movement direction (your scuff is vertical)
        if (delta.sqrMagnitude > 0.0001f)
        {
            Quaternion rot = Quaternion.LookRotation(delta.normalized, Vector3.up);
            mark.transform.rotation = Quaternion.Euler(90f, rot.eulerAngles.y, 0f);
        }
        else
        {
            mark.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        // Slight scale randomness
        float s = Random.Range(randomScaleMin, randomScaleMax);
        mark.transform.localScale *= s;

        Destroy(mark, lifetime);

        lastStampPos = p;
    }
}
