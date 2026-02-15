using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool IsGameOver { get; private set; }
    public float TimeSurvived { get; private set; }
    public float BestTime { get; private set; }
    public float Heat { get; private set; }

    const string BEST_KEY = "CACTICE_BEST_TIME";
    const string HEAT_KEY = "CACTICE_HEAT";

    [Tooltip("If true, reset saved thermal heat to 0 when the scene starts (useful during testing).")]
    public bool resetHeatOnStart = true;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        Time.timeScale = 1f;
        BestTime = PlayerPrefs.GetFloat(BEST_KEY, 0f);
        if (resetHeatOnStart)
        {
            Heat = 0f;
            PlayerPrefs.SetFloat(HEAT_KEY, Heat);
            PlayerPrefs.Save();
        }
        else
        {
            LoadHeat();
        }
    }

    void Update()
    {
        if (!IsGameOver)
        {
            TimeSurvived += Time.deltaTime;
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    public void GameOver()
    {
        if (IsGameOver) return;

        IsGameOver = true;

        if (TimeSurvived > BestTime)
        {
            BestTime = TimeSurvived;
            PlayerPrefs.SetFloat(BEST_KEY, BestTime);
            PlayerPrefs.Save();
        }

        Time.timeScale = 0f;
    }

    // Heat / Pepper system
    public void LoadHeat()
    {
        Heat = PlayerPrefs.GetFloat(HEAT_KEY, 0f);
    }

    public void AddHeat(float amount)
    {
        Heat += amount;
        PlayerPrefs.SetFloat(HEAT_KEY, Heat);
        PlayerPrefs.Save();
    }

    public float GetHeat() => Heat;
}
