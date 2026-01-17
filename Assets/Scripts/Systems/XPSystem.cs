using UnityEngine;
using System;

namespace ShootAndLoot.Systems
{
    public class XPSystem : MonoBehaviour
    {
        public static XPSystem Instance { get; private set; }

        [SerializeField] private int baseXPToLevel = 100;
        [SerializeField] private float xpScalePerLevel = 1.2f;

        private int currentXP = 0;
        private int currentLevel = 1;
        private int xpToNextLevel;

        public int CurrentXP => currentXP;
        public int CurrentLevel => currentLevel;
        public int XPToNextLevel => xpToNextLevel;
        public float XPProgress => (float)currentXP / xpToNextLevel;

        public event Action<int> OnXPGained;
        public event Action<int> OnLevelUp;
        public event Action<int, int> OnXPChanged; // current, required

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            CalculateXPToNextLevel();
        }

        public void AddXP(int amount)
        {
            currentXP += amount;
            OnXPGained?.Invoke(amount);
            OnXPChanged?.Invoke(currentXP, xpToNextLevel);

            while (currentXP >= xpToNextLevel)
            {
                LevelUp();
            }
        }

        private void LevelUp()
        {
            currentXP -= xpToNextLevel;
            currentLevel++;
            CalculateXPToNextLevel();

            OnLevelUp?.Invoke(currentLevel);
            OnXPChanged?.Invoke(currentXP, xpToNextLevel);

            // Trigger upgrade selection
            UpgradeManager.Instance?.ShowUpgradeSelection();
        }

        private void CalculateXPToNextLevel()
        {
            xpToNextLevel = Mathf.RoundToInt(baseXPToLevel * Mathf.Pow(xpScalePerLevel, currentLevel - 1));
        }

        public void Reset()
        {
            currentXP = 0;
            currentLevel = 1;
            CalculateXPToNextLevel();
            OnXPChanged?.Invoke(currentXP, xpToNextLevel);
        }
    }
}
