using System;
using UnityEngine;

namespace BWD
{
    [Serializable]
    public class Timer
    {
        [SerializeField] private float duration = 1f;
        
        public float Duration
        {
            get { return duration; }
            set { duration = value; }
        }

        public float TimeElapsed => timeElapsed;
        public bool HasStarted => hasStarted;
        
        private bool hasStarted = false;
        private Action onTimerFinished;
        private float lastUpdateTime = 0f;
        private float timeElapsed = 0f;

        public Timer()
        {

        }

        public Timer(float duration)
        {
            this.duration = duration;
        }

        public void StartTimer(Action action)
        {
            ResetTimer();
            if (action != null) onTimerFinished = action;
            hasStarted = true;
        }

        public void SkipTimer(float timeSkipped)
        {
            timeElapsed += timeSkipped;
        }

        public void StopTimer()
        {
            if (hasStarted) ResetTimer();
        }

        public void Update()
        {
            float deltaTime = Time.time - lastUpdateTime;
            lastUpdateTime = Time.time;
            Update(deltaTime);
        }

        public void Update(float deltaTime)
        {
            if (hasStarted)
            {
                timeElapsed += deltaTime;
                if (timeElapsed >= duration)
                {
                    TimerFinished();
                }
            }
        }

        private void TimerFinished()
        {
            ResetTimer();
            onTimerFinished?.Invoke();
        }

        private void ResetTimer()
        {
            hasStarted = false;
            timeElapsed = 0f;
            lastUpdateTime = Time.time;
        }
    }
}