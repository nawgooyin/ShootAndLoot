using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ShootAndLoot.UI
{
    public class UpgradeCardUI : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private TextMeshProUGUI rarityText;
        [SerializeField] private Image rarityBorder;
        [SerializeField] private Button selectButton;

        private Systems.UpgradeData upgradeData;

        public void Setup(Systems.UpgradeData upgrade)
        {
            upgradeData = upgrade;

            if (nameText != null)
            {
                nameText.text = upgrade.upgradeName;
            }

            if (descriptionText != null)
            {
                descriptionText.text = upgrade.description;
            }

            if (iconImage != null && upgrade.icon != null)
            {
                iconImage.sprite = upgrade.icon;
            }

            if (rarityText != null)
            {
                rarityText.text = upgrade.rarity.ToString();
                rarityText.color = upgrade.RarityColor;
            }

            if (rarityBorder != null)
            {
                rarityBorder.color = upgrade.RarityColor;
            }

            if (selectButton != null)
            {
                selectButton.onClick.AddListener(OnSelect);
            }
        }

        private void OnSelect()
        {
            Systems.UpgradeManager.Instance?.SelectUpgrade(upgradeData);
        }

        private void OnDestroy()
        {
            if (selectButton != null)
            {
                selectButton.onClick.RemoveListener(OnSelect);
            }
        }
    }
}
