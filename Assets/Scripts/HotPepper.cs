using UnityEngine;

public class HotPepper : MonoBehaviour
{
    [Tooltip("How much heat this pepper adds to the global heat value.")]
    public float heatValue = 1f;
    [Tooltip("How many seconds before this pepper despawns. Set to 0 to never auto-destroy.")]
    public float lifetime = 20f;
    [Tooltip("Optional VFX prefab instantiated when the pepper is picked up.")]
    public GameObject pickupEffect;
    [Header("Motion")]
    [Tooltip("Vertical bob amplitude in world units.")]
    public float bobAmplitude = 0.25f;
    [Tooltip("Bob frequency in cycles per second.")]
    public float bobFrequency = 0.8f;
    [Tooltip("Spin speed in degrees per second around local Y.")]
    public float spinSpeed = 90f;

    Vector3 spawnPosition;
    float bobPhase;
    bool collected = false;

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col == null) col = gameObject.AddComponent<BoxCollider>();
        col.isTrigger = true;
    }

    void Awake()
    {
        Debug.Log($"HotPepper present: {gameObject.name} at {transform.position}", this);
    }

    void Start()
    {
        spawnPosition = transform.position;
        bobPhase = Random.Range(0f, Mathf.PI * 2f);

        if (lifetime > 0f)
            Destroy(gameObject, lifetime);
    }
    
    void Update()
    {
        // Bobbing (float) motion
        if (bobAmplitude > 0f && bobFrequency > 0f)
        {
            float theta = (Time.time * bobFrequency * 2f * Mathf.PI) + bobPhase;
            float y = Mathf.Sin(theta) * bobAmplitude;
            transform.position = spawnPosition + new Vector3(0f, y, 0f);
        }

        // Smooth spin around local Y
        if (Mathf.Abs(spinSpeed) > 0.01f)
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.Self);
    }
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (collected) return;
        collected = true;

        if (GameManager.Instance != null)
            GameManager.Instance.AddHeat(heatValue);

        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, transform.rotation);

        Destroy(gameObject);
    }
}
