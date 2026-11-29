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

        public event Action EventBuild;

        public string DisplayName => displayName;
        public Sprite DisplaySprite => displaySprite;
        public string Description => description;
        
        private BuildableState currentState = BuildableState.Preview;

        void Start()
        {
#if UNITY_EDITOR
            buildObstruction.gameObject.name = string.Format("{0}'s obstruction", displayName);
#endif
        }

        public bool BuildOnCurrentPosition()
        {
            return Build(transform.position);
        }

        public bool Build(Vector2 position)
        {
            if (currentState != BuildableState.Preview)
                return false;

            if (buildObstruction.IsObstructed)
                return false;
            
            currentState = BuildableState.Built;
            EventBuild?.Invoke();
            return true;
        }
    }
}