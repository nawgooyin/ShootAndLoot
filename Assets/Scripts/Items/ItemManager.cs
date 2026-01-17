using UnityEngine;
using System;
using System.Collections.Generic;

namespace ShootAndLoot.Items
{
    public class ItemManager : MonoBehaviour
    {
        [SerializeField] private int maxActiveItems = 2;

        private Dictionary<ItemData, int> passiveItems = new Dictionary<ItemData, int>();
        private List<ActiveItemSlot> activeItems = new List<ActiveItemSlot>();

        private Player.PlayerController playerController;
        private Player.PlayerHealth playerHealth;
        private Weapons.WeaponManager weaponManager;

        public event Action<ItemData> OnPassiveItemAdded;
        public event Action<ItemData> OnActiveItemAdded;
        public event Action<int, ItemData> OnActiveItemUsed;

        private void Awake()
        {
            playerController = GetComponent<Player.PlayerController>();
            playerHealth = GetComponent<Player.PlayerHealth>();
            weaponManager = GetComponent<Weapons.WeaponManager>();
        }

        private void Update()
        {
            // Update active item cooldowns
            foreach (var slot in activeItems)
            {
                slot.UpdateCooldown(Time.deltaTime);
            }

            // Use active items with Q and E keys
            if (Input.GetKeyDown(KeyCode.Q) && activeItems.Count > 0)
            {
                UseActiveItem(0);
            }
            if (Input.GetKeyDown(KeyCode.E) && activeItems.Count > 1)
            {
                UseActiveItem(1);
            }
        }

        public void AddPassiveItem(ItemData item)
        {
            if (item == null || item.itemType != ItemType.Passive) return;

            if (passiveItems.ContainsKey(item))
            {
                passiveItems[item]++;
            }
            else
            {
                passiveItems[item] = 1;
            }

            ApplyPassiveEffect(item);
            OnPassiveItemAdded?.Invoke(item);
        }

        private void ApplyPassiveEffect(ItemData item)
        {
            // Apply stat bonuses based on item
            // This is extensible - you can add more effect types
            if (item.itemName.Contains("Damage"))
            {
                weaponManager?.ApplyDamageUpgrade(1f + (item.effectValue / 100f));
            }
            else if (item.itemName.Contains("Speed"))
            {
                if (playerController != null)
                {
                    playerController.SpeedMultiplier *= (1f + (item.effectValue / 100f));
                }
            }
            else if (item.itemName.Contains("Health") || item.itemName.Contains("Armor"))
            {
                playerHealth?.IncreaseMaxHealth(item.effectValue);
            }
            else if (item.itemName.Contains("Crit"))
            {
                weaponManager?.ApplyCritUpgrade(item.effectValue / 100f);
            }
            else if (item.itemName.Contains("Magnet"))
            {
                XPPickup.MagnetRadiusBonus += item.effectValue;
            }
        }

        public void AddActiveItem(ItemData item)
        {
            if (item == null || item.itemType != ItemType.Active) return;

            if (activeItems.Count >= maxActiveItems)
            {
                // Replace oldest item or ignore
                return;
            }

            activeItems.Add(new ActiveItemSlot(item));
            OnActiveItemAdded?.Invoke(item);
        }

        private void UseActiveItem(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= activeItems.Count) return;

            var slot = activeItems[slotIndex];
            if (!slot.IsReady) return;

            // Apply active item effect
            ApplyActiveEffect(slot.Item);
            slot.Use();

            OnActiveItemUsed?.Invoke(slotIndex, slot.Item);
        }

        private void ApplyActiveEffect(ItemData item)
        {
            // Apply temporary effects
            if (item.itemName.Contains("Health"))
            {
                playerHealth?.Heal(item.effectValue);
            }
            else if (item.itemName.Contains("Speed"))
            {
                // Would need a buff system for temporary effects
                StartCoroutine(ApplyTemporarySpeedBuff(item.effectValue / 100f, item.duration));
            }
            else if (item.itemName.Contains("Shield"))
            {
                // Would need invincibility system
            }
        }

        private System.Collections.IEnumerator ApplyTemporarySpeedBuff(float multiplier, float duration)
        {
            if (playerController == null) yield break;

            playerController.SpeedMultiplier *= (1f + multiplier);
            yield return new WaitForSeconds(duration);
            playerController.SpeedMultiplier /= (1f + multiplier);
        }

        public Dictionary<ItemData, int> GetPassiveItems()
        {
            return new Dictionary<ItemData, int>(passiveItems);
        }

        public List<ActiveItemSlot> GetActiveItems()
        {
            return new List<ActiveItemSlot>(activeItems);
        }

        public void Reset()
        {
            passiveItems.Clear();
            activeItems.Clear();
        }
    }

    [Serializable]
    public class ActiveItemSlot
    {
        public ItemData Item { get; private set; }
        public float CurrentCooldown { get; private set; }
        public bool IsReady => CurrentCooldown <= 0;
        public float CooldownProgress => Item.cooldown > 0 ? 1f - (CurrentCooldown / Item.cooldown) : 1f;

        public ActiveItemSlot(ItemData item)
        {
            Item = item;
            CurrentCooldown = 0;
        }

        public void Use()
        {
            CurrentCooldown = Item.cooldown;
        }

        public void UpdateCooldown(float deltaTime)
        {
            if (CurrentCooldown > 0)
            {
                CurrentCooldown -= deltaTime;
            }
        }
    }
}
