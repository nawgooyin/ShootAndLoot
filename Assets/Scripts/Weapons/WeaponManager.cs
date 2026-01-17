using UnityEngine;
using System;
using System.Collections.Generic;

namespace ShootAndLoot.Weapons
{
    public class WeaponManager : MonoBehaviour
    {
        [SerializeField] private Transform weaponHolder;
        [SerializeField] private List<Weapon> startingWeapons = new List<Weapon>();

        private List<Weapon> weapons = new List<Weapon>();
        private int currentWeaponIndex = 0;
        private Weapon currentWeapon;

        public Weapon CurrentWeapon => currentWeapon;
        public int WeaponCount => weapons.Count;

        public event Action<Weapon> OnWeaponChanged;
        public event Action<Weapon> OnWeaponAdded;

        private void Start()
        {
            // Initialize starting weapons
            foreach (var weapon in startingWeapons)
            {
                if (weapon != null)
                {
                    weapons.Add(weapon);
                    weapon.gameObject.SetActive(false);
                }
            }

            if (weapons.Count > 0)
            {
                EquipWeapon(0);
            }
        }

        private void Update()
        {
            HandleInput();
        }

        private void HandleInput()
        {
            // Fire input
            if (currentWeapon != null)
            {
                if (currentWeapon.Data.isAutomatic)
                {
                    if (Input.GetButton("Fire1"))
                    {
                        currentWeapon.TryFire();
                    }
                }
                else
                {
                    if (Input.GetButtonDown("Fire1"))
                    {
                        currentWeapon.TryFire();
                    }
                }

                // Reload
                if (Input.GetKeyDown(KeyCode.R))
                {
                    currentWeapon.StartReload();
                }
            }

            // Weapon switching with scroll wheel
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0f)
            {
                SwitchWeapon(1);
            }
            else if (scroll < 0f)
            {
                SwitchWeapon(-1);
            }

            // Weapon switching with number keys
            for (int i = 0; i < Mathf.Min(9, weapons.Count); i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    EquipWeapon(i);
                }
            }
        }

        private void SwitchWeapon(int direction)
        {
            if (weapons.Count <= 1) return;

            int newIndex = currentWeaponIndex + direction;
            if (newIndex >= weapons.Count) newIndex = 0;
            if (newIndex < 0) newIndex = weapons.Count - 1;

            EquipWeapon(newIndex);
        }

        private void EquipWeapon(int index)
        {
            if (index < 0 || index >= weapons.Count) return;

            // Disable current weapon
            if (currentWeapon != null)
            {
                currentWeapon.gameObject.SetActive(false);
            }

            // Enable new weapon
            currentWeaponIndex = index;
            currentWeapon = weapons[index];
            currentWeapon.gameObject.SetActive(true);

            OnWeaponChanged?.Invoke(currentWeapon);
        }

        public void AddWeapon(Weapon weapon)
        {
            if (weapon == null) return;

            weapon.transform.SetParent(weaponHolder);
            weapon.transform.localPosition = Vector3.zero;
            weapon.transform.localRotation = Quaternion.identity;
            weapon.gameObject.SetActive(false);

            weapons.Add(weapon);
            OnWeaponAdded?.Invoke(weapon);
        }

        public void ApplyDamageUpgrade(float multiplier)
        {
            foreach (var weapon in weapons)
            {
                weapon.DamageMultiplier *= multiplier;
            }
        }

        public void ApplyFireRateUpgrade(float multiplier)
        {
            foreach (var weapon in weapons)
            {
                weapon.FireRateMultiplier *= multiplier;
            }
        }

        public void ApplyCritUpgrade(float bonusChance)
        {
            foreach (var weapon in weapons)
            {
                weapon.CritChance += bonusChance;
            }
        }

        public void ApplyMultishotUpgrade(int bonusBullets)
        {
            foreach (var weapon in weapons)
            {
                weapon.BonusBulletsPerShot += bonusBullets;
            }
        }
    }
}
