using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ShootAndLoot.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI statsText;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button mainMenuButton;

        private void Start()
        {
            if (Systems.GameManager.Instance != null)
            {
                Systems.GameManager.Instance.OnGameEnded += ShowGameOver;
            }

            if (retryButton != null)
            {
                retryButton.onClick.AddListener(OnRetryClicked);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);
            }

            HidePanel();
        }

        private void OnDestroy()
        {
            if (Systems.GameManager.Instance != null)
            {
                Systems.GameManager.Instance.OnGameEnded -= ShowGameOver;
            }
        }

        private void ShowGameOver(Systems.GameEndReason reason)
        {
            panel.SetActive(true);

            if (titleText != null)
            {
                titleText.text = reason == Systems.GameEndReason.Victory ? "VICTORY!" : "GAME OVER";
                titleText.color = reason == Systems.GameEndReason.Victory ? Color.yellow : Color.red;
            }

            if (statsText != null)
            {
                statsText.text = BuildStatsText();
            }
        }

        private string BuildStatsText()
        {
            var xpSystem = Systems.XPSystem.Instance;
            var gameManager = Systems.GameManager.Instance;

            string stats = "";

            if (gameManager != null)
            {
                float elapsed = gameManager.TimeElapsed;
                int minutes = Mathf.FloorToInt(elapsed / 60f);
                int seconds = Mathf.FloorToInt(elapsed % 60f);
                stats += $"Time Survived: {minutes:00}:{seconds:00}\n";
            }

            if (xpSystem != null)
            {
                stats += $"Level Reached: {xpSystem.CurrentLevel}\n";
            }

            // Add more stats as needed (enemies killed, damage dealt, etc.)

            return stats;
        }

        private void HidePanel()
        {
            panel.SetActive(false);
        }

        private void OnRetryClicked()
        {
            Systems.GameManager.Instance?.RetryGame();
        }

        private void OnMainMenuClicked()
        {
            Systems.GameManager.Instance?.ReturnToMainMenu();
        }
    }
}
