using System;
using BWD.Health;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BWD
{
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] private HealthOwner healthOwner;
        [SerializeField] private TMP_Text text;
        [SerializeField] private Image fillImage;
        [SerializeField] private string textFormat = "{0}/{1}";

        public HealthOwner HealthOwner
        {
            get
            {
                return healthOwner;   
            }
            set
            {
                if (healthOwner != null)
                {
                    healthOwner.EventHealthChange -= OnHealthChange;
                }
                
                healthOwner = value;

                if (value != null)
                {
                    value.EventHealthChange += OnHealthChange;
                    Refresh();
                }
            }
        }
        
        void Awake()
        {
            if (healthOwner != null)
            {
                healthOwner.EventHealthChange += OnHealthChange;
            }
        }

        void OnDestroy()
        {
            if (healthOwner != null)
            {
                healthOwner.EventHealthChange -= OnHealthChange;
            }
        }

        private void Start()
        {
            Refresh();
        }

        private void OnHealthChange()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (healthOwner == null)
                return;
                
            if (text != null)
            {
                text.text = string.Format(textFormat, healthOwner.HealthPoint, healthOwner.MaxHealth);
            }

            if (fillImage != null)
            {
                fillImage.fillAmount = (float)healthOwner.HealthPoint / healthOwner.MaxHealth;
            }
        }
    }
}