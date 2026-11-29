using System;
using UnityEngine;

namespace BWD
{
    public class Cannon : MonoBehaviour
    {
        [SerializeField] private int damage = 5;
        [SerializeField] private GameObject targetsContainerObject;
        [SerializeField] private Transform aimingPivot;
        [SerializeField] private Timer fireIntervalTimer;
        
        private TTargetsContainer targetsContainer;

        private GameObject Target => targetsContainer.PrimaryTarget;
        
        void Awake()
        {
            targetsContainer = targetsContainerObject.GetComponent<TTargetsContainer>();
        }

        void Start()
        {
            StartFireIntervalTimer();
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
            if (Target != null)
            {
                Target.TakeDamage(damage);
            }
        }

        private void UpdateAimingPivot()
        {
            if (Target != null)
            {
                aimingPivot.rotation = Quaternion.LookRotation(Vector3.forward, Target.transform.position - aimingPivot.transform.position);
            }
        }
    }
}