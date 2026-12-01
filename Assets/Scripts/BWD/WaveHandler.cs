using System;
using System.Diagnostics.Contracts;
using BWD.Health;
using UnityEngine;

namespace BWD
{
    public class WaveHandler : SingletonComponent<WaveHandler>
    {
        [SerializeField] private WaveSpawn[] sortedWaveSpawnData;
        [SerializeField] private TowerDefenseGameState towerDefenseGameState;
        [SerializeField] private int wavePointIncrement;
        [SerializeField] private Transform spawnPoint;
        
        private int currentEnemiesCount;
        private int wavePoint;
        private WaveBatch[] waveBatches;
        
        public void SpawnWaveEnemy(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null)
                return;
            
            GameObject newEnemy = Instantiate(prefab, position, rotation);
            newEnemy.AddComponent<WaveEnemyTracker>();
        }

        public void SpawnWaveEnemyAtSpawnPoint(GameObject prefab)
        {
            SpawnWaveEnemy(prefab, spawnPoint.position, spawnPoint.rotation);
        }

        public void RecordSpawnedEnemy(WaveEnemyTracker tracker)
        {
            if (tracker == null)
                return;
            
            currentEnemiesCount++;
        }

        public void RemoveSpawnedEnemy(WaveEnemyTracker tracker)
        {
            if (tracker == null)
                return;

            currentEnemiesCount--;
        }
        
        void Awake()
        {
            instance = this;
            towerDefenseGameState.EventPhaseChange += OnPhaseChanged;
        }

        void OnDestroy()
        {
            towerDefenseGameState.EventPhaseChange -= OnPhaseChanged;
        }

        void Update()
        {
            if (waveBatches != null)
            {
                foreach (WaveBatch waveBatch in waveBatches)
                {
                    waveBatch.Update();
                }
            }
        }

        private void OnPhaseChanged()
        {
            if (towerDefenseGameState.Phase == TowerDefensePhase.Defending)
            {
                StartWave();    
            }
        }

        private void StartWave()
        {
            if (sortedWaveSpawnData.Length == 0)
            {
                StopWave();    
                return;
            }

            WaveSpawn selectedSpawn = sortedWaveSpawnData[Mathf.Min(sortedWaveSpawnData.Length - 1, towerDefenseGameState.CurrentWaveNum)];
            waveBatches = selectedSpawn.WaveBatches;

            foreach (WaveBatch waveBatch in waveBatches)
            {
                waveBatch.RunBatch();
            }
            
            towerDefenseGameState.SetPhase(TowerDefensePhase.Defending);
        }

        private void StopWave()
        {
            towerDefenseGameState.SetPhase(TowerDefensePhase.Building);
        }
    }
}