using System;
using UnityEngine;

namespace BWD
{
    public class BulletTrace : MonoBehaviour
    {
        [SerializeField] private Transform muzzlePoint;
        [SerializeField] private LineRenderer bulletTrace;
        [SerializeField] private Timer bulletTraceFlash;

        private readonly Vector3[] bulletTracePositions = new Vector3[2];

        void Start()
        {
            bulletTrace.gameObject.SetActive(bulletTraceFlash.HasStarted);
        }

        public void Play(Vector3 endPosition)
        {
            StartMuzzleFlashTimer();
            bulletTrace.gameObject.SetActive(true);
            bulletTracePositions[0] = muzzlePoint.position;
            bulletTracePositions[1] = endPosition;
            bulletTrace.SetPositions(bulletTracePositions);
        }
        
        public void Update()
        {
            bulletTraceFlash.Update();
        }

        private void StartMuzzleFlashTimer()
        {
            bulletTraceFlash.StartTimer(OnMuzzleFlashTimerFinished);
        }
        
        private void OnMuzzleFlashTimerFinished()
        {
            bulletTrace.gameObject.SetActive(false);
        }
    }
}