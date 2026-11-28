using UnityEngine;

namespace BWD
{
    public class TeamOwner : MonoBehaviour, ITeamMember
    {
        [SerializeField] private Team team;
        
        public Team GetTeam()
        {
            return team;
        }

        public void SetTeam(Team newTeam)
        {
            team = newTeam;
        }
    }
}