using UnityEngine;
using UnityEngine.UI;

namespace ShootAndLoot.UI
{
    public class PauseMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button quitButton;

        private void Start()
        {
            if (Systems.GameManager.Instance != null)
            {
                Systems.GameManager.Instance.OnGamePaused += ShowPanel;
                Systems.GameManager.Instance.OnGameResumed += HidePanel;
            }

            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(OnResumeClicked);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuitClicked);
            }

            HidePanel();
        }

        private void OnDestroy()
        {
            if (Systems.GameManager.Instance != null)
            {
                Systems.GameManager.Instance.OnGamePaused -= ShowPanel;
                Systems.GameManager.Instance.OnGameResumed -= HidePanel;
            }
        }

        private void ShowPanel()
        {
            panel.SetActive(true);
        }

        private void HidePanel()
        {
            panel.SetActive(false);
        }

        private void OnResumeClicked()
        {
            Systems.GameManager.Instance?.ResumeGame();
        }

        private void OnMainMenuClicked()
        {
            Systems.GameManager.Instance?.ReturnToMainMenu();
        }

        private void OnQuitClicked()
        {
            Systems.GameManager.Instance?.QuitGame();
        }
    }
}
