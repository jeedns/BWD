using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BWD
{
    public class PlayerController : MonoBehaviour
    {
        [Serializable]
        struct InputSettings
        {
            public InputActionAsset Asset;
            public InputActionReference BuildAction;
            public InputActionReference PauseAction;
        }

        [SerializeField] private InputSettings inputSettings;
        [SerializeField] private List<Buildable> buildablePrefabs;

        public event Action EventSelectBuildableSlot;
        public Buildable[] BuildablePrefabs => buildablePrefabs.ToArray();
        
        private const int SELECTION_INVALID = -1;
        
        private int selectedBuildSlot = SELECTION_INVALID;
        private bool wantsToBuild = false;
        private Buildable currentSelectedBuildable;
        private Vector2 cursorWorldPosition;
        
        void Awake()
        {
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
            if (currentSelectedBuildable != null)
            {
                currentSelectedBuildable.transform.position = cursorWorldPosition;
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
            if (currentSelectedBuildable != null) 
            {
                Physics.SyncTransforms();
                
                if (currentSelectedBuildable.BuildOnCurrentPosition())
                {
                    currentSelectedBuildable = null;
                }
            }
        }

        public void SelectBuildableSlot(int newSlot)
        {
            if (newSlot > SELECTION_INVALID && newSlot < buildablePrefabs.Count)
            {
                selectedBuildSlot = newSlot;
                currentSelectedBuildable = Instantiate(buildablePrefabs[selectedBuildSlot], cursorWorldPosition, Quaternion.identity);
                currentSelectedBuildable.EnterAdjustableMode();
                EventSelectBuildableSlot?.Invoke();
            }
        }
    }
}