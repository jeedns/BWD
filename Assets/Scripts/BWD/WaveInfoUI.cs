using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BWD
{
    public class WaveInfoUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text waveNumText;
        [SerializeField] private TMP_Text phaseText;
        [SerializeField] private string waveFormat = "{0}/{1}";
        [SerializeField] private string buildingPhaseContent = "Building Phase - Build your defenses!";
        [SerializeField] private string defendingPhaseContent = "Defending Phase - Here comes the zombies!";
        [SerializeField] private Button readyButton;

        void Awake()
        {
            readyButton.onClick.AddListener(OnReadyButtonClicked);
            TowerDefenseGameState.EventPhaseChange += OnPhaseChange;
            PlayerController.EventSelectBuildingSlot += OnPlayerSelectBuildingSlot;
            PlayerController.EventInspect += OnPlayerInspect;
        }

        void Start()
        {
            Refresh();    
        }

        void OnDestroy()
        {
            readyButton.onClick.RemoveListener(OnReadyButtonClicked);
            TowerDefenseGameState.EventPhaseChange -= OnPhaseChange;
            PlayerController.EventSelectBuildingSlot += OnPlayerSelectBuildingSlot;
            PlayerController.EventInspect += OnPlayerInspect;
        }

        private void OnPhaseChange()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (waveNumText != null)
            {
                waveNumText.text = string.Format(waveFormat, TowerDefenseGameState.Instance.CurrentWaveNum, TowerDefenseGameState.Instance.WinningWave);
            }
            
            if (phaseText != null)
            {
                string phaseContent = TowerDefenseGameState.Instance.Phase == TowerDefensePhase.Building ? 
                    buildingPhaseContent : 
                    defendingPhaseContent; 
                phaseText.text = string.Format(phaseContent);
            }
            
            readyButton.gameObject.SetActive(TowerDefenseGameState.Instance.Phase == TowerDefensePhase.Building &&
                                             PlayerController.Instance.BuildingToPlace == null &&
                                             PlayerController.Instance.CurrentInspectable == null);
        }
        
        private void OnReadyButtonClicked()
        {
            TowerDefenseGameState.Instance.SetPhase(TowerDefensePhase.Defending);    
        }
        
        private void OnPlayerInspect()
        {
            Refresh();
        }

        private void OnPlayerSelectBuildingSlot()
        {
            Refresh();
        }
    }
}