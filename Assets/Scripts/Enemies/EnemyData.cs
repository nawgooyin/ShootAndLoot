using UnityEngine;

namespace ShootAndLoot.Enemies
{
    [CreateAssetMenu(fileName = "New Enemy", menuName = "ShootAndLoot/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Basic Info")]
        public string enemyName = "Walker";
        public GameObject prefab;

        [Header("Stats")]
        public float maxHealth = 20f;
        public float moveSpeed = 3f;
        public float damage = 10f;
        public float attackRange = 1.5f;
        public float attackCooldown = 1f;

        [Header("XP")]
        public int xpValue = 10;
        public GameObject xpPrefab;

        [Header("Behavior")]
        public EnemyType enemyType = EnemyType.Walker;
        public bool canShoot = false;
        public float shootRange = 10f;
        public GameObject projectilePrefab;

        [Header("On Death")]
        public bool explodesOnDeath = false;
        public float explosionRadius = 3f;
        public float explosionDamage = 20f;

        [Header("Audio/Visual")]
        public AudioClip hitSound;
        public AudioClip deathSound;
        public AudioClip attackSound;
        public GameObject deathEffectPrefab;
    }

    public enum EnemyType
    {
        Walker,     // Basic enemy, walks toward player
        Runner,     // Fast enemy
        Tank,       // High HP, slow
        Shooter,    // Ranged attacks
        Exploder,   // Explodes on death
        Boss        // Special boss enemy
    }
}
