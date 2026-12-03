using System;
using BWD.Buildings;
using BWD.Targeting;
using UnityEngine;

namespace BWD
{
    public class RadiusTargetBuildingCosmetics : MonoBehaviour
    {
        [SerializeField] private Building building;
        [SerializeField] private RadiusTargetDetection radiusTargetDetection;
        [SerializeField] private PlayerInspectable inspectable;
        [SerializeField] private Transform root;
        [SerializeField, Min(1)] private float scaleFactor = 1;
        
        private bool beingInspected;
        
        void Awake()
        {
            building.EventStateChange += OnStateChange;

            if (inspectable != null)
            {
                inspectable.EventInspect += OnInspect;
            }

            radiusTargetDetection.EventRangeChange += OnRangeChange;
        }

        void OnDestroy()
        {
            building.EventStateChange -= OnStateChange;

            if (inspectable != null)
            {
                inspectable.EventInspect -= OnInspect;
            }
            
            radiusTargetDetection.EventRangeChange -= OnRangeChange;
        }

        private void OnRangeChange()
        {
            Refresh();
        }

        private void OnInspect(bool newBeingInspected)
        {
            beingInspected = newBeingInspected; 
            Refresh();
        }

        private void OnStateChange()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (radiusTargetDetection == null)
                return;
            
            root.gameObject.SetActive(beingInspected || building.CurrentState == BuildingState.Adjustable);
            root.localScale = Vector3.one * scaleFactor * radiusTargetDetection.Range;
        }
    }
}