using UnityEngine;

namespace BWD
{
    public class BuildingHandler : MonoBehaviour
    {
        [SerializeField] private Grid grid;
        [SerializeField] private float buildY;

        public float BuildY => buildY;
        public Grid Grid => grid;
    }
}
