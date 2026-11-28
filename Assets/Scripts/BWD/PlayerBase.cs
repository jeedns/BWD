using System;
using UnityEngine;

namespace BWD
{
    public class PlayerBase : MonoBehaviour
    {
        private static PlayerBase instance;
        public static PlayerBase Instance => instance;

        private void Awake()
        {
            instance = this;
        }
    }
}