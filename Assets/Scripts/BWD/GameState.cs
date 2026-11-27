using System;
using UnityEngine;

namespace BWD
{
    public class GameState : MonoBehaviour
    {
        [SerializeField] private BuildingHandler buildingHandler;
            
        public static GameState Instance => instance;
        public static event Action EventGameStateInit;

        public BuildingHandler BuildingHandler => buildingHandler;
        
        private static GameState instance;
        
        private void Awake()
        {
            EventGameStateInit?.Invoke();
            instance = this;
        }
    }
}