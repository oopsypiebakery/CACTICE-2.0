using UnityEngine;

public class PepperSpawner : MonoBehaviour
{
    [Tooltip("Prefab to spawn (assign your pepper prefab here).")]
    public GameObject pepperPrefab;

    [Tooltip("How many peppers to spawn on Start (if Spawn On Start enabled).")]
    public int count = 5;

    [Tooltip("Spawn radius around this spawner's position.")]
    public float radius = 5f;
    [Tooltip("Vertical offset (world units) applied to pepper spawn Y so peppers sit above ground.")]
    public float spawnHeightOffset = 0.5f;

    [Tooltip("If true, will spawn `count` peppers in Start().")]
    public bool spawnOnStart = true;
    [Tooltip("Lifetime (seconds) to assign to spawned peppers. 0 means use prefab default.")]
    public float pepperLifetime = 20f;

    [Header("Timed Spawning")]
    [Tooltip("Time between spawn attempts in seconds.")]
    public float spawnInterval = 5f;

    [Tooltip("Chance (0-1) to spawn a second pepper on the same tick.")]
    [Range(0f, 1f)]
    public float secondChance = 0.1f;

    [Tooltip("If true, will only spawn while GameManager.Instance.IsGameOver is false.")]
    public bool spawnWhileAlive = true;

    void Start()
    {
        if (spawnOnStart) SpawnMany(count);
        if (spawnInterval > 0f)
            StartCoroutine(SpawnLoop());
    }

    [ContextMenu("SpawnMany")]
    public void SpawnMany(int n)
    {
        if (pepperPrefab == null)
        {
            Debug.LogWarning("PepperSpawner: pepperPrefab not assigned.", this);
            return;
        }

            for (int i = 0; i < n; i++)
            {
                Vector3 pos = transform.position + Random.insideUnitSphere * radius;
                pos.y = transform.position.y + spawnHeightOffset;
                var inst = Instantiate(pepperPrefab, pos, Quaternion.identity);
                if (pepperLifetime > 0f)
                {
                    var hp = inst.GetComponent<HotPepper>();
                    if (hp != null) hp.lifetime = pepperLifetime;
                }
        }

        Debug.Log($"PepperSpawner: spawned {n} peppers.", this);
    }

    System.Collections.IEnumerator SpawnLoop()
    {
        while (true)
        {
            if (spawnWhileAlive && GameManager.Instance != null && GameManager.Instance.IsGameOver)
            {
                yield break;
            }

            int toSpawn = 1;
            if (Random.value < secondChance) toSpawn = 2;

            SpawnMany(toSpawn);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
