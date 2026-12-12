using System;
using System.Collections.Generic;

namespace M320.Core.Mathematics
{
    public static partial class Calculus 
    {
        public enum DifferentiateDefinition 
        {
            Central,
            Forward,
            Backward
        }

        public const float DefaultStep = 1e-3f;

        public static ScalarFunc1 Differentiate(
            ScalarFunc1 f,
            DifferentiateDefinition definition = DifferentiateDefinition.Central, 
            float dx = DefaultStep) 
        {
            return definition switch
            {
                DifferentiateDefinition.Central => x => (f.Invoke(x + dx) - f.Invoke(x - dx)) / (2f * dx),
                DifferentiateDefinition.Forward => x => (f.Invoke(x + dx) - f.Invoke(x)) / dx,
                DifferentiateDefinition.Backward => x => (f.Invoke(x) - f.Invoke(x - dx)) / dx,
                _ => throw new ArgumentOutOfRangeException(nameof(definition)),
            };
        }

        // 2D
        public static ScalarFunc2 DifferentiatePartialX(
            ScalarFunc2 f,
            DifferentiateDefinition definition = DifferentiateDefinition.Central,
            float dx = DefaultStep)
        {
            return (x, y) => Differentiate(t => f.Invoke(t, y), definition, dx).Invoke(x);
        }
        public static ScalarFunc2 DifferentiatePartialY(
            ScalarFunc2 f,
            DifferentiateDefinition definition = DifferentiateDefinition.Central, 
            float dy = DefaultStep)
        {
            return (x, y) => Differentiate(t => f.Invoke(x, t), definition, dy).Invoke(y);
        }

        // 3D
        public static ScalarFunc3 DifferentiatePartialX(
            ScalarFunc3 f,
            DifferentiateDefinition definition = DifferentiateDefinition.Central,
            float dx = DefaultStep)
        {
            return (x, y, z) => Differentiate(t => f.Invoke(t, y, z), definition, dx).Invoke(x);
        }
        public static ScalarFunc3 DifferentiatePartialY(
            ScalarFunc3 f,
            DifferentiateDefinition definition = DifferentiateDefinition.Central,
            float dy = DefaultStep)
        {
            return (x, y, z) => Differentiate(t => f.Invoke(x, t, z), definition, dy).Invoke(y);
        }
        public static ScalarFunc3 DifferentiatePartialZ(
            ScalarFunc3 f,
            DifferentiateDefinition definition = DifferentiateDefinition.Central,
            float dz = DefaultStep)
        {
            return (x, y, z) => Differentiate(t => f.Invoke(x, y, t), definition, dz).Invoke(z);
        }

        // 4D
        public static ScalarFunc4 DifferentiatePartialX(
            ScalarFunc4 f,
            DifferentiateDefinition definition = DifferentiateDefinition.Central,
            float dx = DefaultStep)
        {
            return (x, y, z, w) => Differentiate(t => f.Invoke(t, y, z, w), definition, dx).Invoke(x);
        }
        public static ScalarFunc4 DifferentiatePartialY(
            ScalarFunc4 f,
            DifferentiateDefinition definition = DifferentiateDefinition.Central,
            float dy = DefaultStep)
        {
            return (x, y, z, w) => Differentiate(t => f.Invoke(x, t, z, w), definition, dy).Invoke(y);
        }
        public static ScalarFunc4 DifferentiatePartialZ(
            ScalarFunc4 f,
            DifferentiateDefinition definition = DifferentiateDefinition.Central,
            float dz = DefaultStep)
        {
            return (x, y, z, w) => Differentiate(t => f.Invoke(x, y, t, w), definition, dz).Invoke(z);
        }
        public static ScalarFunc4 DifferentiatePartialW(
            ScalarFunc4 f,
            DifferentiateDefinition definition = DifferentiateDefinition.Central,
            float dw = DefaultStep)
        {
            return (x, y, z, w) => Differentiate(t => f.Invoke(x, y, z, t), definition, dw).Invoke(w);
        }

        public static ScalarFuncN DifferentiatePartial(
            ScalarFuncN f, 
            int paramIndex,
            DifferentiateDefinition definition = DifferentiateDefinition.Central,
            float h = DefaultStep)
        {
            return X =>
            {
                if (paramIndex < 0 || paramIndex >= X.Count)
                    throw new ArgumentOutOfRangeException(
                        nameof(paramIndex), 
                        paramIndex, 
                        $"ParamIndex must be a non-negative that's less than {X.Count}.");

                float F(float t)
                {
                    var _X = new List<float>(X)
                    {
                        [paramIndex] = t
                    };
                    return f.Invoke(_X);
                }

                return Differentiate(F, definition, h).Invoke(X[paramIndex]);
            };
        }
    }
}
