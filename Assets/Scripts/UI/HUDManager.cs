using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ShootAndLoot.UI
{
    public class HUDManager : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI healthText;

        [Header("XP")]
        [SerializeField] private Slider xpBar;
        [SerializeField] private TextMeshProUGUI levelText;

        [Header("Weapon")]
        [SerializeField] private TextMeshProUGUI ammoText;
        [SerializeField] private TextMeshProUGUI weaponNameText;
        [SerializeField] private Image weaponIcon;

        [Header("Timer")]
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI waveText;

        [Header("Crosshair")]
        [SerializeField] private Image crosshair;

        private Player.PlayerHealth playerHealth;
        private Weapons.WeaponManager weaponManager;
        private Systems.XPSystem xpSystem;
        private Enemies.EnemySpawner spawner;

        private void Start()
        {
            // Find references
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<Player.PlayerHealth>();
                weaponManager = player.GetComponent<Weapons.WeaponManager>();
            }

            xpSystem = Systems.XPSystem.Instance;
            spawner = FindFirstObjectByType<Enemies.EnemySpawner>();

            // Subscribe to events
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged += UpdateHealthUI;
                UpdateHealthUI(playerHealth.CurrentHealth, playerHealth.MaxHealth);
            }

            if (xpSystem != null)
            {
                xpSystem.OnXPChanged += UpdateXPUI;
                xpSystem.OnLevelUp += OnLevelUp;
                UpdateXPUI(xpSystem.CurrentXP, xpSystem.XPToNextLevel);
                UpdateLevelText(xpSystem.CurrentLevel);
            }

            if (weaponManager != null)
            {
                weaponManager.OnWeaponChanged += UpdateWeaponUI;
            }
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged -= UpdateHealthUI;
            }

            if (xpSystem != null)
            {
                xpSystem.OnXPChanged -= UpdateXPUI;
                xpSystem.OnLevelUp -= OnLevelUp;
            }

            if (weaponManager != null)
            {
                weaponManager.OnWeaponChanged -= UpdateWeaponUI;
            }
        }

        private void Update()
        {
            UpdateTimer();
            UpdateWave();
        }

        private void UpdateHealthUI(float current, float max)
        {
            if (healthBar != null)
            {
                healthBar.value = current / max;
            }

            if (healthText != null)
            {
                healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
            }
        }

        private void UpdateXPUI(int current, int required)
        {
            if (xpBar != null)
            {
                xpBar.value = (float)current / required;
            }
        }

        private void OnLevelUp(int level)
        {
            UpdateLevelText(level);
        }

        private void UpdateLevelText(int level)
        {
            if (levelText != null)
            {
                levelText.text = $"Lv. {level}";
            }
        }

        private void UpdateWeaponUI(Weapons.Weapon weapon)
        {
            if (weapon == null) return;

            if (weaponNameText != null)
            {
                weaponNameText.text = weapon.Data.weaponName;
            }

            if (weaponIcon != null && weapon.Data.icon != null)
            {
                weaponIcon.sprite = weapon.Data.icon;
            }

            // Subscribe to ammo changes
            weapon.OnAmmoChanged += UpdateAmmoUI;
            UpdateAmmoUI(weapon.CurrentAmmo, weapon.Data.magazineSize);
        }

        private void UpdateAmmoUI(int current, int max)
        {
            if (ammoText != null)
            {
                ammoText.text = $"{current} / {max}";
            }
        }

        private void UpdateTimer()
        {
            if (timerText == null) return;

            float elapsed = Systems.GameManager.Instance?.TimeElapsed ?? 0f;
            int minutes = Mathf.FloorToInt(elapsed / 60f);
            int seconds = Mathf.FloorToInt(elapsed % 60f);

            timerText.text = $"{minutes:00}:{seconds:00}";
        }

        private void UpdateWave()
        {
            if (waveText == null || spawner == null) return;

            waveText.text = $"Wave {spawner.CurrentWave}";
        }
    }
}
