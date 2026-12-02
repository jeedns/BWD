using System;
using UnityEngine;

namespace BWD.Buildings
{
    public class ObstructionCosmetics : MonoBehaviour
    {
        [SerializeField] private Obstruction obstruction;
        [SerializeField] private Sprite circleSprite;
        [SerializeField] private Sprite squareSprite;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField, Min(0)] private float scaleFactor;
        [SerializeField] private Color obstructed;
        [SerializeField] private Color freeColor;
        
        private Collider2D ObstructionCollider => obstruction.ObstructionCollider;
        
        void Awake()
        {
            obstruction.EventFree += OnFree;
            obstruction.EventObstructed += OnObstructed;
            PlayerController.EventSelectBuildingSlot += OnSelectBuildingSlot;
        }

        void OnDestroy()
        {
            obstruction.EventFree -= OnFree;
            obstruction.EventObstructed -= OnObstructed;
            PlayerController.EventSelectBuildingSlot -= OnSelectBuildingSlot;
        }
        
        void Start()
        {
            BoxCollider2D boxCollider2D = ObstructionCollider as BoxCollider2D;
            CircleCollider2D circleCollider2D = ObstructionCollider as CircleCollider2D;
            
            if (boxCollider2D != null)
            {
                spriteRenderer.sprite = squareSprite;
                float scale = boxCollider2D.transform.localScale.magnitude * scaleFactor;
                spriteRenderer.transform.localScale = boxCollider2D.size * scale;
            }
            else if (circleCollider2D != null)
            {
                spriteRenderer.sprite = circleSprite;
                float scale = circleCollider2D.radius * circleCollider2D.transform.localScale.magnitude * scaleFactor;
                spriteRenderer.transform.localScale = Vector3.one * scale;
            }
            else
            {
                gameObject.SetActive(false);
            }
            
            RefreshAppereance();
        }

        private void OnSelectBuildingSlot()
        {
            RefreshAppereance();
        }

        private void OnFree()
        {
            RefreshAppereance();
        }

        private void OnObstructed()
        {
            RefreshAppereance();
        }

        private void RefreshAppereance()
        {
            spriteRenderer.color = obstruction.IsObstructed ?  obstructed : freeColor;  
            spriteRenderer.gameObject.SetActive(PlayerController.Instance.BuildingToPlace != null);
            spriteRenderer.transform.position = ObstructionCollider.transform.position + new Vector3(
                ObstructionCollider.offset.x, 
                ObstructionCollider.offset.y, 
                0);
        }
    }
}