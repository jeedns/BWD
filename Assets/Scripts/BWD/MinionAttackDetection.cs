using System;
using BWD.Health;
using UnityEngine;

namespace BWD
{
    [RequireComponent(typeof(Collider2D))]
    public class MinionAttackDetection : MonoBehaviour
    {
        private Collider2D attackCollider;
        private bool isInPlayerBase = false;
        
        void Awake()
        {
            attackCollider = GetComponent<Collider2D>();
            attackCollider.isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject == PlayerBase.Instance.gameObject)
            {
                isInPlayerBase = true;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject == PlayerBase.Instance.gameObject)
            {
                isInPlayerBase = false;
            }
        }

        public void Attack(int damageAmount)
        {
            if (isInPlayerBase)
            {
                PlayerBase.Instance.TakeDamage(damageAmount);
            }
        }
    }
}