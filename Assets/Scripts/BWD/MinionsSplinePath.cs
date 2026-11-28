using System;
using UnityEngine;
using UnityEngine.Splines;

namespace BWD
{
    public class MinionsSplinePath : MonoBehaviour
    {
        [SerializeField] private SplineContainer splineContainer;

        public static MinionsSplinePath Instance => instance;
        
        public Spline Spline => splineContainer.Spline;
        
        private static MinionsSplinePath instance;

        void Awake()
        {
            instance = this;
        }

        void Start()
        {
        }
    }
}