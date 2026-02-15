using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class ResultsUI : MonoBehaviour
{
    public GameObject resultsPanel;
    public TextMeshProUGUI statsText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestText; // optional

    void Start()
    {
        if (resultsPanel != null)
            resultsPanel.SetActive(false);
    }

    void Update()
    {
        var gm = CacticeGameManager.Instance;
        if (gm == null) return;

        if (gm.isGameOver)
        {
            // Show results once
            if (resultsPanel != null && !resultsPanel.activeSelf)
            {
                resultsPanel.SetActive(true);

                if (statsText != null)
                {
                    statsText.text =
                        $"Time: {gm.timeSurvived:0.00}s\n" +
                        $"Snowballs Dodged: {gm.snowballsDodged}\n" +
                        $"Distance: {gm.distanceTraveled:0.0} m\n" +
                        $"Multiplier: x{gm.GetMultiplier():0.00}";
                }

                if (scoreText != null)
                    scoreText.text = $"TOTAL SCORE: {gm.totalScore:0}";

                if (bestText != null)
                    bestText.text = $"BEST: {gm.bestScore:0}";
            }

            // New Input System: press R to restart
            var kb = Keyboard.current;
            if (kb != null && kb.rKey.wasPressedThisFrame)
            {
                gm.RestartScene();
            }
        }
    }
}
