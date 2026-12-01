using System;
using UnityEngine;

namespace BWD.Buildings
{
    [RequireComponent(typeof(Collider2D))]
    public class Obstruction : MonoBehaviour
    {
        public Collider2D ObstructionCollider => obstructionCollider;
        public event Action EventObstructed;
        public event Action EventFree;

        
        private Collider2D obstructionCollider;
        private int colliderCount = 0;
        
        public bool IsObstructed => colliderCount > 0;
        
        void Awake()
        {
            obstructionCollider =  GetComponent<Collider2D>();
            obstructionCollider.isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            colliderCount++;

            if (colliderCount == 1)
            {
                EventObstructed?.Invoke();    
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (colliderCount == 0)
            {
                Debug.Log(string.Format("{0}'s exited a trigger with collider count 0", gameObject.name));
            }
            
            colliderCount = Mathf.Max(colliderCount - 1, 0);

            if (colliderCount == 0)
            {
                EventFree?.Invoke();
            }
        }
    }
}