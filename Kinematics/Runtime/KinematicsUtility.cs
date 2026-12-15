using UnityEngine;

namespace M320.Core.Kinematics
{
    public static class KinematicsUtility
    {
        public static void GetAngles(Vector2 referenceDirection, Vector2[] points, float[] angles) 
        {
            Vector2 previous = referenceDirection;

            for (int i = 0; i < angles.Length; i++)
            {
                Vector2 direction = points[i + 1] - points[i];

                angles[i] = Vector2.SignedAngle(previous, direction);

                previous = direction;
            }
        }
        public static void GetPoints(Vector2 origin, float referenceAngle, float[] lengths, float[] angles, Vector2[] points)
        {
            points[0] = origin;
            float angle = referenceAngle;

            for (int i = 0; i < lengths.Length; i++)
            {
                angle += angles[i];

                float rad = angle * Mathf.Deg2Rad;

                Vector2 direction = new(Mathf.Cos(rad), Mathf.Sin(rad));

                points[i + 1] = points[i] + direction * lengths[i];
            }
        }
    }
}
