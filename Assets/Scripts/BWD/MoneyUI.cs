using System;
using TMPro;
using UnityEngine;

namespace BWD
{
    public class MoneyUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private string moneyFormat = "${0}";
        
        void Awake()
        {
            PlayerController.EventMoneyChange += OnMoneyChanged;
        }

        void OnDestroy()
        {
            PlayerController.EventMoneyChange += OnMoneyChanged;
        }

        void Start()
        {
            Refresh();    
        }

        private void OnMoneyChanged()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (moneyText != null)
            {
                moneyText.text = string.Format(moneyFormat, PlayerController.Instance.Money);
            }
        }
    }
}