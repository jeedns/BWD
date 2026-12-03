using System;
using BWD.Buildings;
using BWD.Health;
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
        [SerializeField] private Button sellButton;
        [SerializeField] private Button stopInspectButton;

        private Building building;

        void Awake()
        {
            TowerDefenseGameState.EventPhaseChange += OnTowerDefensePhaseChange;
            
            if (sellButton != null)
            {
                sellButton.onClick.AddListener(OnSellButtonClicked);    
            }
            
            if (stopInspectButton != null)
            {
                stopInspectButton.onClick.AddListener(OnStopInspectButtonClicked);
            }
        }

        void OnDestroy()
        {
            TowerDefenseGameState.EventPhaseChange -= OnTowerDefensePhaseChange;
            
            if (sellButton != null)
            {
                sellButton.onClick.RemoveListener(OnSellButtonClicked);    
            }
            
            if (stopInspectButton != null)
            {
                stopInspectButton.onClick.RemoveListener(OnStopInspectButtonClicked);
            }
        }


        private void OnTowerDefensePhaseChange()
        {
            RefreshSellButton();
        }

        private void OnStopInspectButtonClicked()
        {
            PlayerController.Instance.Inspect(null);
        }

        void Start()
        {
            if (PlayerController.Instance.CurrentInspectable == null)
            {
                gameObject.SetActive(false);
                return;
            }
            
            building = PlayerController.Instance.CurrentInspectable.GetComponentInParent<Building>();

            if (building == null)
            {
                gameObject.SetActive(false);
                return;
            }

            IValuable buildingValuable = building.GetComponent<IValuable>();
            InitTextSetting(nameSetting, building.DisplayName);
            InitTextSetting(descriptionSetting, building.Description);
            InitTextSetting(sellPriceSetting, buildingValuable == null ? string.Empty : buildingValuable.SellPrice.ToString());
            RefreshSellButton();
        }

        private void InitTextSetting(TextSetting setting, string content)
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
        
        private void OnSellButtonClicked()
        {
            PlayerController.Instance.SellBuilding(building);
        }
    }
}