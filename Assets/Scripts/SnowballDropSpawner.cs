using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowballDropSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Phase
    {
        [Tooltip("Time (seconds since round start) when this phase becomes active.")]
        public float startTime = 0f;

        [Header("Wave pacing")]
        [Tooltip("Seconds between waves.")]
        public float interval = 1.0f;

        [Tooltip("How many snowballs spawn in each wave.")]
        public int countPerWave = 1;

        [Tooltip("Small delay between spawns inside the same wave.")]
        public float intraWaveDelay = 0.08f;

        [Header("Sizes")]
        [Tooltip("Random size multiplier range for this phase.")]
        public Vector2 sizeRange = new Vector2(0.8f, 1.2f);

        [Header("Warning time")]
        [Tooltip("Base warning time range before the snowball drops.")]
        public Vector2 warningRange = new Vector2(0.7f, 1.2f);

        [Tooltip("If enabled, warning time increases with bigger snowballs.")]
        public bool warningDependsOnSize = true;

        [Tooltip("Extra warning seconds at MAX size (added on top of base warningRange).")]
        public float extraWarningAtMaxSize = 0.35f;

        [Header("Spawn distribution")]
        [Range(0f, 1f)]
        [Tooltip("0 = fully random across arena. 1 = fully near-player. Try 0.15–0.25.")]
        public float nearPlayerChance = 0.2f;

        [Tooltip("Near-player drops use this radius (as a fraction of arenaRadius).")]
        [Range(0.1f, 1f)]
        public float nearPlayerRadiusFrac = 0.6f;

        [Header("Fairness")]
        [Tooltip("Minimum distance between targets in the same wave.")]
        public float minDistanceBetweenTargets = 2.2f;

        [Tooltip("How many tries to find a target that respects min distance.")]
        public int maxTargetTries = 20;
    }

    [Header("References")]
    public Transform player;
    public GameObject shadowPrefab;
    public GameObject snowballPrefab;

    [Header("Arena")]
    public float arenaRadius = 9f;
    public float groundY = 0f;
    public Vector3 arenaCenter = Vector3.zero;

    [Header("Drop Height")]
    public float dropHeight = 18f;

    [Header("Phases (edit in Inspector)")]
    public List<Phase> phases = new List<Phase>()
    {
        // Phase 1 (0–15s): warm-up
        new Phase() { startTime = 0f,  interval = 1.25f, countPerWave = 1, sizeRange = new Vector2(0.70f, 1.00f), warningRange = new Vector2(1.00f, 1.35f), nearPlayerChance = 0.25f },
        // Phase 2 (15–30s): faster
        new Phase() { startTime = 15f, interval = 1.05f, countPerWave = 1, sizeRange = new Vector2(0.80f, 1.15f), warningRange = new Vector2(0.85f, 1.20f), nearPlayerChance = 0.22f },
        // Phase 3 (30–50s): 2 per wave
        new Phase() { startTime = 30f, interval = 1.00f, countPerWave = 2, sizeRange = new Vector2(0.90f, 1.25f), warningRange = new Vector2(0.75f, 1.05f), nearPlayerChance = 0.18f },
        // Phase 4 (50–75s): bigger + faster
        new Phase() { startTime = 50f, interval = 0.85f, countPerWave = 2, sizeRange = new Vector2(1.00f, 1.55f), warningRange = new Vector2(0.60f, 0.90f), nearPlayerChance = 0.16f },
        // Phase 5 (75s+): blizzard
        new Phase() { startTime = 75f, interval = 0.75f, countPerWave = 3, sizeRange = new Vector2(1.10f, 1.80f), warningRange = new Vector2(0.55f, 0.80f), nearPlayerChance = 0.14f },
    };

    float elapsed;

    void Start()
    {
        phases.Sort((a, b) => a.startTime.CompareTo(b.startTime));
        StartCoroutine(SpawnLoop());
    }

    void Update()
    {
        elapsed += Time.deltaTime;
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            Phase p = GetCurrentPhase(elapsed);
            if (p == null)
            {
                yield return null;
                continue;
            }

            yield return new WaitForSeconds(p.interval);

            int count = Mathf.Max(1, p.countPerWave);
            List<Vector3> chosenTargets = new List<Vector3>(count);

            for (int i = 0; i < count; i++)
            {
                Vector3 target = PickTarget(p, chosenTargets);
                chosenTargets.Add(target);

                SpawnOneAt(p, target);

                if (count > 1 && p.intraWaveDelay > 0f)
                    yield return new WaitForSeconds(p.intraWaveDelay);
            }
        }
    }

    Phase GetCurrentPhase(float time)
    {
        if (phases == null || phases.Count == 0) return null;

        Phase current = phases[0];
        for (int i = 0; i < phases.Count; i++)
        {
            if (time >= phases[i].startTime) current = phases[i];
            else break;
        }
        return current;
    }

    Vector3 PickTarget(Phase p, List<Vector3> alreadyPicked)
    {
        for (int attempt = 0; attempt < Mathf.Max(1, p.maxTargetTries); attempt++)
        {
            Vector3 candidate = GetRawTarget(p);

            bool ok = true;
            for (int i = 0; i < alreadyPicked.Count; i++)
            {
                if (Vector3.Distance(candidate, alreadyPicked[i]) < p.minDistanceBetweenTargets)
                {
                    ok = false;
                    break;
                }
            }

            if (ok) return candidate;
        }

        // Fallback if we can't find a spaced-out point
        return GetRawTarget(p);
    }

    Vector3 GetRawTarget(Phase p)
    {
        Vector3 target;

        bool doNearPlayer = (player != null) && (Random.value < p.nearPlayerChance);

        if (doNearPlayer)
        {
            float r = arenaRadius * Mathf.Clamp(p.nearPlayerRadiusFrac, 0.1f, 1f);
            Vector2 offset = Random.insideUnitCircle * r;
            target = new Vector3(player.position.x + offset.x, groundY, player.position.z + offset.y);
        }
        else
        {
            Vector2 r = Random.insideUnitCircle * arenaRadius;
            target = new Vector3(arenaCenter.x + r.x, groundY, arenaCenter.z + r.y);
        }

        // Clamp to circular arena around arenaCenter
        Vector3 centered = new Vector3(target.x - arenaCenter.x, 0f, target.z - arenaCenter.z);
        if (centered.magnitude > arenaRadius)
            centered = centered.normalized * arenaRadius;

        return new Vector3(centered.x + arenaCenter.x, groundY, centered.z + arenaCenter.z);
    }

    void SpawnOneAt(Phase p, Vector3 target)
    {
        if (shadowPrefab == null || snowballPrefab == null) return;

        float sizeMult = Random.Range(p.sizeRange.x, p.sizeRange.y);

        float warning = Random.Range(p.warningRange.x, p.warningRange.y);
        if (p.warningDependsOnSize)
        {
            float denom = Mathf.Max(0.0001f, (p.sizeRange.y - p.sizeRange.x));
            float u = Mathf.Clamp01((sizeMult - p.sizeRange.x) / denom);
            warning += u * p.extraWarningAtMaxSize;
        }

        // Shadow (scaled to match)
        GameObject shadow = Instantiate(
            shadowPrefab,
            new Vector3(target.x, groundY + 0.05f, target.z),
            Quaternion.identity
        );
        shadow.transform.localScale *= sizeMult;

        StartCoroutine(GrowThenDrop(target, warning, shadow, sizeMult));
    }

    IEnumerator GrowThenDrop(Vector3 target, float warningTime, GameObject shadow, float sizeMult)
    {
        if (shadow == null) yield break;

        // Shadow grows during warning time
        Vector3 fullScale = shadow.transform.localScale;
        Vector3 smallScale = fullScale * 0.15f;
        shadow.transform.localScale = smallScale;

        float t = 0f;
        while (t < warningTime)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / warningTime);
            float eased = u * u * (3f - 2f * u); // SmoothStep

            if (shadow != null)
                shadow.transform.localScale = Vector3.Lerp(smallScale, fullScale, eased);

            yield return null;
        }

        // Spawn snowball above target
        Vector3 spawnPos = new Vector3(target.x, target.y + dropHeight, target.z);
        GameObject ball = Instantiate(snowballPrefab, spawnPos, Quaternion.identity);
        ball.transform.localScale *= sizeMult;

        // Snowball deletes shadow on ground hit
        SnowballDestroyShadow destroyShadow = ball.GetComponent<SnowballDestroyShadow>();
        if (destroyShadow == null) destroyShadow = ball.AddComponent<SnowballDestroyShadow>();
        destroyShadow.shadowToDestroy = shadow;

        Destroy(ball, 6f);
    }
}
