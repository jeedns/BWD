using System;
using UnityEngine;

namespace BWD
{
    public class TierOwner : MonoBehaviour
    {
        [SerializeField, Min(1)] private int currentTierPoint = 1;
        [SerializeField] private int maxTierPoint = 3;
        [SerializeField] private int baseDamage;
        [SerializeField] private float baseSpeed;
        [SerializeField] private float baseRange;
        [SerializeField] private int damageIncrement;
        [SerializeField] private float speedIncrement;
        [SerializeField] private float rangeIncrement;
        
        private int damage;
        private float speed;
        private float range;
        
        public int CurrentTierPoint => currentTierPoint;
        public int Damage => damage;
        public float Speed => speed;
        public float Range => range;
        
        public event Action EventUpgrade;
        public event Action EventStatsChange;

        protected virtual void Start()
        {
            RefreshStats();
        }

        public virtual void Upgrade()
        {
            if (!CanUpgrade())
                return;
            
            currentTierPoint = Mathf.Min(currentTierPoint + 1, maxTierPoint);
            RefreshStats();
            EventUpgrade?.Invoke();
        }

        public virtual bool CanUpgrade()
        {
            return currentTierPoint <= maxTierPoint;
        }

        protected virtual void RefreshStats()
        {
            damage = baseDamage + damageIncrement * (currentTierPoint - 1);
            range = baseRange + rangeIncrement * (currentTierPoint - 1);
            speed = baseSpeed + speedIncrement * (currentTierPoint - 1);
            EventStatsChange?.Invoke();
        }
    }
}