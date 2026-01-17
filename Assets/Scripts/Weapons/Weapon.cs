using UnityEngine;
using System;

namespace ShootAndLoot.Weapons
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private WeaponData weaponData;
        [SerializeField] private Transform firePoint;
        [SerializeField] private LayerMask hitMask;

        private int currentAmmo;
        private float nextFireTime;
        private bool isReloading;

        public WeaponData Data => weaponData;
        public int CurrentAmmo => currentAmmo;
        public bool IsReloading => isReloading;
        public bool CanFire => !isReloading && currentAmmo > 0 && Time.time >= nextFireTime;

        // Upgrade multipliers
        public float DamageMultiplier { get; set; } = 1f;
        public float FireRateMultiplier { get; set; } = 1f;
        public int BonusBulletsPerShot { get; set; } = 0;
        public float CritChance { get; set; } = 0f;
        public float CritMultiplier { get; set; } = 2f;

        public event Action<int, int> OnAmmoChanged; // current, max
        public event Action OnFire;
        public event Action OnReloadStart;
        public event Action OnReloadComplete;

        private void Awake()
        {
            if (weaponData != null)
            {
                currentAmmo = weaponData.magazineSize;
            }
        }

        private void OnEnable()
        {
            isReloading = false;
            OnAmmoChanged?.Invoke(currentAmmo, weaponData.magazineSize);
        }

        public void TryFire()
        {
            if (!CanFire) return;

            if (weaponData.hasUnlimitedAmmo || currentAmmo > 0)
            {
                Fire();
            }
        }

        private void Fire()
        {
            float fireInterval = 1f / (weaponData.fireRate * FireRateMultiplier);
            nextFireTime = Time.time + fireInterval;

            if (!weaponData.hasUnlimitedAmmo)
            {
                currentAmmo--;
                OnAmmoChanged?.Invoke(currentAmmo, weaponData.magazineSize);
            }

            int totalBullets = weaponData.bulletsPerShot + BonusBulletsPerShot;

            for (int i = 0; i < totalBullets; i++)
            {
                FireBullet();
            }

            // Muzzle flash
            if (weaponData.muzzleFlashPrefab != null && firePoint != null)
            {
                GameObject flash = Instantiate(weaponData.muzzleFlashPrefab, firePoint.position, firePoint.rotation);
                Destroy(flash, 0.1f);
            }

            // Sound
            if (weaponData.fireSound != null)
            {
                AudioSource.PlayClipAtPoint(weaponData.fireSound, transform.position);
            }

            OnFire?.Invoke();
        }

        private void FireBullet()
        {
            Vector3 direction = firePoint.forward;

            // Apply spread
            if (weaponData.spreadAngle > 0)
            {
                float spreadX = Random.Range(-weaponData.spreadAngle, weaponData.spreadAngle);
                float spreadY = Random.Range(-weaponData.spreadAngle, weaponData.spreadAngle);
                direction = Quaternion.Euler(spreadX, spreadY, 0) * direction;
            }

            if (Physics.Raycast(firePoint.position, direction, out RaycastHit hit, weaponData.range, hitMask))
            {
                // Calculate damage
                float damage = weaponData.damage * DamageMultiplier;

                // Critical hit check
                bool isCrit = Random.value < CritChance;
                if (isCrit)
                {
                    damage *= CritMultiplier;
                }

                // Apply damage to enemy
                var enemy = hit.collider.GetComponentInParent<Enemies.Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage, isCrit);
                }

                // Explosion for explosive weapons
                if (weaponData.isExplosive && weaponData.explosionRadius > 0)
                {
                    Explode(hit.point, damage);
                }

                // Impact effect
                if (weaponData.impactEffectPrefab != null)
                {
                    GameObject impact = Instantiate(weaponData.impactEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                    Destroy(impact, 2f);
                }
            }
        }

        private void Explode(Vector3 center, float baseDamage)
        {
            Collider[] colliders = Physics.OverlapSphere(center, weaponData.explosionRadius, hitMask);

            foreach (var col in colliders)
            {
                var enemy = col.GetComponentInParent<Enemies.Enemy>();
                if (enemy != null)
                {
                    float distance = Vector3.Distance(center, col.transform.position);
                    float damagePercent = 1f - (distance / weaponData.explosionRadius);
                    enemy.TakeDamage(baseDamage * damagePercent, false);
                }
            }
        }

        public void StartReload()
        {
            if (isReloading || currentAmmo == weaponData.magazineSize) return;

            isReloading = true;
            OnReloadStart?.Invoke();

            if (weaponData.reloadSound != null)
            {
                AudioSource.PlayClipAtPoint(weaponData.reloadSound, transform.position);
            }

            Invoke(nameof(FinishReload), weaponData.reloadTime);
        }

        private void FinishReload()
        {
            currentAmmo = weaponData.magazineSize;
            isReloading = false;
            OnAmmoChanged?.Invoke(currentAmmo, weaponData.magazineSize);
            OnReloadComplete?.Invoke();
        }

        public void SetWeaponData(WeaponData data)
        {
            weaponData = data;
            currentAmmo = data.magazineSize;
            OnAmmoChanged?.Invoke(currentAmmo, weaponData.magazineSize);
        }
    }
}
