using UnityEngine;

namespace BWD.Health
{
    public static class HealthUtils
    {
        public static int GetHealthPoint(this GameObject target, int fallback = 0)
        {
            if (target == null) 
                return fallback;
            
            IHealth health = target.GetComponent<IHealth>();

            if (health == null)
            {
                return fallback;
            }
            
            return health.HealthPoint;
        }

        public static int GetHealthPoint(this Component target, int fallback = 0)
        {
            if (target == null)
                return fallback;

            return GetHealthPoint(target.gameObject, fallback);
        }

        public static void SetHealth(this GameObject target, int newHealth)
        {
            if (target == null)
                return;
            
            IHealth health = target.GetComponent<IHealth>();

            if (health == null)
                return;
            
            health.HealthPoint = newHealth;
        }

        public static void SetHealth(this Component target, int newHealth)
        {
            if (target == null)
                return;

            SetHealth(target.gameObject, newHealth);
        }

        public static void TakeDamage(this GameObject target, int damage)
        {
            if (target == null)
                return;
            
            IDamageable damageable = target.GetComponent<IDamageable>();
            
            if (damageable == null)
                return;
            
            damageable.TakeDamage(damage);
        }

        public static void TakeDamage(this Component target, int damage)
        {
            TakeDamage(target.gameObject, damage);
        }

        public static void TakeHeal(this GameObject target, int healAmount)
        {
            if (target == null)
                return;
            
            IHealable healable = target.GetComponent<IHealable>();
            
            if (healable == null)
                return;
            
            healable.TakeHeal(healAmount);
        }

        public static void TakeHeal(this Component target, int healAmount)
        {
            TakeHeal(target.gameObject, healAmount);
        }
    }
}