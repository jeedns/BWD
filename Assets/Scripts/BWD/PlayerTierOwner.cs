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
            upgradePrice = baseUpgradePrice + upgradePriceIncrement * (CurrentTierPoint - 1);
            base.RefreshStats();
        }

        public override bool CanUpgrade()
        {
            return base.CanUpgrade() && TowerDefenseGameState.Instance.Phase == TowerDefensePhase.Building;
        }
    }
}