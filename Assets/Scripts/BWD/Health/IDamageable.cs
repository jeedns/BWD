using UnityEngine;

namespace BWD.Health
{
    public interface IDamageable
    {
        public void TakeDamage(int damage, GameObject causer = null, GameObject instigator = null);       
    }
}