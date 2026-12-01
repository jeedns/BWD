using System;
using UnityEngine;

namespace BWD
{
    public class WaveEnemyTracker : MonoBehaviour
    {
        void Awake()
        {
            WaveHandler.Instance.RecordSpawnedEnemy(this);
        }

        void OnDestroy()
        {
            WaveHandler.Instance.RemoveSpawnedEnemy(this);
        }
    }
}