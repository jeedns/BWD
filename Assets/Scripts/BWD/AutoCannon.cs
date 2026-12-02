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
        
        [SerializeField] private Building building;
        [SerializeField] private int damage = 5;
        [SerializeField] private GameObject targetsContainerObject;
        [SerializeField] private Transform aimingPivot;
        [SerializeField] private Timer fireIntervalTimer;
        [SerializeField] private Cosmetics cosmetics;
        
        private TTargetsContainer targetsContainer;

        private GameObject Target => targetsContainer.PrimaryTarget.GameObject;
        
        void Awake()
        {
            targetsContainer = targetsContainerObject.GetComponent<TTargetsContainer>();
            building.EventStateChange += OnBuildingStateChange;
        }

        void OnDestroy()
        {
            building.EventStateChange -= OnBuildingStateChange;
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