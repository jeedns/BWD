using System;
using BWD.Health;
using BWD.Teams;
using UnityEngine;

namespace BWD
{
    [RequireComponent(typeof(Collider2D))]
    public class MinionAttackDetection : MonoBehaviour
    {
        [SerializeField] private Minion minion; 
        
        private Collider2D attackCollider;
        
        void Awake()
        {
            attackCollider = GetComponent<Collider2D>();
            attackCollider.isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.gameObject.IsTeammate(minion.gameObject))
            {
                other.gameObject.TakeDamage(minion.AttackDamage);
            }
        }
    }
}