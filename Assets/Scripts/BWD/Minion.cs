using System;
using BWD.Health;
using BWD.Teams;
using UnityEngine;

namespace BWD
{
    public class Minion : MonoBehaviour
    {
        [SerializeField] private Team team;
        [SerializeField] private int attackDamage;
        [SerializeField] private HealthOwner healthOwner;
        [SerializeField] private MinionMovement movement;
        [SerializeField] private MinionAttackDetection attackDetection;
        [SerializeField] private bool killAfterMovementFinishes = true;
        [SerializeField] private float killDelay = 3;

        private bool pendingKill = false;
        
        void Awake()
        {
            movement.EventMoveCycleFinished += OnMovementFinished;
            healthOwner.EventDie += OnHealthDie;
        }

        void OnDestroy()
        {
            movement.EventMoveCycleFinished -= OnMovementFinished;
            healthOwner.EventDie -= OnHealthDie;
        }

        private void OnMovementFinished()
        {
            if (killAfterMovementFinishes)
            {
                attackDetection.Attack(attackDamage);
                InstantKill();
            }
        }

        private void OnHealthDie()
        {
            Kill();
        }

        public void Kill()
        {
            if (pendingKill)
                return;

            pendingKill = true;
            Invoke(nameof(InstantKill), killDelay);
        }

        public void InstantKill()
        {
            Destroy(gameObject);
        }
    }
}