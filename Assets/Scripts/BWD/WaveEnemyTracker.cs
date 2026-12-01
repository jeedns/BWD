using System;
using UnityEngine;

namespace BWD
{
    public class WaveEnemyTracker : MonoBehaviour
    {
        void Awake()
        {
            WaveHandler.Instance.RecordWaveEnemy(this);
        }

        void OnDestroy()
        {
            WaveHandler.Instance.RemoveWaveEnemy(this);
        }
    }
}