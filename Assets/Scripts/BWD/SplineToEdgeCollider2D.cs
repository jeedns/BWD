using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace BWD
{
    public class SplineToEdgeCollider2D : MonoBehaviour
    {
        [SerializeField] private SplineContainer splineContainer;
        [SerializeField] private EdgeCollider2D edgeCollider2D;
        
        public void Apply()
        {
            Vector2[] points = new Vector2[splineContainer.Spline.Count];

            for (int i = 0; i < splineContainer.Spline.Count; i++)
            {
                float3 pos = splineContainer.Spline[i].Position;
                points[i] = new Vector2(pos.x, pos.y);
            }
            
            edgeCollider2D.points = points;
        }
    }
}