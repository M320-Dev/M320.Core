using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace M320.Core.Mathematics.Tests.Editor
{
    public sealed class CalculusDifferentiateTests
    {
        #region Helpers

        #region 1D

        private void Differentiate(ScalarFunc1 f, ScalarFunc1 Df_expected, float x)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                Differentiate(f, Df_expected, x, definition);
            });
        }
        
        private void Differentiate(ScalarFunc1 f, ScalarFunc1 Df_expected, float x, Calculus.DifferentiateDefinition definition)
        {
            var Df = Calculus.Differentiate(f, definition);

            float result = Df.Invoke(x);
            float result_expected = Df_expected.Invoke(x);

            bool approximates = MathUtility.ApproxiamteTruncation(result, result_expected, 2);

            Debug.Log($"result: {result} | result expected: {result_expected} | approximates: {approximates} | definition: {definition}");

            Assert.That(approximates, Is.True);
        }

        #endregion

        #region 2D

        private void DifferentiatePartialX(ScalarFunc2 f, ScalarFunc2 dfdx_expected, float x, float y)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                DifferentiatePartialX(f, dfdx_expected, x, y, definition);
            });
        }
        private void DifferentiatePartialY(ScalarFunc2 f, ScalarFunc2 dfdy_expected, float x, float y)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                DifferentiatePartialY(f, dfdy_expected, x, y, definition);
            });
        }

        private void DifferentiatePartialX(ScalarFunc2 f, ScalarFunc2 dfdx_expected, float x, float y, Calculus.DifferentiateDefinition definition)
        {
            var dfdx = Calculus.DifferentiatePartialX(f, definition);

            float result = dfdx.Invoke(x, y);
            float result_expected = dfdx_expected.Invoke(x, y);

            CalculusDifferentiateUtility.AssertApproximates(result, result_expected);
        }
        private void DifferentiatePartialY(ScalarFunc2 f, ScalarFunc2 dfdy_expected, float x, float y, Calculus.DifferentiateDefinition definition)
        {
            var dfdy = Calculus.DifferentiatePartialY(f, definition);

            float result = dfdy.Invoke(x, y);
            float result_expected = dfdy_expected.Invoke(x, y);

           CalculusDifferentiateUtility.AssertApproximates(result, result_expected);
        }

        #endregion

        #region 3D

        private void DifferentiatePartialX(ScalarFunc3 f, ScalarFunc3 dfdx_expected, float x, float y, float z)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                DifferentiatePartialX(f, dfdx_expected, x, y, z, definition);
            });
        }
        private void DifferentiatePartialY(ScalarFunc3 f, ScalarFunc3 dfdy_expected, float x, float y, float z)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                DifferentiatePartialY(f, dfdy_expected, x, y, z, definition);
            });
        }
        private void DifferentiatePartialZ(ScalarFunc3 f, ScalarFunc3 dfdz_expected, float x, float y, float z)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                DifferentiatePartialZ(f, dfdz_expected, x, y, z, definition);
            });
        }

        private void DifferentiatePartialX(ScalarFunc3 f, ScalarFunc3 dfdx_expected, float x, float y, float z, Calculus.DifferentiateDefinition definition)
        {
            var dfdx = Calculus.DifferentiatePartialX(f, definition);

            float result = dfdx.Invoke(x, y, z);
            float result_expected = dfdx_expected.Invoke(x, y, z);

           CalculusDifferentiateUtility.AssertApproximates(result, result_expected);
        }
        private void DifferentiatePartialY(ScalarFunc3 f, ScalarFunc3 dfdy_expected, float x, float y, float z, Calculus.DifferentiateDefinition definition)
        {
            var dfdy = Calculus.DifferentiatePartialY(f, definition);

            float result = dfdy.Invoke(x, y, z);
            float result_expected = dfdy_expected.Invoke(x, y, z);

           CalculusDifferentiateUtility.AssertApproximates(result, result_expected);
        }
        private void DifferentiatePartialZ(ScalarFunc3 f, ScalarFunc3 dfdz_expected, float x, float y, float z, Calculus.DifferentiateDefinition definition)
        {
            var dfdz = Calculus.DifferentiatePartialZ(f, definition);

            float result = dfdz.Invoke(x, y, z);
            float result_expected = dfdz_expected.Invoke(x, y, z);

           CalculusDifferentiateUtility.AssertApproximates(result, result_expected);
        }

        #endregion

        #region 4D

        private void DifferentiatePartialX(ScalarFunc4 f, ScalarFunc4 dfdx_expected, float x, float y, float z, float w)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                DifferentiatePartialX(f, dfdx_expected, x, y, z, w, definition);
            });
        }
        private void DifferentiatePartialY(ScalarFunc4 f, ScalarFunc4 dfdy_expected, float x, float y, float z, float w)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                DifferentiatePartialY(f, dfdy_expected, x, y, z, w, definition);
            });
        }
        private void DifferentiatePartialZ(ScalarFunc4 f, ScalarFunc4 dfdz_expected, float x, float y, float z, float w)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                DifferentiatePartialZ(f, dfdz_expected, x, y, z, w, definition);
            });
        }
        private void DifferentiatePartialW(ScalarFunc4 f, ScalarFunc4 dfdw_expected, float x, float y, float z, float w)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                DifferentiatePartialW(f, dfdw_expected, x, y, z, w, definition);
            });
        }

        private void DifferentiatePartialX(ScalarFunc4 f, ScalarFunc4 dfdx_expected, float x, float y, float z, float w, Calculus.DifferentiateDefinition definition)
        {
            var dfdx = Calculus.DifferentiatePartialX(f, definition);

            float result = dfdx.Invoke(x, y, z, w);
            float result_expected = dfdx_expected.Invoke(x, y, z, w);

           CalculusDifferentiateUtility.AssertApproximates(result, result_expected);
        }
        private void DifferentiatePartialY(ScalarFunc4 f, ScalarFunc4 dfdy_expected, float x, float y, float z, float w, Calculus.DifferentiateDefinition definition)
        {
            var dfdy = Calculus.DifferentiatePartialY(f, definition);

            float result = dfdy.Invoke(x, y, z, w);
            float result_expected = dfdy_expected.Invoke(x, y, z, w);

           CalculusDifferentiateUtility.AssertApproximates(result, result_expected);
        }
        private void DifferentiatePartialZ(ScalarFunc4 f, ScalarFunc4 dfdz_expected, float x, float y, float z, float w, Calculus.DifferentiateDefinition definition)
        {
            var dfdz = Calculus.DifferentiatePartialZ(f, definition);

            float result = dfdz.Invoke(x, y, z, w);
            float result_expected = dfdz_expected.Invoke(x, y, z, w);

           CalculusDifferentiateUtility.AssertApproximates(result, result_expected);
        }
        private void DifferentiatePartialW(ScalarFunc4 f, ScalarFunc4 dfdw_expected, float x, float y, float z, float w, Calculus.DifferentiateDefinition definition)
        {
            var dfdw = Calculus.DifferentiatePartialW(f, definition);

            float result = dfdw.Invoke(x, y, z, w);
            float result_expected = dfdw_expected.Invoke(x, y, z, w);

           CalculusDifferentiateUtility.AssertApproximates(result, result_expected);
        }

        #endregion

        #region ND

        private void DifferentiatePartial(ScalarFuncN f, ScalarFuncN DfX_expected, IReadOnlyList<float> X, int paramIndex)
        {
            CalculusDifferentiateUtility.EnumerateDifferentiateDefinitions(definition =>
            {
                DifferentiatePartial(f, DfX_expected, X, paramIndex, definition);
            });
        }
        
        private void DifferentiatePartial(ScalarFuncN f, ScalarFuncN dfdy_expected, IReadOnlyList<float> X, int paramIndex, Calculus.DifferentiateDefinition definition)
        {
            var DfX = Calculus.DifferentiatePartial(f, paramIndex, definition);

            float result = DfX.Invoke(X);
            float result_expected = dfdy_expected.Invoke(X);

           CalculusDifferentiateUtility.AssertApproximates(result, result_expected);
        }

        #endregion

        #endregion

        #region Tests

        #region 1D

        [TestCase(0), TestCase(1), TestCase(2)]
        public void Differentiate_XSquared(float x)
        {
            float f(float x) => x * x;
            float Df_expected(float x) => 2f * x;

            Debug.Log("f = x^2, df/dx = 2x");

            Differentiate(f, Df_expected, x);
        }
        [TestCase(0), TestCase(1), TestCase(2)]
        public void Differentiate_XCubed(float x)
        {
            float f(float x) => x * x * x;
            float Df_expected(float x) => 3f * x * x;

            Debug.Log("f = x^3, df/dx = 3x^2");

            Differentiate(f, Df_expected, x);
        }

        #endregion

        #region 2D

        [TestCase(0, 0), TestCase(0, 1), TestCase(1, 1), TestCase(1, 2), TestCase(2, 2)]
        public void DifferentiatePartialX_XSquaredSinY(float x, float y)
        {
            float f(float x, float y) => x * x * MathF.Sin(y);
            float dfdx_expected(float x, float y) => 2f * x * MathF.Sin(y);

            Debug.Log("f = x^2 * sin(y), df/dx = 2x * sin(y)");

            DifferentiatePartialX(f, dfdx_expected, x, y);
        }
        [TestCase(0, 0), TestCase(0, 1), TestCase(1, 1), TestCase(1, 2), TestCase(2, 2)]
        public void DifferentiatePartialY_XSquaredSinY(float x, float y)
        {
            float f(float x, float y) => x * x * MathF.Sin(y);
            float dfdy_expected(float x, float y) => x * x * MathF.Cos(y);

            Debug.Log("f = x^2 * sin(y), df/dy = x^2 * cos(y)");

            DifferentiatePartialY(f, dfdy_expected, x, y);
        }

        #endregion

        #region 3D

        [TestCase(0, 0, 0), TestCase(0, 1, 2), TestCase(1, 1, 1), TestCase(1, 2, 3), TestCase(2, 2, 2)]
        public void DifferentiatePartialX_XYZ(float x, float y, float z)
        {
            float f(float x, float y, float z) => x * y * z;
            float dfdx_expected(float x, float y, float z) => y * z;

            Debug.Log("f = xyz, df/dx = yz");

            DifferentiatePartialX(f, dfdx_expected, x, y, z);
        }
        [TestCase(0, 0, 0), TestCase(0, 1, 2), TestCase(1, 1, 1), TestCase(1, 2, 3), TestCase(2, 2, 2)]
        public void DifferentiatePartialY_XYZ(float x, float y, float z)
        {
            float f(float x, float y, float z) => x * y * z;
            float dfdy_expected(float x, float y, float z) => x * z;

            Debug.Log("f = xyz, df/dy = xz");

            DifferentiatePartialY(f, dfdy_expected, x, y, z);
        }
        [TestCase(0, 0, 0), TestCase(0, 1, 2), TestCase(1, 1, 1), TestCase(1, 2, 3), TestCase(2, 2, 2)]
        public void DifferentiatePartialZ_XYZ(float x, float y, float z)
        {
            float f(float x, float y, float z) => x * y * z;
            float dfdz_expected(float x, float y, float z) => x * y;

            Debug.Log("f = xyz, df/dz = xy");

            DifferentiatePartialZ(f, dfdz_expected, x, y, z);
        }

        #endregion

        #region 4D

        [TestCase(0, 0, 0, 0), TestCase(0, 1, 2, 3), TestCase(1, 1, 1, 1), TestCase(1, 2, 3, 4), TestCase(2, 2, 2, 2)]
        public void DifferentiatePartialX_XYZW(float x, float y, float z, float w)
        {
            float f(float x, float y, float z, float w) => x * y * z;
            float dfdx_expected(float x, float y, float z, float w) => y * z;

            Debug.Log("f = xyzw, df/dx = yzw");

            DifferentiatePartialX(f, dfdx_expected, x, y, z, w);
        }
        [TestCase(0, 0, 0, 0), TestCase(0, 1, 2, 3), TestCase(1, 1, 1, 1), TestCase(1, 2, 3, 4), TestCase(2, 2, 2, 2)]
        public void DifferentiatePartialY_XYZW(float x, float y, float z, float w)
        {
            float f(float x, float y, float z, float w) => x * y * z;
            float dfdy_expected(float x, float y, float z, float w) => x * z;

            Debug.Log("f = xyzw, df/dy = xzw");

            DifferentiatePartialY(f, dfdy_expected, x, y, z, w);
        }
        [TestCase(0, 0, 0, 0), TestCase(0, 1, 2, 3), TestCase(1, 1, 1, 1), TestCase(1, 2, 3, 4), TestCase(2, 2, 2, 2)]
        public void DifferentiatePartialZ_XYZW(float x, float y, float z, float w)
        {
            float f(float x, float y, float z, float w) => x * y * z;
            float dfdz_expected(float x, float y, float z, float w) => x * y;

            Debug.Log("f = xyzw, df/dz = xyw");

            DifferentiatePartialZ(f, dfdz_expected, x, y, z, w);
        }
        [TestCase(0, 0, 0, 0), TestCase(0, 1, 2, 3), TestCase(1, 1, 1, 1), TestCase(1, 2, 3, 4), TestCase(2, 2, 2, 2)]
        public void DifferentiatePartialW_XYZW(float x, float y, float z, float w)
        {
            float f(float x, float y, float z, float w) => x * y * z;
            float dfdz_expected(float x, float y, float z, float w) => x * y;

            Debug.Log("f = xyzw, df/dz = xyz");

            DifferentiatePartialZ(f, dfdz_expected, x, y, z, w);
        }

        #endregion

        #region ND

        [
            TestCase(new float[3] { 1, 2, 3 }, 0), 
            TestCase(new float[3] { 1, 2, 3 }, 1), 
            TestCase(new float[3] { 1, 2, 3 }, 2)
        ]
        public void DifferentiatePartial_XMagnitude(IReadOnlyList<float> X, int paramIndex)
        {
            float f(IReadOnlyList<float> X)
            {
                float sqrMagnitude = 0f;

                foreach (var param in X)
                {
                    sqrMagnitude += param * param;
                }

                return MathF.Sqrt(sqrMagnitude);
            }
            float DfX_expected(IReadOnlyList<float> X) => X[paramIndex] / f(X);

            Debug.Log($"f(X) = ||X||, df/dX[{paramIndex}](X) = X[{paramIndex}] / ||X||");

            DifferentiatePartial(f, DfX_expected, X, paramIndex);
        }

        #endregion

        #endregion
    }
}
