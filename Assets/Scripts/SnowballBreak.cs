using UnityEngine;

public class SnowballBreak : MonoBehaviour
{
    [Header("Break Settings")]
    public float destroyDelay = 0.15f;
    public float shrinkTime = 0.12f;
    public LayerMask groundMask;

    [Header("Impact VFX")]
    public GameObject impactVFXPrefab;     // drag your SnowImpactVFX prefab here
    public float impactVFXYOffset = 0.06f; // lifts it slightly above the ground

    bool broken;
    float shrinkT;
    Vector3 startScale;

    void Awake()
    {
        startScale = transform.localScale;

        // If you forget to set it in the Inspector, default to everything
        if (groundMask.value == 0)
            groundMask = ~0;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (broken) return;

        // Only break when we hit Ground (based on LayerMask)
        if (((1 << collision.gameObject.layer) & groundMask) == 0) return;

        broken = true;

        // Spawn impact VFX right where it hit
        if (impactVFXPrefab != null)
        {
            Vector3 spawnPos = transform.position;

            if (collision.contactCount > 0)
                spawnPos = collision.contacts[0].point;

            spawnPos.y += impactVFXYOffset;

            // Face "up" (most snow puffs are oriented upward anyway)
            Instantiate(impactVFXPrefab, spawnPos, Quaternion.identity);
        }

        // COUNT THIS AS A DODGE (snowball hit the ground without killing you)
        if (CacticeGameManager.Instance != null)
            CacticeGameManager.Instance.AddDodge();

        // Stop physics so it doesn’t roll around
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // Disable collider so it doesn't block player
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        // Begin shrink + destroy
        Invoke(nameof(DestroyMe), destroyDelay);
    }

    void Update()
    {
        if (!broken) return;

        shrinkT += Time.unscaledDeltaTime;
        float u = Mathf.Clamp01(shrinkT / shrinkTime);
        transform.localScale = Vector3.Lerp(startScale, Vector3.zero, u);
    }

    void DestroyMe()
    {
        Destroy(gameObject);
    }
}
