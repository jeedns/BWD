using System;
using UnityEngine;

namespace BWD
{
    public class BuildPromptUI : MonoBehaviour
    {
        [SerializeField] private Transform root;

        private Camera mainCamera;
        
        void Start()
        {
            mainCamera = Camera.main;
        }

        void Update()
        {
            if (mainCamera == null)
                return;
            
            bool isPlacingBuilding = PlayerController.Instance.SelectedBuilding != null;
            root.gameObject.SetActive(isPlacingBuilding);

            if (isPlacingBuilding)
            {
                root.position =  mainCamera.WorldToScreenPoint(PlayerController.Instance.SelectedBuilding.transform.position);
            }
        }
    }
}