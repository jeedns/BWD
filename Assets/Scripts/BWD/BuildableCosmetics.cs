using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace BWD
{
    public class BuildableCosmetics : MonoBehaviour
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

        [SerializeField] private Buildable buildable;
        [SerializeField] private SpriteColorSettings[] spriteColorSettings;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioSettings audioSettings;

        void Awake()
        {
            buildable.EventStateChange += OnStateChanged;
            buildable.BuildObstruction.EventObstructed += OnObstructed;
            buildable.BuildObstruction.EventFree += OnFree;
        }

        void OnEnable()
        {
            RefreshVisual();
        }

        void OnDestroy()
        {
            buildable.EventStateChange -= OnStateChanged;
            buildable.BuildObstruction.EventObstructed -= OnObstructed;
            buildable.BuildObstruction.EventFree -= OnFree;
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
                    Color adjustableColor = buildable.BuildObstruction.IsObstructed ? spriteColorSetting.Obstructed : spriteColorSetting.CanPlace;    
                    
                    spriteColorSetting.VisualRenderer.color = buildable.CurrentState switch
                    {
                        BuildableState.Adjustable => adjustableColor,
                        BuildableState.Built => spriteColorSetting.DefaultColor,
                        _ => Color.clear
                    };
                }
            }
        }
    }
}