using System;
using TMPro;
using UnityEngine;

namespace BWD
{
    public class PlayerHUD : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        [SerializeField] private GameObject inventoryUIRoot;
        [SerializeField] private HealthUI healthBar;
        
        public PlayerController PlayerController => playerController;

        void Awake()
        {
            TowerDefenseGameState.EventPhaseChange += OnPhaseChange;
        }

        void OnDestroy()
        {
            TowerDefenseGameState.EventPhaseChange -= OnPhaseChange;
        }

        void Start()
        {
            healthBar.HealthOwner = playerController.PlayerBase.HealthOwner;
        }

        private void OnPhaseChange()
        {
            inventoryUIRoot.SetActive(TowerDefenseGameState.Instance.Phase == TowerDefensePhase.Building);
        }
    }
}