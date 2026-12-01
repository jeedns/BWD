using System;
using BWD.Health;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace BWD
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class MinionMovement : MonoBehaviour
    {
        [SerializeField] private HealthOwner healthOwner;
        [SerializeField] private MinionDirection direction;
        [SerializeField] private float rotationSpeed;
        [SerializeField, Min(0)] private float moveSpeed = 1;

        public MinionDirection Direction
        {
            get { return direction; }
            set { direction = value; }
        }

        private new Rigidbody2D rigidbody2D;
        private Spline splinePath;
        private float splineLength = 0;
        private float positionOnSpline = 0;

        public event Action EventMoveCycleFinished;
        
        private void Awake()
        {
            if (healthOwner != null)
            {
                healthOwner.EventDie += OnDie;
            }
            
            rigidbody2D = GetComponent<Rigidbody2D>();
        }

        void OnDestroy()
        {
            if (healthOwner != null)
            {
                healthOwner.EventDie -= OnDie;
            }
        }

        void Start()
        {
            splinePath = MinionsSplinePath.Instance.Spline;
            splineLength = splinePath.GetLength();
        }

        void Update()
        {
        }

        private void FixedUpdate()
        {
            UpdateMovementFixed();
        }

        private void UpdateMovementFixed()
        {
            if (positionOnSpline == splineLength)
                return;
            
            float splineMovement = Time.fixedDeltaTime * moveSpeed;
            
            if (direction == MinionDirection.EnemyBase)
            {
                splineMovement = -splineMovement;
            }
            
            positionOnSpline = Mathf.Min(positionOnSpline + splineMovement, splineLength);
            float splineAlpha = Mathf.Lerp(0, 1, positionOnSpline / splineLength);   
            splinePath.Evaluate(splineAlpha, out float3 splinePos, out float3 splineTan, out float3 splineUp);
            Vector2 targetPosition = new Vector2(splinePos.x, splinePos.y);
            Vector2 moveDirection = (targetPosition -  rigidbody2D.position).normalized; 
            Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward ,new Vector3(moveDirection.x, moveDirection.y, 0));
            rigidbody2D.MovePositionAndRotation(targetPosition, Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));

            if (positionOnSpline == splineLength)
            {
                OnMoveCycleFinished();
            }
        }

        private void OnMoveCycleFinished()
        {
            EventMoveCycleFinished?.Invoke();
        }

        private void OnDie()
        {
            Destroy(this);
        }
    }
}

