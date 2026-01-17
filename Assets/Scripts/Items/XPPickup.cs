using UnityEngine;

namespace ShootAndLoot.Items
{
    public class XPPickup : MonoBehaviour
    {
        [SerializeField] private int xpValue = 10;
        [SerializeField] private float moveSpeed = 10f;
        [SerializeField] private float collectRadius = 1f;
        [SerializeField] private float magnetRadius = 5f;

        private Transform player;
        private bool isBeingCollected = false;

        public static float MagnetRadiusBonus { get; set; } = 0f;

        private void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        private void Update()
        {
            if (player == null) return;

            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            float effectiveMagnetRadius = magnetRadius + MagnetRadiusBonus;

            // Auto-collect when in magnet range
            if (distanceToPlayer <= effectiveMagnetRadius)
            {
                isBeingCollected = true;
            }

            // Move toward player when being collected
            if (isBeingCollected)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    player.position,
                    moveSpeed * Time.deltaTime
                );

                // Collect when close enough
                if (distanceToPlayer <= collectRadius)
                {
                    Collect();
                }
            }
        }

        private void Collect()
        {
            Systems.XPSystem.Instance?.AddXP(xpValue);
            Destroy(gameObject);
        }

        public void SetValue(int value)
        {
            xpValue = value;
        }
    }
}
