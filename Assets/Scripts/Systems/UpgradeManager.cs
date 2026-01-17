using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShootAndLoot.Systems
{
    public class UpgradeManager : MonoBehaviour
    {
        public static UpgradeManager Instance { get; private set; }

        [SerializeField] private List<UpgradeData> allUpgrades = new List<UpgradeData>();
        [SerializeField] private int choicesPerLevel = 3;

        [Header("Rarity Weights")]
        [SerializeField] private float commonWeight = 60f;
        [SerializeField] private float uncommonWeight = 25f;
        [SerializeField] private float rareWeight = 10f;
        [SerializeField] private float epicWeight = 4f;
        [SerializeField] private float legendaryWeight = 1f;

        private Dictionary<UpgradeData, int> acquiredUpgrades = new Dictionary<UpgradeData, int>();
        private Player.PlayerController playerController;
        private Player.PlayerHealth playerHealth;
        private Weapons.WeaponManager weaponManager;

        public event Action<List<UpgradeData>> OnUpgradeSelectionShown;
        public event Action OnUpgradeSelectionHidden;
        public event Action<UpgradeData> OnUpgradeAcquired;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerController = player.GetComponent<Player.PlayerController>();
                playerHealth = player.GetComponent<Player.PlayerHealth>();
                weaponManager = player.GetComponent<Weapons.WeaponManager>();
            }
        }

        public void ShowUpgradeSelection()
        {
            // Pause game
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Get random upgrades
            List<UpgradeData> choices = GetRandomUpgrades(choicesPerLevel);
            OnUpgradeSelectionShown?.Invoke(choices);
        }

        public void SelectUpgrade(UpgradeData upgrade)
        {
            if (upgrade == null) return;

            // Track acquired upgrades
            if (acquiredUpgrades.ContainsKey(upgrade))
            {
                acquiredUpgrades[upgrade]++;
            }
            else
            {
                acquiredUpgrades[upgrade] = 1;
            }

            // Apply the upgrade effect
            ApplyUpgrade(upgrade);

            OnUpgradeAcquired?.Invoke(upgrade);

            // Resume game
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            OnUpgradeSelectionHidden?.Invoke();
        }

        private void ApplyUpgrade(UpgradeData upgrade)
        {
            switch (upgrade.upgradeType)
            {
                // Offensive
                case UpgradeType.DamageUp:
                    weaponManager?.ApplyDamageUpgrade(1f + upgrade.value);
                    break;

                case UpgradeType.FireRateUp:
                    weaponManager?.ApplyFireRateUpgrade(1f + upgrade.value);
                    break;

                case UpgradeType.CritChanceUp:
                    weaponManager?.ApplyCritUpgrade(upgrade.value);
                    break;

                case UpgradeType.Multishot:
                    weaponManager?.ApplyMultishotUpgrade((int)upgrade.value);
                    break;

                // Defensive
                case UpgradeType.MaxHealthUp:
                    playerHealth?.IncreaseMaxHealth(upgrade.value);
                    break;

                // Utility
                case UpgradeType.MoveSpeedUp:
                    if (playerController != null)
                    {
                        playerController.SpeedMultiplier *= (1f + upgrade.value);
                    }
                    break;

                case UpgradeType.XPMagnetRange:
                    Items.XPPickup.MagnetRadiusBonus += upgrade.value;
                    break;
            }
        }

        private List<UpgradeData> GetRandomUpgrades(int count)
        {
            List<UpgradeData> available = GetAvailableUpgrades();
            List<UpgradeData> selected = new List<UpgradeData>();

            while (selected.Count < count && available.Count > 0)
            {
                UpgradeData upgrade = SelectWeightedRandom(available);
                selected.Add(upgrade);
                available.Remove(upgrade);
            }

            return selected;
        }

        private List<UpgradeData> GetAvailableUpgrades()
        {
            List<UpgradeData> available = new List<UpgradeData>();

            foreach (var upgrade in allUpgrades)
            {
                // Check if we can still acquire this upgrade
                if (!acquiredUpgrades.ContainsKey(upgrade))
                {
                    available.Add(upgrade);
                }
                else if (upgrade.canStack && acquiredUpgrades[upgrade] < upgrade.maxStacks)
                {
                    available.Add(upgrade);
                }
            }

            return available;
        }

        private UpgradeData SelectWeightedRandom(List<UpgradeData> upgrades)
        {
            float totalWeight = 0f;

            foreach (var upgrade in upgrades)
            {
                totalWeight += GetRarityWeight(upgrade.rarity);
            }

            float random = UnityEngine.Random.Range(0f, totalWeight);
            float current = 0f;

            foreach (var upgrade in upgrades)
            {
                current += GetRarityWeight(upgrade.rarity);
                if (random <= current)
                {
                    return upgrade;
                }
            }

            return upgrades[0];
        }

        private float GetRarityWeight(UpgradeRarity rarity)
        {
            return rarity switch
            {
                UpgradeRarity.Common => commonWeight,
                UpgradeRarity.Uncommon => uncommonWeight,
                UpgradeRarity.Rare => rareWeight,
                UpgradeRarity.Epic => epicWeight,
                UpgradeRarity.Legendary => legendaryWeight,
                _ => commonWeight
            };
        }

        public int GetUpgradeCount(UpgradeData upgrade)
        {
            return acquiredUpgrades.TryGetValue(upgrade, out int count) ? count : 0;
        }

        public Dictionary<UpgradeData, int> GetAllAcquiredUpgrades()
        {
            return new Dictionary<UpgradeData, int>(acquiredUpgrades);
        }

        public void Reset()
        {
            acquiredUpgrades.Clear();
        }
    }
}
