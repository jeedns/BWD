using BWD.Health;
using BWD.Teams;
using UnityEngine;

namespace BWD.Targeting
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class RadiusTargetDetection : TTargetsContainer
    {
        [SerializeField, Min(0)] private float evaluateTargetsInterval = 0.1f;

        private CircleCollider2D circleCollider2D;

        public float Range
        {
            get => circleCollider2D.radius;
            set
            {
                circleCollider2D.radius = value;
                Physics2D.SyncTransforms();
            }
        }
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
            Target closestCandidate = new Target();
            float closestDistance = -1;
            
            for (int i = targetCandidates.Count - 1; i >= 0; i--)
            {
                Target candidate = targetCandidates[i];

                if (candidate.GameObject == null || candidate.IsDead)
                {
                    targetCandidates.RemoveAt(i);
                    OnCandidatesChange();
                    continue;
                }

                float candidateDistance = Vector3.Distance(candidate.GameObject.transform.position, transform.position);
                
                if (closestCandidate.GameObject == null || candidateDistance < closestDistance)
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

                if (targetCandidates.Exists(candidate => candidate.GameObject == teamMemberGameObject))
                    return;

                Target candidate;
                candidate.GameObject = teamMemberGameObject;
                candidate.Health = teamMemberGameObject.GetComponent<IHealth>();

                targetCandidates.Add(candidate);
                OnCandidatesChange();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            int candidateIndex = targetCandidates.FindIndex(candidate => candidate.GameObject == other.gameObject);
            
            if (candidateIndex < 0)
                return;

            targetCandidates.RemoveAt(candidateIndex);
            OnCandidatesChange();
        }
    }
}