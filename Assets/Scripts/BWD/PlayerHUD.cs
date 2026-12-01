using System;
using TMPro;
using UnityEngine;

namespace BWD
{
    public class PlayerHUD : MonoBehaviour
    {
        [SerializeField] private GameObject inventoryUIRoot;
        [SerializeField] private HealthUI healthBar;
        
        void Awake()
        {
            PlayerController.EventSelectBuildingSlot += OnSelectBuildingSlot;
            TowerDefenseGameState.EventPhaseChange += OnPhaseChange;
        }

        void OnDestroy()
        {
            PlayerController.EventSelectBuildingSlot -= OnSelectBuildingSlot;
            TowerDefenseGameState.EventPhaseChange -= OnPhaseChange;
        }

        private void OnSelectBuildingSlot()
        {
            RefreshInventoryUI();
        }

        void Start()
        {
            healthBar.HealthOwner = PlayerController.Instance.PlayerBase.HealthOwner;
        }

        private void OnPhaseChange()
        {
            RefreshInventoryUI();
        }

        private void RefreshInventoryUI()
        {
            inventoryUIRoot.SetActive(TowerDefenseGameState.Instance.Phase == TowerDefensePhase.Building && 
                                      PlayerController.Instance.SelectedBuilding == null);
        }
    }
}