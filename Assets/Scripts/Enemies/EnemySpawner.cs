using UnityEngine;
using System.Collections.Generic;

namespace ShootAndLoot.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private float spawnRadius = 20f;
        [SerializeField] private float minSpawnDistance = 10f;
        [SerializeField] private float waveInterval = 30f;
        [SerializeField] private float miniBossInterval = 120f; // 2 minutes
        [SerializeField] private float finalBossTime = 600f; // 10 minutes

        [Header("Enemy Types")]
        [SerializeField] private List<EnemyData> basicEnemies = new List<EnemyData>();
        [SerializeField] private List<EnemyData> eliteEnemies = new List<EnemyData>();
        [SerializeField] private EnemyData miniBoss;
        [SerializeField] private EnemyData finalBoss;

        [Header("Scaling")]
        [SerializeField] private int baseEnemiesPerWave = 5;
        [SerializeField] private int enemiesPerWaveIncrease = 2;
        [SerializeField] private float healthScalePerWave = 0.1f;
        [SerializeField] private float damageScalePerWave = 0.05f;

        private Transform player;
        private int currentWave = 0;
        private float nextWaveTime;
        private float nextMiniBossTime;
        private float gameStartTime;
        private bool finalBossSpawned = false;
        private int activeEnemyCount = 0;

        public int CurrentWave => currentWave;
        public int ActiveEnemies => activeEnemyCount;
        public float TimeElapsed => Time.time - gameStartTime;

        private void Start()
        {
            gameStartTime = Time.time;
            nextWaveTime = Time.time + 3f; // First wave after 3 seconds
            nextMiniBossTime = Time.time + miniBossInterval;

            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }

            Enemy.OnEnemyKilled += HandleEnemyKilled;
        }

        private void OnDestroy()
        {
            Enemy.OnEnemyKilled -= HandleEnemyKilled;
        }

        private void Update()
        {
            if (player == null) return;

            // Wave spawning
            if (Time.time >= nextWaveTime)
            {
                SpawnWave();
                nextWaveTime = Time.time + waveInterval;
            }

            // Mini-boss spawning
            if (Time.time >= nextMiniBossTime && miniBoss != null)
            {
                SpawnMiniBoss();
                nextMiniBossTime = Time.time + miniBossInterval;
            }

            // Final boss
            if (!finalBossSpawned && TimeElapsed >= finalBossTime && finalBoss != null)
            {
                SpawnFinalBoss();
            }
        }

        private void SpawnWave()
        {
            currentWave++;

            int enemyCount = baseEnemiesPerWave + (currentWave * enemiesPerWaveIncrease);
            float healthMult = 1f + (currentWave * healthScalePerWave);
            float damageMult = 1f + (currentWave * damageScalePerWave);

            // Determine which enemy types to use based on wave
            List<EnemyData> availableEnemies = new List<EnemyData>(basicEnemies);

            // Add elite enemies after wave 3
            if (currentWave >= 3 && eliteEnemies.Count > 0)
            {
                availableEnemies.AddRange(eliteEnemies);
            }

            for (int i = 0; i < enemyCount; i++)
            {
                if (availableEnemies.Count == 0) break;

                EnemyData enemyData = availableEnemies[Random.Range(0, availableEnemies.Count)];
                SpawnEnemy(enemyData, healthMult, damageMult);
            }
        }

        private void SpawnEnemy(EnemyData enemyData, float healthMult = 1f, float damageMult = 1f)
        {
            if (enemyData == null || enemyData.prefab == null) return;

            Vector3 spawnPos = GetSpawnPosition();
            if (spawnPos == Vector3.zero) return;

            GameObject enemyObj = Instantiate(enemyData.prefab, spawnPos, Quaternion.identity);
            var enemy = enemyObj.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.Initialize(enemyData, healthMult, damageMult);
                activeEnemyCount++;
            }
        }

        private void SpawnMiniBoss()
        {
            if (miniBoss == null) return;

            float healthMult = 1f + (currentWave * healthScalePerWave * 0.5f);
            SpawnEnemy(miniBoss, healthMult, 1f);
        }

        private void SpawnFinalBoss()
        {
            if (finalBoss == null) return;

            finalBossSpawned = true;
            SpawnEnemy(finalBoss, 1f, 1f);

            // Notify game manager that final boss is spawned
            Systems.GameManager.Instance?.OnFinalBossSpawned();
        }

        private Vector3 GetSpawnPosition()
        {
            for (int attempts = 0; attempts < 10; attempts++)
            {
                float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
                float distance = Random.Range(minSpawnDistance, spawnRadius);

                Vector3 offset = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                Vector3 spawnPos = player.position + offset;

                // Raycast down to find ground
                if (Physics.Raycast(spawnPos + Vector3.up * 10f, Vector3.down, out RaycastHit hit, 20f))
                {
                    return hit.point;
                }
            }

            return Vector3.zero;
        }

        private void HandleEnemyKilled(Enemy enemy)
        {
            activeEnemyCount--;

            // Check if final boss was killed
            if (enemy.Data == finalBoss)
            {
                Systems.GameManager.Instance?.OnFinalBossDefeated();
            }
        }

        public void StopSpawning()
        {
            enabled = false;
        }
    }
}
