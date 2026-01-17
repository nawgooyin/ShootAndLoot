using UnityEngine;

namespace ShootAndLoot.Items
{
    public class ItemPickup : MonoBehaviour
    {
        [SerializeField] private ItemData itemData;
        [SerializeField] private float rotateSpeed = 90f;
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float bobHeight = 0.2f;

        private Vector3 startPosition;

        private void Start()
        {
            startPosition = transform.position;
        }

        private void Update()
        {
            // Rotate
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);

            // Bob up and down
            float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;

            ApplyItem(other.gameObject);
            Destroy(gameObject);
        }

        private void ApplyItem(GameObject player)
        {
            if (itemData == null) return;

            switch (itemData.itemType)
            {
                case ItemType.Consumable:
                    ApplyConsumable(player);
                    break;

                case ItemType.Passive:
                    ApplyPassive(player);
                    break;

                case ItemType.Active:
                    // Add to player's active item slot
                    var itemManager = player.GetComponent<ItemManager>();
                    itemManager?.AddActiveItem(itemData);
                    break;

                case ItemType.Weapon:
                    // Add weapon to player
                    var weaponManager = player.GetComponent<Weapons.WeaponManager>();
                    // Weapon pickup would need weapon prefab instantiation
                    break;
            }
        }

        private void ApplyConsumable(GameObject player)
        {
            // Currently just handles health packs
            var health = player.GetComponent<Player.PlayerHealth>();
            if (health != null)
            {
                health.Heal(itemData.effectValue);
            }
        }

        private void ApplyPassive(GameObject player)
        {
            var itemManager = player.GetComponent<ItemManager>();
            itemManager?.AddPassiveItem(itemData);
        }

        public void SetItemData(ItemData data)
        {
            itemData = data;
        }
    }
}
