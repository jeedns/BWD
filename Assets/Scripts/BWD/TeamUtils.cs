using UnityEngine;

namespace BWD
{
    public static class TeamUtils
    {
        public static bool IsTeammate(this GameObject a, GameObject b, bool fallback = false)
        {
            if (a == null || b == null)
                return fallback;
            
            ITeamMember aTeamMember = a.GetComponentInParent<ITeamMember>();
            ITeamMember bTeamMember = b.GetComponentInParent<ITeamMember>();

            if (aTeamMember == null || bTeamMember == null)
            {
                return fallback;
            }

            return aTeamMember.GetTeam() == bTeamMember.GetTeam();
        }

        public static GameObject GetTeamMemberGameObject(this GameObject target)
        {
            if (target == null)
                return null;
            
            Component teamMemberComponent = target.GetComponentInParent<ITeamMember>() as Component;
            return teamMemberComponent == null ? null : teamMemberComponent.gameObject;
        }

        public static GameObject GetTeamMemberGameObject(this Component target)
        {
            if (target == null)
                return null;
            
            return GetTeamMemberGameObject(target.gameObject);
        }
    }
}