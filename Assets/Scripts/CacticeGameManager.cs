using UnityEngine;
using UnityEngine.SceneManagement;

public class CacticeGameManager : MonoBehaviour
{
    public static CacticeGameManager Instance { get; private set; }

    [Header("Score Weights")]
    public float timeWeight = 10f;        // points per second
    public float dodgeWeight = 25f;       // points per dodge
    public float distanceWeight = 2f;     // points per meter traveled

    [Header("Multiplier")]
    public float baseMultiplier = 1.0f;
    public float multiplierPer10Dodges = 0.05f;   // +0.05 per 10 dodges
    public float multiplierPer30Seconds = 0.05f;  // +0.05 per 30 seconds

    [Header("Runtime Stats (read-only)")]
    public bool isGameOver;
    public float timeSurvived;
    public int snowballsDodged;
    public float distanceTraveled;  // in meters (Unity units)
    public float totalScore;

    const string BEST_KEY = "CACTICE_BEST_SCORE";

    public float bestScore { get; private set; }

    Vector3 lastPlayerPos;
    Transform player;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        Time.timeScale = 1f;
        bestScore = PlayerPrefs.GetFloat(BEST_KEY, 0f);
    }

    public void RegisterPlayer(Transform playerTransform)
    {
        player = playerTransform;
        lastPlayerPos = player.position;
    }

    void Update()
    {
        if (isGameOver) return;

        timeSurvived += Time.deltaTime;

        if (player != null)
        {
            Vector3 now = player.position;
            // count horizontal movement only (so bumps don't inflate distance)
            Vector3 a = new Vector3(lastPlayerPos.x, 0f, lastPlayerPos.z);
            Vector3 b = new Vector3(now.x, 0f, now.z);
            distanceTraveled += Vector3.Distance(a, b);
            lastPlayerPos = now;
        }
    }

    public void AddDodge()
    {
        if (isGameOver) return;
        snowballsDodged++;
    }

    public float GetMultiplier()
    {
        float m = baseMultiplier;
        m += (snowballsDodged / 10f) * multiplierPer10Dodges;
        m += (timeSurvived / 30f) * multiplierPer30Seconds;
        return m;
    }

    public float CalculateScore()
    {
        float raw =
            (timeSurvived * timeWeight) +
            (snowballsDodged * dodgeWeight) +
            (distanceTraveled * distanceWeight);

        float mult = GetMultiplier();
        return raw * mult;
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        totalScore = CalculateScore();

        if (totalScore > bestScore)
        {
            bestScore = totalScore;
            PlayerPrefs.SetFloat(BEST_KEY, bestScore);
            PlayerPrefs.Save();
        }

        Time.timeScale = 0f;
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
