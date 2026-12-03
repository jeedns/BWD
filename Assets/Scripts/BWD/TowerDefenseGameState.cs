using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BWD
{
    public class TowerDefenseGameState : SingletonComponent<TowerDefenseGameState>
    {
        [SerializeField] private int currentWaveNum = 0;
        [SerializeField] private TowerDefensePhase phase;
        [SerializeField] private int winningWave = 5;
        [SerializeField, Min(0)] private int moneyReward;
        
        public static event Action EventPhaseChange;
        public static event Action<bool> EventGameFinished;

        public int CurrentWaveNum => currentWaveNum;
        public int WinningWave => winningWave;
        public TowerDefensePhase Phase => phase;
        
        private bool gameEnded = false;
        
        public void SetPhase(TowerDefensePhase newPhase)
        {
            if (newPhase != phase && !gameEnded)
            {
                phase = newPhase;
                OnPhaseSet();
            }
        }
        
        private void OnPhaseSet()
        {
            if (phase == TowerDefensePhase.Building)
            {
                DefendFinished();
            }
            
            EventPhaseChange?.Invoke();
        }

        private void DefendFinished()
        {
            if (currentWaveNum == winningWave)
            {
                FinishGame(true);
                return;
            }
            
            currentWaveNum = Mathf.Min(currentWaveNum + 1, winningWave);
            PlayerController.instance.Money += moneyReward;

        }

        public void FinishGame(bool won)
        {
            gameEnded = true;
            EventGameFinished?.Invoke(won);
        }

        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
