using NUnit.Framework;
using System;
using UnityEngine;

namespace M320.Core.Mathematics.Tests.Editor
{
    internal static class CalculusDifferentiateUtility
    {
        internal static void EnumerateDifferentiateDefinitions(Action<Calculus.DifferentiateDefinition> callback)
        {
            foreach (var item in Enum.GetValues(typeof(Calculus.DifferentiateDefinition)))
            {
                var definition = (Calculus.DifferentiateDefinition)item;
                callback.Invoke(definition);
            }
        }

        internal static void AssertApproximates(float result, float result_expected) 
        {
            bool approximates = MathUtility.ApproxiamteTruncation(result, result_expected, 2);

            Debug.Log($"result: {result} | result expected: {result_expected} | approximates: {approximates}");

            Assert.That(approximates, Is.True);
        }
    }
}
