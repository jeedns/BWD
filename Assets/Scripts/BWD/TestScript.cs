using System;
using UnityEngine;

namespace BWD
{
    public class TestScript : MonoBehaviour
    {
        [SerializeField] private GameObject a;
        [SerializeField] private GameObject b;

        private void Start()
        {
            Debug.Log(string.Format("{0} is {1}'s teammate: {2}", a.name, b.name, a.IsTeammate(b)));
        }
    }
}