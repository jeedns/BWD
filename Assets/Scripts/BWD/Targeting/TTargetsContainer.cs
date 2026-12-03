using System;
using System.Collections.Generic;
using UnityEngine;

namespace BWD.Targeting
{
    public abstract class TTargetsContainer : MonoBehaviour
    {
        public Target PrimaryTarget => primaryTarget;
        public Target[] TargetCandidates => targetCandidates.ToArray();
        public float Range {get => range;}

        public event Action EventRangeChange;
        public event Action EventPrimaryTargetChange;
        public event Action EventCandidatesChange;

        protected Target primaryTarget;
        protected float range;
        protected List<Target> targetCandidates = new List<Target>();

        public virtual void SetRange(float newRange)
        {
            range = newRange;
            EventRangeChange?.Invoke();
        }
        
        protected virtual void OnPrimaryChange()
        {
            EventPrimaryTargetChange?.Invoke();
        }

        protected virtual void OnCandidatesChange()
        {
            EventCandidatesChange?.Invoke();
        }
    }
}