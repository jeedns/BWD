using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BWD
{
    public class WorldCursorIndicator : MonoBehaviour
    {
        private BuildingHandler buildingHandler;
        private Vector2 screenMousePosition = Vector2.zero;
        private Vector3 relativeMousePosition = Vector3.zero;
        
        void Start()
        {
            buildingHandler = GameState.Instance.BuildingHandler;
        }

        void Update()
        {
            Camera mainCamera = Camera.main;
            
            if (mainCamera == null || buildingHandler == null)
                return;

            screenMousePosition = Mouse.current.position.ReadValue();
            relativeMousePosition = new Vector3(screenMousePosition.x, screenMousePosition.y, 0);
            Plane buildPlane = new Plane(Vector3.up, -buildingHandler.BuildY);
            Ray ray = mainCamera.ScreenPointToRay(relativeMousePosition);
            buildPlane.Raycast(ray, out float distance);

            transform.position = buildingHandler.Grid.WorldToCell(ray.GetPoint(distance));
        }
    }
}