using System.Linq;
using UnityEngine;

namespace M320.Core.Kinematics.Samples.Limb
{
    public sealed class Limb : MonoBehaviour
    {
        [SerializeField] private LineRenderer m_lineRenderer;
        [SerializeField] private Transform m_target;
        [SerializeField, Min(1)] private int m_iterations = 8;

        private float[] _lengths;
        private Vector2[] _points2D;
        private Vector3[] _points3D;

        private void Awake()
        {
            var points = GetPoints();
            _lengths = GetLengths(points);
        }

        private void Update()
        {
            if (!transform.hasChanged && !m_target.hasChanged) return;

            transform.hasChanged = false;
            m_target.hasChanged = false;

            SolveIK();
        }

        private void SolveIK() 
        {
            _points3D = GetPoints();
            _points2D = _points3D.Select(v => (Vector2)v).ToArray();

            FABRIK.Solve(transform.position, m_target.position, _lengths, _points2D, m_iterations);

            _points3D = _points2D.Select(v => (Vector3)v).ToArray();
            m_lineRenderer.SetPositions(_points3D);
        }

        private Vector3[] GetPoints() 
        {
            var points = new Vector3[m_lineRenderer.positionCount];

            for (int i = 0; i < points.Length; i++)
            {
                points[i] = m_lineRenderer.GetPosition(i);
            }

            return points;
        }
        private float[] GetLengths(Vector3[] points)
        {
            var lengths = new float[points.Length - 1];

            for (int i = 0; i < lengths.Length; i++)
            {
                lengths[i] = Vector3.Distance(points[i], points[i + 1]);
            }

            return lengths;
        }
    }
}
