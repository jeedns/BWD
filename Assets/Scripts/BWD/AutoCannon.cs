using System;
using BWD.Buildings;
using BWD.Health;
using BWD.Targeting;
using UnityEngine;

namespace BWD
{
    public class AutoCannon : MonoBehaviour
    {
        [Serializable]
        struct Cosmetics
        {
            public BulletTrace bulletTrace;

            public void OnFire(Vector3 endPosition)
            {
                if (bulletTrace != null)
                {
                    bulletTrace.Play(endPosition);
                }
            }
        }

        [SerializeField] private TierOwner tierOwner;
        [SerializeField] private Building building;
        [SerializeField] private GameObject targetsContainerObject;
        [SerializeField] private Transform aimingPivot;
        [SerializeField] private float baseFireIntervalDuration;
        [SerializeField] private Cosmetics cosmetics;
        
        public int UpgradeCostIncrement { get; set; }
        public int BaseUpgradeCost { get; set; }
        
        private GameObject Target => targetsContainer.PrimaryTarget.GameObject;

        private int damage;
        private Timer fireIntervalTimer = new Timer();
        private TTargetsContainer targetsContainer;
            
        void Awake()
        {
            targetsContainer = targetsContainerObject.GetComponent<TTargetsContainer>();
            building.EventStateChange += OnBuildingStateChange;
            tierOwner.EventStatsChange += OnTierStatsChange;
        }

        void OnDestroy()
        {
            building.EventStateChange -= OnBuildingStateChange;
            tierOwner.EventStatsChange -= OnTierStatsChange;
        }

        private void OnTierStatsChange()
        {
            damage = tierOwner.Damage;
            fireIntervalTimer.Duration = baseFireIntervalDuration / tierOwner.Speed;
            targetsContainer.Range = baseFireIntervalDuration / tierOwner.Range;
        }

        void Update()
        {
            fireIntervalTimer.Update();
            UpdateAimingPivot();
        }

        private void StartFireIntervalTimer()
        {
            fireIntervalTimer.StartTimer(OnFireIntervalFinished);            
        }

        private void StopFireIntervalTimer()
        {
            fireIntervalTimer.StopTimer();
        }

        private void OnFireIntervalFinished()
        {
            StartFireIntervalTimer();
            Fire();
        }

        private void Fire()
        {
            if (Target != null && building.CurrentState == BuildingState.Built)
            {
                Target.TakeDamage(damage, gameObject, building.Owner);
                cosmetics.OnFire(Target.transform.position);
            }
        }

        private void UpdateAimingPivot()
        {
            if (Target != null && building.CurrentState == BuildingState.Built)
            {
                aimingPivot.rotation = Quaternion.LookRotation(Vector3.forward, Target.transform.position - aimingPivot.transform.position);
            }
        }

        private void OnBuildingStateChange()
        {
            if (building.CurrentState == BuildingState.Built)
            {
                StartFireIntervalTimer();
            }
            else
            {
                StopFireIntervalTimer();
            }
        }
    }
}