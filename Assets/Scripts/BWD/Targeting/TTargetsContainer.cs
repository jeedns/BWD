using System;
using System.Collections.Generic;
using UnityEngine;

namespace BWD.Targeting
{
    public abstract class TTargetsContainer : MonoBehaviour
    {
        public Target PrimaryTarget => primaryTarget;
        public Target[] TargetCandidates => targetCandidates.ToArray();
        public float Range { get; set; }
        
        public event Action EventPrimaryTargetChange;
        public event Action EventCandidatesChange;

        protected Target primaryTarget;
        protected List<Target> targetCandidates = new List<Target>();
        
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