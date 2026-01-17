using UnityEngine;

namespace ShootAndLoot.Systems
{
    [CreateAssetMenu(fileName = "New Upgrade", menuName = "ShootAndLoot/Upgrade Data")]
    public class UpgradeData : ScriptableObject
    {
        [Header("Display")]
        public string upgradeName = "Damage Up";
        public string description = "Increase damage by 10%";
        public Sprite icon;
        public UpgradeRarity rarity = UpgradeRarity.Common;

        [Header("Effect")]
        public UpgradeType upgradeType = UpgradeType.DamageUp;
        public float value = 0.1f; // Interpreted based on type

        [Header("Stacking")]
        public bool canStack = true;
        public int maxStacks = 10;

        public Color RarityColor
        {
            get
            {
                return rarity switch
                {
                    UpgradeRarity.Common => Color.white,
                    UpgradeRarity.Uncommon => Color.green,
                    UpgradeRarity.Rare => Color.blue,
                    UpgradeRarity.Epic => new Color(0.6f, 0.2f, 0.8f), // Purple
                    UpgradeRarity.Legendary => new Color(1f, 0.8f, 0f), // Gold
                    _ => Color.white
                };
            }
        }
    }

    public enum UpgradeType
    {
        // Offensive
        DamageUp,
        FireRateUp,
        CritChanceUp,
        CritDamageUp,
        Multishot,
        Piercing,
        ExplosiveRounds,

        // Defensive
        MaxHealthUp,
        Armor,
        HealthRegen,
        Shield,

        // Utility
        MoveSpeedUp,
        XPMagnetRange,
        PickupRadius,

        // Special
        Dash,
        TimeSlowOnKill,
        LifeSteal
    }

    public enum UpgradeRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }
}
