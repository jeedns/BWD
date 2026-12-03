using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_EDITOR
namespace BWD.Editor
{
    [CustomEditor(typeof(SplineToEdgeCollider2D))]
    public class SplineToEdgeCollider2DEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            
            SplineToEdgeCollider2D splineToEdgeCollider2D = (SplineToEdgeCollider2D)target;
            if (GUILayout.Button("Apply")) ;
            {
                splineToEdgeCollider2D.Apply();
            }
        }
    }
}
#endif