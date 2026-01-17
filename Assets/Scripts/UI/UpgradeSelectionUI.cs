using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace ShootAndLoot.UI
{
    public class UpgradeSelectionUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Transform cardContainer;
        [SerializeField] private GameObject upgradeCardPrefab;

        private List<GameObject> currentCards = new List<GameObject>();

        private void Start()
        {
            if (Systems.UpgradeManager.Instance != null)
            {
                Systems.UpgradeManager.Instance.OnUpgradeSelectionShown += ShowUpgrades;
                Systems.UpgradeManager.Instance.OnUpgradeSelectionHidden += HidePanel;
            }

            HidePanel();
        }

        private void OnDestroy()
        {
            if (Systems.UpgradeManager.Instance != null)
            {
                Systems.UpgradeManager.Instance.OnUpgradeSelectionShown -= ShowUpgrades;
                Systems.UpgradeManager.Instance.OnUpgradeSelectionHidden -= HidePanel;
            }
        }

        private void ShowUpgrades(List<Systems.UpgradeData> upgrades)
        {
            ClearCards();
            panel.SetActive(true);

            foreach (var upgrade in upgrades)
            {
                CreateUpgradeCard(upgrade);
            }
        }

        private void CreateUpgradeCard(Systems.UpgradeData upgrade)
        {
            if (upgradeCardPrefab == null || cardContainer == null) return;

            GameObject card = Instantiate(upgradeCardPrefab, cardContainer);
            currentCards.Add(card);

            // Set up card UI
            var cardUI = card.GetComponent<UpgradeCardUI>();
            if (cardUI != null)
            {
                cardUI.Setup(upgrade);
            }
        }

        private void ClearCards()
        {
            foreach (var card in currentCards)
            {
                Destroy(card);
            }
            currentCards.Clear();
        }

        private void HidePanel()
        {
            panel.SetActive(false);
            ClearCards();
        }
    }
}
