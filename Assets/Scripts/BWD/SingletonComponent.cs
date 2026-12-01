using System;
using UnityEngine;

namespace BWD
{
    public abstract class SingletonComponent<T> : MonoBehaviour where T : MonoBehaviour
    {
        protected static T instance;
        public static T Instance => instance;
        
        protected virtual void Awake()
        {
            instance = this as T;
        }
    }
}