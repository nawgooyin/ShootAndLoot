using UnityEngine;
using UnityEngine.SceneManagement;
using System;

namespace ShootAndLoot.Systems
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private float runDuration = 600f; // 10 minutes
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string gameScene = "Game";

        private float gameStartTime;
        private bool isGameRunning = false;
        private bool isPaused = false;
        private GameState currentState = GameState.MainMenu;

        public float TimeElapsed => Time.time - gameStartTime;
        public float TimeRemaining => Mathf.Max(0, runDuration - TimeElapsed);
        public bool IsGameRunning => isGameRunning;
        public bool IsPaused => isPaused;
        public GameState CurrentState => currentState;

        public event Action OnGameStarted;
        public event Action OnGamePaused;
        public event Action OnGameResumed;
        public event Action<GameEndReason> OnGameEnded;
        public event Action OnFinalBossAppeared;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            if (!isGameRunning) return;

            // Pause toggle
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused)
                {
                    ResumeGame();
                }
                else
                {
                    PauseGame();
                }
            }
        }

        public void StartGame()
        {
            currentState = GameState.Playing;
            isGameRunning = true;
            isPaused = false;
            gameStartTime = Time.time;
            Time.timeScale = 1f;

            OnGameStarted?.Invoke();
        }

        public void PauseGame()
        {
            if (!isGameRunning || isPaused) return;

            isPaused = true;
            currentState = GameState.Paused;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            OnGamePaused?.Invoke();
        }

        public void ResumeGame()
        {
            if (!isPaused) return;

            isPaused = false;
            currentState = GameState.Playing;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            OnGameResumed?.Invoke();
        }

        public void EndGame(GameEndReason reason)
        {
            isGameRunning = false;
            currentState = GameState.GameOver;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            OnGameEnded?.Invoke(reason);
        }

        public void OnPlayerDeath()
        {
            EndGame(GameEndReason.PlayerDied);
        }

        public void OnFinalBossSpawned()
        {
            OnFinalBossAppeared?.Invoke();
        }

        public void OnFinalBossDefeated()
        {
            EndGame(GameEndReason.Victory);
        }

        public void RetryGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(gameScene);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            currentState = GameState.MainMenu;
            SceneManager.LoadScene(mainMenuScene);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        UpgradeSelection,
        GameOver
    }

    public enum GameEndReason
    {
        PlayerDied,
        Victory,
        Quit
    }
}
