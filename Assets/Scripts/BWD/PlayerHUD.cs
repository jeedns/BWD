using UnityEngine;

namespace BWD
{
    public class PlayerHUD : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        
        public PlayerController PlayerController => playerController;
    }
}