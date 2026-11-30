using UnityEngine;

namespace BWD.Teams
{
    public class TeamOwner : MonoBehaviour, ITeamMember
    {
        [SerializeField] private Team team;

        public Team Team
        {
            get => team; 
            set => team = value;
        }
    }
}