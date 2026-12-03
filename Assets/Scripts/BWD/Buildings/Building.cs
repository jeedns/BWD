using System;
using UnityEngine;

namespace BWD.Buildings
{
    public class Building : MonoBehaviour
    {
        [SerializeField] private GameObject owner;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite displaySprite;
        [SerializeField] private string description;
        [SerializeField] private Obstruction obstruction;

        public event Action EventStateChange;

        public GameObject Owner
        {   get => owner; set => owner = value; }

        public string DisplayName => displayName;
        public Sprite DisplaySprite => displaySprite;
        public string Description => description;
        public Obstruction  Obstruction => obstruction;
        public BuildingState CurrentState => currentState;
        
        private BuildingState currentState = BuildingState.Built;
        
        void Start()
        {
            OnStateSet();
#if UNITY_EDITOR
            if (obstruction != null)
            {
                obstruction.gameObject.name = string.Format("{0}'s obstruction", displayName);
            }
#endif
        }

        public void EnterAdjustableMode()
        {
            if (currentState == BuildingState.Built)
            {
                SetState(BuildingState.Adjustable);
            }
        }

        public bool BuildOnCurrentPosition()
        {
            return Build(transform.position);
        }

        public bool Build(Vector2 position)
        {
            if (currentState != BuildingState.Adjustable)
                return false;

            if (obstruction != null && obstruction.IsObstructed)
                return false;
            
            SetState(BuildingState.Built);
            return true;
        }

        private void SetState(BuildingState newState)
        {
            if (currentState != newState)
            {
                currentState = newState;
                OnStateSet();
            }
        }

        private void OnStateSet()
        {
            EventStateChange?.Invoke();
        }
    }
}