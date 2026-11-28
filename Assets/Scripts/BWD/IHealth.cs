using UnityEngine;

namespace BWD
{
    public interface IHealth
    {
        public int GetHealth();
        public void SetHealth(int newHealth);
    }
}