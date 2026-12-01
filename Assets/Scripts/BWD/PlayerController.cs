using System;
using System.Collections.Generic;
using System.Reflection;
using BWD.Buildings;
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
        [SerializeField] private int money = 500;
        
        public Building[] BuildingPrefabs => buildingPrefabs.ToArray();
        public PlayerBase PlayerBase => playerBase;
        public Building SelectedBuilding => selectedBuilding;
        public int Money => money;
        
        public static event Action EventSelectBuildingSlot;
        
        private const int SELECTION_INVALID = -1;
        
        private int selectedBuildSlot = SELECTION_INVALID;
        private Building selectedBuilding;
        private Vector2 cursorWorldPosition;
        
        protected override void Awake()
        {
            base.Awake();
            inputSettings.Asset.Enable();
            inputSettings.BuildAction.action.Enable();
            inputSettings.PauseAction.action.Enable();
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
            UpdateSelectedBuildPosition();
        }

        private void UpdateSelectedBuildPosition()
        {
            if (selectedBuilding != null)
            {
                selectedBuilding.transform.position = cursorWorldPosition;
            }
        }

        private void UpdateCursorPosition()
        {
            cursorWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        
        private void InputBuildPressed(InputAction.CallbackContext callbackContext)
        {
            TryBuild();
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
        }
        
        private void InputPausePressed(InputAction.CallbackContext callbackContext)
        {
            
        }
        
        private void InputPauseReleased(InputAction.CallbackContext callbackContext)
        {
            
        }

        private void TryBuild()
        {
            if (selectedBuilding != null) 
            {
                Physics.SyncTransforms();
                
                if (selectedBuilding.BuildOnCurrentPosition())
                {
                    selectedBuilding = null;
                    DeselectBuildingSlot();
                }
            }
        }

        public void SelectBuildingSlot(int newSlot)
        {
            if ((TowerDefenseGameState.instance.Phase == TowerDefensePhase.Building || newSlot == SELECTION_INVALID) && 
                newSlot != selectedBuildSlot && 
                selectedBuildSlot < buildingPrefabs.Count)
            {
                selectedBuildSlot = newSlot;

                if (selectedBuildSlot >= 0)
                {
                    selectedBuilding = Instantiate(
                        buildingPrefabs[selectedBuildSlot], 
                        cursorWorldPosition, 
                        Quaternion.identity);
                    selectedBuilding.EnterAdjustableMode();
                }
                else
                {
                    if (selectedBuilding != null)
                    {
                        Destroy(selectedBuilding.gameObject);
                    }
                    
                    selectedBuilding = null;
                }
                
                EventSelectBuildingSlot?.Invoke();
            }
        }

        public void DeselectBuildingSlot()
        {
            SelectBuildingSlot(SELECTION_INVALID);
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