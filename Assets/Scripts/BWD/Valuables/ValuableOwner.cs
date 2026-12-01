using UnityEngine;

namespace BWD.Valuables
{
    public class ValuableOwner : MonoBehaviour, IValuable
    {
        [SerializeField] private int buyPrice;
        [SerializeField] private int sellPrice;
        
        public int BuyPrice { get => buyPrice; set => buyPrice = value; }
        public int SellPrice { get => sellPrice; set => sellPrice = value; }
    }
}