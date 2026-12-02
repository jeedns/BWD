using UnityEngine;

namespace BWD.Health
{
    public interface IHealable
    {
        public void TakeHeal(int healAmount, GameObject causer, GameObject instigator);
    }
}