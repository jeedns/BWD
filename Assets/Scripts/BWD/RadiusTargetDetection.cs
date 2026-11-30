using System;
using System.Collections.Generic;
using BWD.Teams;
using UnityEngine;

namespace BWD
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class RadiusTargetDetection : TTargetsContainer
    {
        [SerializeField, Min(0)] private float evaluateTargetsInterval = 0.1f;

        private CircleCollider2D circleCollider2D;

        void Awake()
        {
            circleCollider2D = GetComponent<CircleCollider2D>();
            circleCollider2D.isTrigger = true;
        }

        void Start()
        {
            InvokeRepeating(nameof(EvaluatePrimaryTarget), evaluateTargetsInterval, evaluateTargetsInterval);
            EvaluatePrimaryTarget();
        }

        void Update()
        {
            if (evaluateTargetsInterval == 0)
            {
                EvaluatePrimaryTarget();
            }
        }

        private void EvaluatePrimaryTarget()
        {
            GameObject closestCandidate = null;
            float closestDistance = -1;
            
            for (int i = targetCandidates.Count - 1; i >= 0; i--)
            {
                GameObject candidate = targetCandidates[i];

                if (candidate == null)
                {
                    targetCandidates.RemoveAt(i);
                    OnCandidatesChange();
                    continue;
                }

                float candidateDistance = Vector3.Distance(candidate.transform.position, transform.position);
                
                if (closestCandidate == null || candidateDistance < closestDistance)
                {
                    closestCandidate = candidate;
                    closestDistance = candidateDistance;
                }
            }

            primaryTarget = closestCandidate;
            OnPrimaryChange();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!gameObject.IsTeammate(other.gameObject, true))
            {
                GameObject teamMemberGameObject = other.GetTeamMemberGameObject();

                if (targetCandidates.Contains(teamMemberGameObject))
                    return;
                
                targetCandidates.Add(teamMemberGameObject);
                OnCandidatesChange();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            targetCandidates.Remove(other.gameObject);
            OnCandidatesChange();
        }
    }
}