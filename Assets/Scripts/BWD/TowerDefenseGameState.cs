using System;
using UnityEngine;

namespace BWD
{
    public class TowerDefenseGameState : SingletonComponent<TowerDefenseGameState>
    {
        [SerializeField] private int currentWaveNum = 0;
        [SerializeField] private TowerDefensePhase phase;
        [SerializeField] private int winningWave = 5;
        
        public static event Action EventPhaseChange;

        public int CurrentWaveNum => currentWaveNum;
        public int WinningWave => winningWave;
        public TowerDefensePhase Phase => phase;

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
            if (phase == TowerDefensePhase.Building)
            {
                currentWaveNum++;
            }
            
            EventPhaseChange?.Invoke();
        }
    }
}
