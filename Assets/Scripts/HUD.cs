using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI bestText;
    public TextMeshProUGUI thermalText;
    public GameObject gameOverPanel;

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        if (timeText != null)
            timeText.text = $"Time: {GameManager.Instance.TimeSurvived:0.0}s";

        if (bestText != null)
            bestText.text = $"Best: {GameManager.Instance.BestTime:0.0}s";

        if (thermalText != null)
        {
            int heat = GameManager.Instance != null ? Mathf.FloorToInt(GameManager.Instance.GetHeat()) : 0;
            thermalText.text = $"Thermal Fuel: {heat}";
        }

        if (GameManager.Instance.IsGameOver && gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }
}
