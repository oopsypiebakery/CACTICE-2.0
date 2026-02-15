using System.Collections;
using UnityEngine;

public class HailStorm : MonoBehaviour
{
    [Tooltip("Reference to the GameObject that has the SnowballDropSpawner component (drag the GameObject, not the .cs file).")]
    public SnowballDropSpawner spawner;

    [Tooltip("Player transform to drop hail above. If left empty, will try to find an object with the 'Player' tag.")]
    public Transform player;

    [Tooltip("Duration of the hail event in seconds.")]
    public float duration = 20f;

    [Tooltip("Interval between spawned tiny snowballs (seconds).")]
    public float spawnInterval = 0.1f;

    [Tooltip("Scale applied to spawned hail snowballs.")]
    public float snowballScale = 0.2f;

    [Header("Auto Trigger")]
    [Tooltip("Number of peppers collected required to trigger a hail event (every N peppers).")]
    public int peppersPerTrigger = 12;

    [Tooltip("Multiplier applied to snowballScale/fog when auto-triggered.")]
    public float intensityScale = 1f;

    [Tooltip("If true, HailStorm will monitor GameManager.Instance.Heat and auto-trigger when threshold reached.")]
    public bool autoTrigger = true;

    int triggersFired = 0;

    [Tooltip("Fog density while hail is active.")]
    public float fogDensityDuring = 0.08f;

    Coroutine running;

    // Trigger the hail event (no-op if already running)
    public void TriggerHail()
    {
        if (running != null) return;
        running = StartCoroutine(HailRoutine());
    }

    void Awake()
    {
        if (spawner == null)
        {
            #if UNITY_2023_1_OR_NEWER
            spawner = Object.FindFirstObjectByType<SnowballDropSpawner>();
            #else
            spawner = FindAnyObjectByType<SnowballDropSpawner>();
            #endif
            if (spawner != null) Debug.Log($"HailStorm: auto-found SnowballDropSpawner on '{spawner.gameObject.name}'", this);
        }

        if (player == null)
        {
            var pgo = GameObject.FindWithTag("Player");
            if (pgo != null) player = pgo.transform;
            if (player != null) Debug.Log($"HailStorm: auto-found Player '{player.gameObject.name}'", this);
        }
    }

    void Update()
    {
        if (!autoTrigger) return;
        if (GameManager.Instance == null) return;

        int heat = Mathf.FloorToInt(GameManager.Instance.GetHeat());
        int shouldHaveFired = heat / Mathf.Max(1, peppersPerTrigger);
        if (shouldHaveFired > triggersFired)
        {
            triggersFired = shouldHaveFired;
            // Start a storm with scaled intensity
            float savedSnowballScale = snowballScale;
            float savedFog = fogDensityDuring;
            snowballScale *= intensityScale;
            fogDensityDuring *= intensityScale;

            TriggerHail();

            // restore scales after triggering coroutine finishes
            StartCoroutine(RestoreAfterRoutine(savedSnowballScale, savedFog));
        }
    }

    System.Collections.IEnumerator RestoreAfterRoutine(float snowScale, float fogDensity)
    {
        // Wait until running finishes
        while (running != null) yield return null;
        snowballScale = snowScale;
        fogDensityDuring = fogDensity;
    }

    IEnumerator HailRoutine()
    {
        if (spawner == null || player == null || spawner.snowballPrefab == null)
        {
            Debug.LogWarning("HailStorm: missing references (spawner/player/snowballPrefab).", this);
            running = null;
            yield break;
        }

        // Save original fog state
        bool origFog = RenderSettings.fog;
        float origFogDensity = RenderSettings.fogDensity;

        // Apply storm fog
        RenderSettings.fog = true;
        RenderSettings.fogDensity = fogDensityDuring;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            Vector3 spawnPos = player.position + Vector3.up * spawner.dropHeight;

            var go = Instantiate(spawner.snowballPrefab, spawnPos, Quaternion.identity);
            go.transform.localScale = Vector3.one * snowballScale;

            Destroy(go, 6f);

            yield return new WaitForSeconds(spawnInterval);
            elapsed += spawnInterval;
        }

        // Restore fog
        RenderSettings.fogDensity = origFogDensity;
        RenderSettings.fog = origFog;

        running = null;
    }
}
