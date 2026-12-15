using System;
using UnityEngine;

namespace M320.Core.Kinematics
{
    /// <summary>
    /// Forward And Backward Reaching Inverse Kinematics
    /// </summary>
    public static class FABRIK
    {
        public static void Solve(Vector2 origin, Vector2 target, float[] lengths, Vector2[] points, int iterations)
        {
            ThrowIfInvalidArraySizes(lengths, points);

            if (iterations < 1) throw new ArgumentOutOfRangeException(nameof(iterations), iterations, "Iterations must be positive.");

            for (int i = 0; i < iterations; i++)
            {
                Solve_Internal(origin, target, lengths, points);
            }
        }
        public static void Solve(Vector2 origin, Vector2 target, float[] lengths, Vector2[] points) 
        {
            ThrowIfInvalidArraySizes(lengths, points);

            Solve_Internal(origin, target, lengths, points);
        }

        private static void ThrowIfInvalidArraySizes(float[] lengths, Vector2[] points) 
        {
            if (lengths.Length + 1 != points.Length)
                throw new InvalidOperationException("There must be one more point entry than there are length entries.");
        }
        private static void Solve_Internal(Vector2 origin, Vector2 target, float[] lengths, Vector2[] points)
        {
            SolveToTarget(target, lengths, points);
            SolveToOrigin(origin, lengths, points);
        }

        private static void SolveToTarget(Vector2 target, float[] lengths, Vector2[] points)
        {
            points[^1] = target;

            for (int i = lengths.Length - 1; i >= 0; i--)
            {
                points[i] = points[i + 1] - lengths[i] * Vector2.Normalize(points[i + 1] - points[i]);
            }
        }
        private static void SolveToOrigin(Vector2 origin, float[] lengths, Vector2[] points)
        {
            points[0] = origin;

            for (int i = 0; i < lengths.Length; i++)
            {
                points[i + 1] = points[i] + lengths[i] * Vector2.Normalize(points[i + 1] - points[i]);
            }
        }
    }
}
