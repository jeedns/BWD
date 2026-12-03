using System;
using UnityEngine;
using UnityEngine.UI;

namespace BWD
{
    public class PlayerInspectable : MonoBehaviour
    {
        [SerializeField] private GameObject uiPrefab;
        [SerializeField] private Button inspectButton;

        public event Action<bool> EventInspect;
        
        public bool BeingInspected => beingInspected;
        public GameObject UIPrefab { get => uiPrefab; set => uiPrefab = value; }

        private bool beingInspected;

        void Awake()
        {
            PlayerController.EventInspect += OnPlayerInspect;
            inspectButton.onClick.AddListener(OnInspectButtonClicked);
        }

        void OnDestroy()
        {
            PlayerController.EventInspect -= OnPlayerInspect;
            inspectButton.onClick.RemoveListener(OnInspectButtonClicked);

            if (beingInspected)
            {
                PlayerController.Instance.Inspect(null);
            }
        }

        private void OnPlayerInspect()
        {
            bool newBeingInspected = PlayerController.Instance.CurrentInspectable == this;
            
            if (beingInspected != newBeingInspected)
            {
                beingInspected = newBeingInspected;
                EventInspect?.Invoke(beingInspected);
            }
        }

        private void OnInspectButtonClicked()
        {
            PlayerController.Instance.Inspect(this);
        }

        public virtual bool CanInspect()
        {
            return !beingInspected;
        }
    }
}