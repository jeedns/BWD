using UnityEngine;

namespace BWD
{
    [CreateAssetMenu(fileName = "WaveSpawn_", menuName = "Wave Spawn Data")]
    public class WaveSpawnData : ScriptableObject
    {
        [SerializeField] private WaveBatch[] waveBatches;

        public WaveBatch[] WaveBatches => waveBatches;
    }
}