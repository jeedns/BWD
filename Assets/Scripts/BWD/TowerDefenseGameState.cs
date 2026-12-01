using System;
using UnityEngine;

namespace BWD
{
    public class TowerDefenseGameState : SingletonComponent<TowerDefenseGameState>
    {
        [SerializeField] private int currentWaveNum = 0;
        [SerializeField] private TowerDefensePhase phase;

        public event Action EventPhaseChange;

        public int CurrentWaveNum => currentWaveNum;
        public TowerDefensePhase Phase => phase;

        void Start()
        {
            OnPhaseSet();    
        }

        public void SetPhase(TowerDefensePhase newPhase)
        {
            if (newPhase != phase)
            {
                phase = newPhase;
                OnPhaseSet();
            }
        }

        private void OnPhaseSet()
        {
            EventPhaseChange?.Invoke();
        }
    }
}
