using System;
using System.Diagnostics.Contracts;
using BWD.Health;
using UnityEngine;

namespace BWD
{
    public class WaveHandler : SingletonComponent<WaveHandler>
    {
        [SerializeField] private WaveSpawnData[] sortedWaveSpawnData;
        [SerializeField] private TowerDefenseGameState towerDefenseGameState;
        [SerializeField] private Transform spawnPoint;
        
        private int recordedWaveEnemies;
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
        
        private void AddRecordedEnemies(int num)
        {
            if (num > 0)
            {
                recordedWaveEnemies += num;
            }
        }

        public void RemoveWaveEnemy(WaveEnemyTracker tracker)
        {
            if (tracker == null)
                return;

            if (recordedWaveEnemies == 0)
            {
                Debug.Log("Removing wave enemy while recorded enemies is 0");
            }
            
            recordedWaveEnemies = Mathf.Max(0, recordedWaveEnemies - 1);

            if (recordedWaveEnemies == 0)
            {
                StopWave();
            }
        }
        
        protected override void Awake()
        {
            base.Awake();
            TowerDefenseGameState.EventPhaseChange += OnPhaseChanged;
        }

        void OnDestroy()
        {
            TowerDefenseGameState.EventPhaseChange -= OnPhaseChanged;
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

        void Start()
        {
            RefreshWave();    
        }

        private void OnPhaseChanged()
        {
            RefreshWave();
        }

        private void RefreshWave()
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

            WaveSpawnData selectedSpawn = sortedWaveSpawnData[Mathf.Min(sortedWaveSpawnData.Length - 1, towerDefenseGameState.CurrentWaveNum)];
            waveBatches = selectedSpawn.WaveBatches;
            
            foreach (WaveBatch waveBatch in waveBatches)
            {
                waveBatch.RunBatch();
                AddRecordedEnemies(waveBatch.WavePrefabs.Length);
            }
            
            towerDefenseGameState.SetPhase(TowerDefensePhase.Defending);
        }

        private void StopWave()
        {
            towerDefenseGameState.SetPhase(TowerDefensePhase.Building);
        }
    }
}