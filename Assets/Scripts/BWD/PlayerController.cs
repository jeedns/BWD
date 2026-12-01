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
            public InputActionReference PauseAction;
        }

        [SerializeField] private InputSettings inputSettings;
        [SerializeField] private List<Building> buildablePrefabs;
        [SerializeField] private PlayerBase playerBase;
        
        public Building[] BuildablePrefabs => buildablePrefabs.ToArray();
        public PlayerBase PlayerBase => playerBase;
        
        public event Action EventSelectBuildableSlot;
        
        private const int SELECTION_INVALID = -1;
        
        private int selectedBuildSlot = SELECTION_INVALID;
        private Building currentSelectedBuilding;
        private Vector2 cursorWorldPosition;
        
        protected override void Awake()
        {
            base.Awake();
            inputSettings.Asset.Enable();
            inputSettings.BuildAction.action.Enable();
            inputSettings.PauseAction.action.Enable();
            BindInputs();
        }

        private void OnDestroy()
        {
            UnBindInputs();
        }

        private void BindInputs()
        {
            inputSettings.BuildAction.action.performed += InputBuildPressed;
            inputSettings.BuildAction.action.canceled += InputBuildReleased;
            inputSettings.PauseAction.action.performed += InputPausePressed;
            inputSettings.PauseAction.action.canceled += InputPauseReleased;
        }

        private void UnBindInputs()
        {
            inputSettings.BuildAction.action.performed -= InputBuildPressed;
            inputSettings.BuildAction.action.canceled -= InputBuildReleased;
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
            if (currentSelectedBuilding != null)
            {
                currentSelectedBuilding.transform.position = cursorWorldPosition;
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
        
        private void InputPausePressed(InputAction.CallbackContext callbackContext)
        {
            
        }
        
        private void InputPauseReleased(InputAction.CallbackContext callbackContext)
        {
            
        }

        private void TryBuild()
        {
            if (currentSelectedBuilding != null) 
            {
                Physics.SyncTransforms();
                
                if (currentSelectedBuilding.BuildOnCurrentPosition())
                {
                    currentSelectedBuilding = null;
                }
            }
        }

        public void SelectBuildableSlot(int newSlot)
        {
            if (newSlot > SELECTION_INVALID && newSlot < buildablePrefabs.Count)
            {
                selectedBuildSlot = newSlot;
                currentSelectedBuilding = Instantiate(buildablePrefabs[selectedBuildSlot], cursorWorldPosition, Quaternion.identity);
                currentSelectedBuilding.EnterAdjustableMode();
                EventSelectBuildableSlot?.Invoke();
            }
        }
    }
}