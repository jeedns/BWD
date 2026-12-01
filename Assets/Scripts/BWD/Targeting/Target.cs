using BWD.Health;
using UnityEngine;

namespace BWD.Targeting
{
    public struct Target
    {
        public GameObject GameObject;
        public IHealth Health;

        public bool IsDead => Health != null && Health.HealthPoint <= 0;
    }
}