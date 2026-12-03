using System;
using UnityEngine;

namespace BWD
{
    public class WaveEnemyTracker : MonoBehaviour
    {
        void OnDestroy()
        {
            WaveHandler.Instance.RemoveWaveEnemy(this);
        }
    }
}