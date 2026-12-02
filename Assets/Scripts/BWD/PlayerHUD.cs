using System;
using TMPro;
using UnityEngine;

namespace BWD
{
    public class PlayerHUD : MonoBehaviour
    {
        [SerializeField] private GameObject gameplayUIRoot;
        [SerializeField] private GameObject inventoryUIRoot;
        [SerializeField] private HealthUI healthBar;
        
        void Awake()
        {
            PlayerController.EventSelectBuildingSlot += OnSelectBuildingSlot;
            TowerDefenseGameState.EventPhaseChange += OnPhaseChange;
            TowerDefenseGameState.EventGameFinished += OnGameFinished;
        }

        void OnDestroy()
        {
            PlayerController.EventSelectBuildingSlot -= OnSelectBuildingSlot;
            TowerDefenseGameState.EventPhaseChange -= OnPhaseChange;
            TowerDefenseGameState.EventGameFinished -= OnGameFinished;
        }

        private void OnGameFinished(bool won)
        {
            gameplayUIRoot.SetActive(false);
        }

        private void OnSelectBuildingSlot()
        {
            RefreshInventoryUI();
        }

        void Start()
        {
            healthBar.HealthOwner = PlayerController.Instance.PlayerBase.HealthOwner;
            RefreshInventoryUI();
            gameplayUIRoot.SetActive(true);
        }

        private void OnPhaseChange()
        {
            RefreshInventoryUI();
        }

        private void RefreshInventoryUI()
        {
            inventoryUIRoot.SetActive(TowerDefenseGameState.Instance.Phase == TowerDefensePhase.Building && 
                                      PlayerController.Instance.BuildingToPlace == null);
        }
    }
}