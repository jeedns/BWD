using System;
using UnityEngine;

namespace BWD.Health
{
    public class HealthOwner : MonoBehaviour, IHealth, IDamageable, IHealable
    {
        [SerializeField] private int health = 100;
        [SerializeField] private int maxHealth = 100;

        public int HealthPoint
        {
            get => health;
            set => SetHealth(value);
        }

        public int MaxHealth => maxHealth;

        public GameObject LastDamageInstigator => lastDamageInstigator;

        public event Action<int> EventTakeDamage;
        public event Action EventDie;
        public event Action EventHealthChange;
        
        private bool isDead = false;
        private GameObject lastDamageInstigator;
        
        void Start()
        {
            SetHealth(health);    
        }

        public void SetHealth(int newHealth)
        {
            health = Mathf.Clamp(newHealth, 0, maxHealth);
            HealthKill();
            EventHealthChange?.Invoke();
        }

        public void TakeDamage(int damage, GameObject causer = null, GameObject instigator = null)
        {
            if (isDead || damage <= 0)
                return;
                
            SetHealth(health - damage);

            if (instigator != null)
            {
                lastDamageInstigator = instigator;
            }
            
            EventTakeDamage?.Invoke(damage);
        }

        public void TakeHeal(int healAmount, GameObject causer = null, GameObject instigator = null)
        {
            if (isDead || healAmount <= 0)
                return;
         
            SetHealth(health + healAmount);
        }

        private void HealthKill()
        {
            if (health == 0)
            {
                Die();
            }            
        }

        private void Die()
        {
            if (isDead)
                return;
            
            health = 0;
            isDead = true;
            EventDie?.Invoke();
        }
    }
}