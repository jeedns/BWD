using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BWD.Buildings
{
    public class UIBuildingItem : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private int ownedSlot;

        [Header("Display")] 
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private Image iconImage;

        void Awake()
        {
            PlayerController.EventSelectBuildingSlot += OnSelected;
            button.onClick.AddListener(OnButtonPressed);
        }

        void OnDestroy()
        {
            PlayerController.EventSelectBuildingSlot -= OnSelected;
            button.onClick.RemoveListener(OnButtonPressed);
        }

        void Start()
        {
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            Building[] buildablePrefabs = PlayerController.Instance.BuildingPrefabs;
            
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
            PlayerController.Instance.SelectBuildingSlot(ownedSlot);
        }

        private void OnSelected()
        {
        }
    }
}