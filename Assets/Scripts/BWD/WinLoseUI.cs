using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BWD
{
    public class WinLoseUI : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text announceText;
        [SerializeField] private string announceWinContent;
        [SerializeField] private string announceLoseContent;
        [SerializeField] private Button restartButton;
        
        void Awake()
        {
            TowerDefenseGameState.EventGameFinished += OnGameFinished;
            restartButton.onClick.AddListener(OnRestartButtonClicked);
        }

        void OnDestroy()
        {
            TowerDefenseGameState.EventGameFinished -= OnGameFinished;
            restartButton.onClick.RemoveListener(OnRestartButtonClicked);
        }

        void Start()
        {
            root.SetActive(false);
        }
        
        private void OnGameFinished(bool won)
        {
            root.SetActive(true);
            announceText.text = won ? announceWinContent : announceLoseContent;
        }

        private void OnRestartButtonClicked()
        {
            TowerDefenseGameState.Instance.RestartGame();
        }
    }
}