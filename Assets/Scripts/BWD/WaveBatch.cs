using System;
using UnityEngine;

namespace BWD
{
    [Serializable]
    public class WaveBatch
    {
        [SerializeField] private Timer initialTimer;
        [SerializeField] private Timer interval;
        [SerializeField] private GameObject[] enemyPrefabs;
        
        public Timer SpawnTimer { get => interval; set => interval = value; }
        public GameObject[] WavePrefabs { get => enemyPrefabs; set => enemyPrefabs = value; }

        private int index = 0;
        
        public void Update()
        {
            initialTimer.Update();
            interval.Update();
        }
        
        public void RunBatch()
        {
            index = 0;
            
            if (initialTimer.Duration == 0)
            {
                OnInitialTimerFinished();
            }
            else
            {
                StartInitialTimer();
            }
        }

        private void StartInitialTimer()
        {
            initialTimer.StartTimer(OnInitialTimerFinished);
        }

        private void OnInitialTimerFinished()
        {
            Spawn();
        }

        private void StartIntervalTimer()
        {
            interval.StartTimer(OnIntervalTimerFinished);
        }

        private void OnIntervalTimerFinished()
        {
            Spawn();
        }

        private void Spawn()
        {
            if (index >= enemyPrefabs.Length)
                return;
            
            WaveHandler.Instance.SpawnWaveEnemyAtSpawnPoint(enemyPrefabs[index]);
            
            if (index < enemyPrefabs.Length - 1)
            {
                index++;
                StartIntervalTimer();
            }
            else
            {
                index = 0;
            }
        }
    }
}