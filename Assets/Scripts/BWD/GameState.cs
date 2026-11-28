using System;
using UnityEngine;

namespace BWD
{
    public class GameState : MonoBehaviour
    {
        public static GameState Instance => instance;
        public static event Action EventGameStateInit;

        private static GameState instance;
        
        private void Awake()
        {
            EventGameStateInit?.Invoke();
            instance = this;
        }
    }
}