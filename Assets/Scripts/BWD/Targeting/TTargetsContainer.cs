using System;
using System.Collections.Generic;
using UnityEngine;

namespace BWD.Targeting
{
    public abstract class TTargetsContainer : MonoBehaviour
    {
        public GameObject PrimaryTarget => primaryTarget;
        public GameObject[] TargetCandidates => targetCandidates.ToArray();
        
        public event Action EventPrimaryTargetChange;
        public event Action EventCandidatesChange;

        protected GameObject primaryTarget;
        protected List<GameObject> targetCandidates = new List<GameObject>();
        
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