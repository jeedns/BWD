using System;
using BWD.Health;
using UnityEngine;

namespace BWD
{
    public class PlayerBase : MonoBehaviour
    {
        [SerializeField] private HealthOwner healthOwner;

        public HealthOwner HealthOwner => healthOwner;
        
        void Awake()
        {
            healthOwner.EventDie += OnDie;
        }

        void OnDestroy()
        {
            healthOwner.EventDie -= OnDie;
        }

        private void OnDie()
        {
            TowerDefenseGameState.Instance.FinishGame(false);
        }
    }
}