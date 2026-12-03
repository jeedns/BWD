using System;
using System.Collections.Generic;
using BWD.Buildings;
using BWD.Valuables;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BWD
{
    public class PlayerController : SingletonComponent<PlayerController>
    {
        [Serializable]
        struct InputSettings
        {
            public InputActionAsset Asset;
            public InputActionReference BuildAction;
            public InputActionReference CancelBuildAction;
            public InputActionReference PauseAction;
        }

        [SerializeField] private InputSettings inputSettings;
        [SerializeField] private List<Building> buildingPrefabs;
        [SerializeField] private PlayerBase playerBase;
        [SerializeField] private RectTransform inspectableUIParent;
        [SerializeField] private int money = 500;
        
        public Building[] BuildingPrefabs => buildingPrefabs.ToArray();
        public PlayerBase PlayerBase => playerBase;
        public Building BuildingToPlace => buildingToPlace;
        public PlayerInspectable CurrentInspectable => currentInspectable;
        public int Money
        {
            get => money;
            set
            {
                if (money != value)
                {
                    money = Mathf.Max(0, value);
                    EventMoneyChange?.Invoke();
                }
            }
        }

        public static event Action EventSelectBuildingSlot;
        public static event Action EventInspect;
        public static event Action EventMoneyChange;
        
        private const int SLOT_INVALID = -1;
        
        private int selectedBuildSlot = SLOT_INVALID;
        private Building buildingToPlace;
        private Vector2 cursorWorldPosition;
        private PlayerInspectable currentInspectable;
        private GameObject currentInspectableUI;
        private Camera mainCamera;
        private IValuable buildingToPlaceValue;

        public bool CanAffordValuable(GameObject target)
        {
            IValuable valuable = target.GetComponent<IValuable>();
            return valuable == null || valuable.BuyPrice <= money;
        }
        
        public void SelectBuildingSlot(int newSlot)
        {
            if (TowerDefenseGameState.instance.Phase == TowerDefensePhase.Building && 
                newSlot != selectedBuildSlot &&
                newSlot >= 0 &&
                newSlot < buildingPrefabs.Count &&
                CanAffordValuable(buildingPrefabs[newSlot].gameObject))
            {
                selectedBuildSlot = newSlot;
                buildingToPlace = Instantiate(
                    buildingPrefabs[selectedBuildSlot], 
                    cursorWorldPosition, 
                    Quaternion.identity);
                buildingToPlace.EnterAdjustableMode();
                buildingToPlace.Owner = gameObject;
                buildingToPlaceValue = buildingToPlace.GetComponent<IValuable>();
                EventSelectBuildingSlot?.Invoke();
            }
        }

        public void DeselectBuildingSlot()
        {
            if (buildingToPlace != null)
            {
                Destroy(buildingToPlace.gameObject);
            }
            
            selectedBuildSlot = SLOT_INVALID;
            buildingToPlace = null;
            EventSelectBuildingSlot?.Invoke();
        }

        public void Inspect(PlayerInspectable newInspectable)
        {
            if (newInspectable != currentInspectable)
            {
                if (newInspectable != null && !newInspectable.CanInspect())
                    return;
                
                if (currentInspectableUI != null)
                {
                    Destroy(currentInspectableUI);
                }
                
                currentInspectable = newInspectable;

                if (currentInspectable != null && currentInspectable.UIPrefab != null)
                {
                    currentInspectableUI = Instantiate(currentInspectable.UIPrefab, inspectableUIParent);
                    currentInspectableUI.transform.position = mainCamera.WorldToScreenPoint(currentInspectable.transform.position);
                }
                
                EventInspect?.Invoke();
            }
        }

        public void SellBuilding(Building building)
        {
            if (building != null && building.Owner == gameObject && 
                TowerDefenseGameState.instance.Phase == TowerDefensePhase.Building)
            {
                IValuable buildingValue = building.GetComponent<IValuable>();
                Money += buildingValue == null ? 0 : buildingValue.SellPrice;
                Destroy(building.gameObject);
            }
        }

        public void UpgradePlayerTierOwner(PlayerTierOwner playerTierOwner)
        {
            if (playerTierOwner.UpgradePrice <= Money)
            {
                playerTierOwner.Upgrade();
                Money -= playerTierOwner.UpgradePrice;
            }
        }
        
        protected override void Awake()
        {
            base.Awake();
            inputSettings.Asset.Enable();
            inputSettings.BuildAction.action.Enable();
            inputSettings.PauseAction.action.Enable();
            mainCamera = Camera.main;
            BindInputs();

            TowerDefenseGameState.EventPhaseChange += OnTowerDefensePhaseChange;
        }

        private void OnDestroy()
        {
            UnBindInputs();
            
            TowerDefenseGameState.EventPhaseChange -= OnTowerDefensePhaseChange;
        }

        private void BindInputs()
        {
            inputSettings.BuildAction.action.performed += InputBuildPressed;
            inputSettings.BuildAction.action.canceled += InputBuildReleased;
            inputSettings.CancelBuildAction.action.performed += InputCancelBuildPressed;
            inputSettings.CancelBuildAction.action.canceled += InputCancelBuildReleased;
            inputSettings.PauseAction.action.performed += InputPausePressed;
            inputSettings.PauseAction.action.canceled += InputPauseReleased;
        }

        private void UnBindInputs()
        {
            inputSettings.BuildAction.action.performed -= InputBuildPressed;
            inputSettings.BuildAction.action.canceled -= InputBuildReleased;
            inputSettings.CancelBuildAction.action.performed -= InputCancelBuildPressed;
            inputSettings.CancelBuildAction.action.canceled -= InputCancelBuildReleased;
            inputSettings.PauseAction.action.performed -= InputPausePressed;
            inputSettings.PauseAction.action.canceled -= InputPauseReleased;
        }

        void Update()
        {
            UpdateCursorPosition();
            UpdateBuildingToPlacePosition();
        }

        private void UpdateBuildingToPlacePosition()
        {
            if (buildingToPlace != null)
            {
                buildingToPlace.transform.position = cursorWorldPosition;
            }
        }

        private void UpdateCursorPosition()
        {
            cursorWorldPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        }
        
        private void InputBuildPressed(InputAction.CallbackContext callbackContext)
        {
            DeployBuilding();
        }

        private void InputBuildReleased(InputAction.CallbackContext callbackContext)
        {
            
        }
        
        private void InputCancelBuildReleased(InputAction.CallbackContext obj)
        {
            DeselectBuildingSlot();
        }

        private void InputCancelBuildPressed(InputAction.CallbackContext obj)
        {
            Inspect(null);
        }
        
        private void InputPausePressed(InputAction.CallbackContext callbackContext)
        {
            
        }
        
        private void InputPauseReleased(InputAction.CallbackContext callbackContext)
        {
            
        }

        private void DeployBuilding()
        {
            if (buildingToPlace != null && Money >= buildingToPlaceValue.BuyPrice) 
            {
                Physics.SyncTransforms();
                
                if (buildingToPlace.BuildOnCurrentPosition())
                {
                    BuildSuccessful();
                }
            }
        }

        private void BuildSuccessful()
        {
            buildingToPlace = null;
            DeselectBuildingSlot();
            Money -= buildingToPlaceValue.BuyPrice;
            Inspect(null);
        }
        
        private void OnTowerDefensePhaseChange()
        {
            if (TowerDefenseGameState.Instance.Phase == TowerDefensePhase.Defending)
            {
                DeselectBuildingSlot();
            }
        }
    }
}