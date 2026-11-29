using System;
using TMPro;
using UnityEngine;
using UnityEngine.LightTransport;
using UnityEngine.UI;

namespace BWD
{
    public class UIBuildableItem : MonoBehaviour
    {
        [SerializeField] private PlayerHUD playerHUD;
        [SerializeField] private Button button;
        [SerializeField] private int ownedSlot;

        [Header("Display")] 
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private Image iconImage;

        private PlayerController playerController;
        
        void Awake()
        {
            playerController = playerHUD.PlayerController;
            playerController.EventSelectBuildableSlot += OnSelected;
            button.onClick.AddListener(OnButtonPressed);
        }

        void OnDestroy()
        {
            playerController.EventSelectBuildableSlot -= OnSelected;
            button.onClick.RemoveListener(OnButtonPressed);
        }

        void Start()
        {
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            Buildable[] buildablePrefabs = playerController.BuildablePrefabs;
            
            if (ownedSlot < buildablePrefabs.Length && buildablePrefabs[ownedSlot] != null)
            {
                if (nameText != null)
                {
                    nameText.text = buildablePrefabs[ownedSlot].DisplayName;
                }

                if (iconImage != null)
                {
                    iconImage.sprite = buildablePrefabs[ownedSlot].DisplaySprite;
                }
            }
        }

        private void OnButtonPressed()
        {
            playerController.SelectBuildableSlot(ownedSlot);
        }

        private void OnSelected()
        {
            
        }
    }
}