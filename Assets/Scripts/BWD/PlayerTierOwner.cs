using BWD.Valuables;
using UnityEngine;

namespace BWD
{
    public class PlayerTierOwner : TierOwner
    {
        [SerializeField] private int baseUpgradePrice;
        [SerializeField] private int upgradePriceIncrement;

        public int UpgradePrice => upgradePrice;

        private int upgradePrice;
        
        protected override void RefreshStats()
        {
            base.RefreshStats();
            upgradePrice = baseUpgradePrice + upgradePriceIncrement * CurrentTierPoint;
        }
    }
}