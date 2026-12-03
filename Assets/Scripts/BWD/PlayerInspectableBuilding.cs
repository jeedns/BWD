using BWD.Buildings;
using UnityEngine;

namespace BWD
{
    public class PlayerInspectableBuilding : PlayerInspectable
    {
        [SerializeField] private Building building;
        
        public override bool CanInspect()
        {
            return base.CanInspect() && building.CurrentState == BuildingState.Built;
        }
    }
}