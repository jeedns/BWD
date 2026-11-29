using System;
using UnityEngine;

namespace BWD
{
    [RequireComponent(typeof(Collider2D))]
    public class BuildObstruction : MonoBehaviour
    {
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
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (colliderCount == 0)
            {
                Debug.Log(string.Format("{0}'s exited a trigger with collider count 0", gameObject.name));
            }
            
            colliderCount = Mathf.Max(colliderCount - 1, 0);
        }
    }
}