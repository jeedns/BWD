using System;
using BWD.Buildings;
using BWD.Valuables;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BWD
{
    public class PlayerBuildingInspectUI : MonoBehaviour
    {
        [Serializable]
        struct TextSetting
        {
            public TMP_Text Renderer;
            public string Format;
        }

        [SerializeField] private TextSetting nameSetting;
        [SerializeField] private TextSetting descriptionSetting;
        [SerializeField] private TextSetting sellPriceSetting;
        [SerializeField] private TextSetting tierSetting;
        [SerializeField] private TextSetting upgradeSetting;
        [SerializeField] private TextSetting damageSetting;
        [SerializeField] private TextSetting speedSetting;
        [SerializeField] private TextSetting rangeSetting;
        [SerializeField] private Button sellButton;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private Button stopInspectButton;

        private Building building;
        private PlayerTierOwner playerTierOwner;

        void Awake()
        {
            building = PlayerController.Instance.CurrentInspectable.GetComponentInParent<Building>();
            
            TowerDefenseGameState.EventPhaseChange += OnTowerDefensePhaseChange;
            
            if (sellButton != null)
            {
                sellButton.onClick.AddListener(OnSellButtonClicked);    
            }

            if (upgradeButton != null)
            {
                upgradeButton.onClick.AddListener(OnUpgradeButtonClicked);
            }
            
            if (stopInspectButton != null)
            {
                stopInspectButton.onClick.AddListener(OnStopInspectButtonClicked);
            }
            
            if (PlayerController.Instance.CurrentInspectable == null)
            {
                gameObject.SetActive(false);
                return;
            }
            
            if (building == null)
            {
                gameObject.SetActive(false);
                return;
            }
            

            IValuable buildingValuable = building.GetComponent<IValuable>();
            RefreshText(nameSetting, building.DisplayName);
            RefreshText(descriptionSetting, building.Description);
            RefreshText(sellPriceSetting, buildingValuable == null ? string.Empty : buildingValuable.SellPrice.ToString());
            RefreshSellButton();
            
            playerTierOwner = building.GetComponent<PlayerTierOwner>();
            
            if (playerTierOwner != null)
            {
                playerTierOwner.EventStatsChange += OnPlayerTierStatsChange;
                playerTierOwner.EventUpgrade += OnUpgrade;
            }
            
            RefreshTierStats();
            RefreshUpgradeButton();
        }

        void OnDestroy()
        {
            TowerDefenseGameState.EventPhaseChange -= OnTowerDefensePhaseChange;
            
            if (sellButton != null)
            {
                sellButton.onClick.RemoveListener(OnSellButtonClicked);    
            }
            
            if (upgradeButton != null)
            {
                upgradeButton.onClick.AddListener(OnUpgradeButtonClicked);
            }
            
            if (stopInspectButton != null)
            {
                stopInspectButton.onClick.RemoveListener(OnStopInspectButtonClicked);
            }

            if (playerTierOwner != null)
            {
                playerTierOwner.EventStatsChange -= OnPlayerTierStatsChange;
                playerTierOwner.EventUpgrade += OnUpgrade;
            }
        }

        private void OnUpgradeButtonClicked()
        {
            PlayerController.Instance.UpgradePlayerTierOwner(playerTierOwner);
        }

        private void OnPlayerTierStatsChange()
        {
            RefreshTierStats();
        }

        private void RefreshTierStats()
        {
            if (playerTierOwner != null)
            {
                RefreshText(tierSetting, playerTierOwner.CurrentTierPoint);
                RefreshText(upgradeSetting, playerTierOwner.UpgradePrice);
                RefreshText(damageSetting, playerTierOwner.Damage);
                RefreshText(speedSetting, playerTierOwner.Speed);
                RefreshText(rangeSetting, playerTierOwner.Range);
            }       
        }

        private void OnTowerDefensePhaseChange()
        {
            RefreshSellButton();
            RefreshUpgradeButton();
        }

        private void OnStopInspectButtonClicked()
        {
            PlayerController.Instance.Inspect(null);
        }

        private void RefreshText(TextSetting setting, object content)
        {
            if (setting.Renderer.text != null)
            {
                setting.Renderer.text = string.Format(setting.Format, content);
            }            
        }

        private void RefreshSellButton()
        {
            if (sellButton != null)
            {
                sellButton.gameObject.SetActive(TowerDefenseGameState.Instance.Phase == TowerDefensePhase.Building);
            }
        }

        private void RefreshUpgradeButton()
        {
            if (upgradeButton != null && playerTierOwner != null)
            {
                upgradeButton.gameObject.SetActive(playerTierOwner.CanUpgrade());
            }
        }
        
        private void OnSellButtonClicked()
        {
            PlayerController.Instance.SellBuilding(building);
        }

        private void OnUpgrade()
        {
            RefreshUpgradeButton();
        }
    }
}