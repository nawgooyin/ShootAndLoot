using UnityEngine;

namespace ShootAndLoot.Items
{
    [CreateAssetMenu(fileName = "New Item", menuName = "ShootAndLoot/Item Data")]
    public class ItemData : ScriptableObject
    {
        [Header("Display")]
        public string itemName = "Health Pack";
        public string description = "Restores 50 HP";
        public Sprite icon;
        public ItemRarity rarity = ItemRarity.Common;
        public ItemType itemType = ItemType.Consumable;

        [Header("Effect")]
        public float effectValue = 50f;
        public float duration = 0f; // For buffs
        public float cooldown = 0f; // For active items

        [Header("Spawning")]
        public GameObject prefab;
        public float dropWeight = 10f; // Higher = more common

        public Color RarityColor
        {
            get
            {
                return rarity switch
                {
                    ItemRarity.Common => Color.white,
                    ItemRarity.Uncommon => Color.green,
                    ItemRarity.Rare => Color.blue,
                    ItemRarity.Epic => new Color(0.6f, 0.2f, 0.8f),
                    ItemRarity.Legendary => new Color(1f, 0.8f, 0f),
                    _ => Color.white
                };
            }
        }
    }

    public enum ItemType
    {
        Consumable,     // Instant effect (health pack)
        Passive,        // Permanent stat boost
        Active,         // Usable ability with cooldown
        Weapon          // New weapon pickup
    }

    public enum ItemRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }
}
