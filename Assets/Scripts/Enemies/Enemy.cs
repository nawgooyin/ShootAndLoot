using UnityEngine;
using UnityEngine.AI;
using System;

namespace ShootAndLoot.Enemies
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyData enemyData;

        private NavMeshAgent agent;
        private Transform player;
        private float currentHealth;
        private float nextAttackTime;
        private bool isDead = false;

        public EnemyData Data => enemyData;
        public bool IsDead => isDead;

        public static event Action<Enemy> OnEnemyKilled;
        public event Action<float, bool> OnDamaged; // damage, isCrit

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            if (enemyData != null)
            {
                currentHealth = enemyData.maxHealth;
                agent.speed = enemyData.moveSpeed;
            }

            // Find player
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        private void Update()
        {
            if (isDead || player == null) return;

            float distanceToPlayer = Vector3.Distance(transform.position, player.position);

            // Move toward player
            if (distanceToPlayer > enemyData.attackRange)
            {
                agent.SetDestination(player.position);
                agent.isStopped = false;
            }
            else
            {
                agent.isStopped = true;
                TryAttack();
            }

            // Shooter behavior
            if (enemyData.canShoot && distanceToPlayer <= enemyData.shootRange)
            {
                TryShoot();
            }
        }

        private void TryAttack()
        {
            if (Time.time < nextAttackTime) return;

            nextAttackTime = Time.time + enemyData.attackCooldown;

            // Deal damage to player
            var playerHealth = player.GetComponent<Player.PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(enemyData.damage);
            }

            if (enemyData.attackSound != null)
            {
                AudioSource.PlayClipAtPoint(enemyData.attackSound, transform.position);
            }
        }

        private void TryShoot()
        {
            if (Time.time < nextAttackTime) return;
            if (enemyData.projectilePrefab == null) return;

            nextAttackTime = Time.time + enemyData.attackCooldown;

            // Spawn projectile aimed at player
            Vector3 direction = (player.position - transform.position).normalized;
            GameObject projectile = Instantiate(
                enemyData.projectilePrefab,
                transform.position + Vector3.up + direction,
                Quaternion.LookRotation(direction)
            );

            // Projectile handles its own movement and damage
        }

        public void TakeDamage(float damage, bool isCrit = false)
        {
            if (isDead) return;

            currentHealth -= damage;
            OnDamaged?.Invoke(damage, isCrit);

            // Spawn damage number (handled by UI system)

            if (enemyData.hitSound != null)
            {
                AudioSource.PlayClipAtPoint(enemyData.hitSound, transform.position);
            }

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            isDead = true;
            agent.isStopped = true;

            // Explode if exploder type
            if (enemyData.explodesOnDeath)
            {
                Explode();
            }

            // Spawn XP
            SpawnXP();

            // Death effect
            if (enemyData.deathEffectPrefab != null)
            {
                Instantiate(enemyData.deathEffectPrefab, transform.position, Quaternion.identity);
            }

            // Death sound
            if (enemyData.deathSound != null)
            {
                AudioSource.PlayClipAtPoint(enemyData.deathSound, transform.position);
            }

            OnEnemyKilled?.Invoke(this);

            Destroy(gameObject);
        }

        private void Explode()
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, enemyData.explosionRadius);

            foreach (var col in colliders)
            {
                // Damage player if in range
                var playerHealth = col.GetComponent<Player.PlayerHealth>();
                if (playerHealth != null)
                {
                    float distance = Vector3.Distance(transform.position, col.transform.position);
                    float damagePercent = 1f - (distance / enemyData.explosionRadius);
                    playerHealth.TakeDamage(enemyData.explosionDamage * damagePercent);
                }
            }
        }

        private void SpawnXP()
        {
            if (enemyData.xpPrefab != null)
            {
                GameObject xp = Instantiate(enemyData.xpPrefab, transform.position, Quaternion.identity);
                var xpPickup = xp.GetComponent<Items.XPPickup>();
                if (xpPickup != null)
                {
                    xpPickup.SetValue(enemyData.xpValue);
                }
            }
        }

        public void Initialize(EnemyData data, float healthMultiplier = 1f, float damageMultiplier = 1f)
        {
            enemyData = data;
            currentHealth = data.maxHealth * healthMultiplier;
            agent.speed = data.moveSpeed;
            // Store damage multiplier for attacks
        }
    }
}
