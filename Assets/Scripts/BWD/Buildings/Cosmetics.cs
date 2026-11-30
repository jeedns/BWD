using System;
using UnityEngine;

namespace BWD.Buildings
{
    public class Cosmetics : MonoBehaviour
    {
        [Serializable]
        struct AudioSettings
        {
            public AudioClip BuildSucess;
            public AudioClip BuildFail;
        }
        
        [Serializable]
        struct SpriteColorSettings
        {
            public SpriteRenderer VisualRenderer;
            public Color DefaultColor;
            public Color CanPlace;
            public Color Obstructed;
        }

        [SerializeField] private Building building;
        [SerializeField] private SpriteColorSettings[] spriteColorSettings;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioSettings audioSettings;

        void Awake()
        {
            building.EventStateChange += OnStateChanged;
            building.Obstruction.EventObstructed += OnObstructed;
            building.Obstruction.EventFree += OnFree;
        }

        void OnEnable()
        {
            RefreshVisual();
        }

        void OnDestroy()
        {
            building.EventStateChange -= OnStateChanged;
            building.Obstruction.EventObstructed -= OnObstructed;
            building.Obstruction.EventFree -= OnFree;
        }

        private void OnStateChanged()
        {
            RefreshVisual();
        }
        
        private void OnObstructed()
        {
            RefreshVisual();            
        }
        
        private void OnFree()
        {
            RefreshVisual();
        }

        private void RefreshVisual()
        {
            foreach (SpriteColorSettings spriteColorSetting in spriteColorSettings)
            {
                if (spriteColorSetting.VisualRenderer != null)
                {
                    Color adjustableColor = building.Obstruction.IsObstructed ? spriteColorSetting.Obstructed : spriteColorSetting.CanPlace;    
                    
                    spriteColorSetting.VisualRenderer.color = building.CurrentState switch
                    {
                        BuildingState.Adjustable => adjustableColor,
                        BuildingState.Built => spriteColorSetting.DefaultColor,
                        _ => Color.clear
                    };
                }
            }
        }
    }
}