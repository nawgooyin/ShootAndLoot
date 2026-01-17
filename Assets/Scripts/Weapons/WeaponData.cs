using UnityEngine;

namespace ShootAndLoot.Weapons
{
    [CreateAssetMenu(fileName = "New Weapon", menuName = "ShootAndLoot/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("Basic Info")]
        public string weaponName = "Pistol";
        public Sprite icon;
        public GameObject prefab;

        [Header("Stats")]
        public float damage = 10f;
        public float fireRate = 5f; // Shots per second
        public float range = 100f;
        public int magazineSize = 12;
        public float reloadTime = 1.5f;
        public bool hasUnlimitedAmmo = false;

        [Header("Spread")]
        public float spreadAngle = 1f;
        public int bulletsPerShot = 1; // For shotguns

        [Header("Special Properties")]
        public bool isPiercing = false;
        public bool isExplosive = false;
        public float explosionRadius = 0f;
        public bool isAutomatic = false;

        [Header("Audio/Visual")]
        public AudioClip fireSound;
        public AudioClip reloadSound;
        public GameObject muzzleFlashPrefab;
        public GameObject impactEffectPrefab;
    }
}
