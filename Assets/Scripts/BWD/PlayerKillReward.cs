using System;
using BWD.Health;
using UnityEngine;

namespace BWD
{
    public class PlayerKillReward : MonoBehaviour
    {
        [SerializeField] private HealthOwner healthOwner;
        [SerializeField, Min(0)] private int moneyReward;

        void Awake()
        {
            healthOwner.EventDie += OnDie;
        }

        void OnDestroy()
        {
            healthOwner.EventDie -= OnDie;
        }

        private void OnDie()
        {
            if (healthOwner.LastDamageInstigator == PlayerController.Instance.gameObject)
            {
                PlayerController.Instance.Money += moneyReward;
            }
        }
    }
}