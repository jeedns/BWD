using System;
using UnityEngine;

namespace BWD
{
    public class Buildable : MonoBehaviour
    {
        [SerializeField] private string displayName;
        [SerializeField] private Sprite displaySprite;
        [SerializeField] private string description;
        [SerializeField] private BuildObstruction buildObstruction;

        public event Action EventStateChange;

        public string DisplayName => displayName;
        public Sprite DisplaySprite => displaySprite;
        public string Description => description;
        public BuildObstruction  BuildObstruction => buildObstruction;
        public BuildableState CurrentState => currentState;
        
        private BuildableState currentState = BuildableState.Built;

        void Start()
        {
            OnStateSet();
#if UNITY_EDITOR
            buildObstruction.gameObject.name = string.Format("{0}'s obstruction", displayName);
#endif
        }

        public void EnterAdjustableMode()
        {
            if (currentState == BuildableState.Built)
            {
                SetState(BuildableState.Adjustable);
            }
        }

        public bool BuildOnCurrentPosition()
        {
            return Build(transform.position);
        }

        public bool Build(Vector2 position)
        {
            if (currentState != BuildableState.Adjustable)
                return false;

            if (buildObstruction.IsObstructed)
                return false;
            
            SetState(BuildableState.Built);
            return true;
        }

        private void SetState(BuildableState newState)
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