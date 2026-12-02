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
        [SerializeField] private RectTransform inspectableUIParent;
        [SerializeField] private int money = 500;
        
        public Building[] BuildingPrefabs => buildingPrefabs.ToArray();
        public PlayerBase PlayerBase => playerBase;
        public Building BuildingToPlace => buildingToPlace;
        public PlayerInspectable CurrentInspectable => currentInspectable;
        public int Money => money;
        
        public static event Action EventSelectBuildingSlot;
        public static event Action EventInspect;
        
        private const int SLOT_INVALID = -1;
        
        private int selectedBuildSlot = SLOT_INVALID;
        private Building buildingToPlace;
        private Vector2 cursorWorldPosition;
        private PlayerInspectable currentInspectable;
        private GameObject currentInspectableUI;
               
        public void SelectBuildingSlot(int newSlot)
        {
            if ((TowerDefenseGameState.instance.Phase == TowerDefensePhase.Building || newSlot == SLOT_INVALID) && 
                newSlot != selectedBuildSlot && 
                selectedBuildSlot < buildingPrefabs.Count)
            {
                selectedBuildSlot = newSlot;

                if (selectedBuildSlot >= 0)
                {
                    buildingToPlace = Instantiate(
                        buildingPrefabs[selectedBuildSlot], 
                        cursorWorldPosition, 
                        Quaternion.identity);
                    buildingToPlace.EnterAdjustableMode();
                }
                else
                {
                    if (buildingToPlace != null)
                    {
                        Destroy(buildingToPlace.gameObject);
                    }
                    
                    buildingToPlace = null;
                }
                
                EventSelectBuildingSlot?.Invoke();
            }
        }

        public void DeselectBuildingSlot()
        {
            SelectBuildingSlot(SLOT_INVALID);
        }

        public void Inspect(PlayerInspectable newInspectable)
        {
            if (newInspectable != currentInspectable)
            {
                if (currentInspectableUI != null)
                {
                    Destroy(currentInspectableUI);
                }
                
                currentInspectable = newInspectable;

                if (currentInspectable != null && currentInspectable.UIPrefab != null)
                {
                    currentInspectableUI = Instantiate(currentInspectable.UIPrefab, inspectableUIParent);
                }
                
                EventInspect?.Invoke();
            }
        }
        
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
            cursorWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        
        private void InputBuildPressed(InputAction.CallbackContext callbackContext)
        {
            TryBuild();
        }

        private void InputBuildReleased(InputAction.CallbackContext callbackContext)
        {
            Inspect(null);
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
            if (buildingToPlace != null) 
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