using NUnit.Framework;
using UnityEngine;

namespace M320.Core.Reactives.Tests.Editor
{
    public sealed class ReactiveTests 
    {
        [TestCase(0, 0, false), TestCase(1, 1, false), TestCase(0, 1, true), TestCase(1, 2, true)]
        public void Reactive_SetValue(int previousValue, int value, bool expectedChanged) 
        {
            Reactive<int> reactive = previousValue;
            reactive.Changed += (p, c) => Debug.Log($"Changed: {p} => {c}");

            Assert.That(reactive.Value, Is.EqualTo(previousValue));

            SetValue(reactive, value, expectedChanged);
        }
        [TestCase(0, 0, false), TestCase(1, 1, false), TestCase(0, 1, true), TestCase(1, 2, true)]
        public void ReactiveTracker_SetValue(int previousValue, int value, bool expectedChanged)
        {
            ReactiveTracker<int> tracker = previousValue;
            tracker.Changed += (p, c) => Debug.Log($"Changed: {p} => {c}");

            Assert.That(tracker.Value, Is.EqualTo(previousValue));

            SetValue(tracker, value, expectedChanged, previousValue);
        }

        private static void SetValue<T>(Reactive<T> reactive, T value, bool expectedChanged = true)
        {
            Assert.That(reactive.SetValue(value), expectedChanged ? Is.True : Is.False);
            Assert.That(reactive.Value, Is.EqualTo(value));

            Debug.Log(reactive);
        }
        private static void SetValue<TValue>(ReactiveTracker<TValue> tracker, TValue value, bool expectedChanged, TValue expectedPreviousValue)
        {
            Assert.That(tracker.SetValue(value), expectedChanged ? Is.True : Is.False);
            Assert.That(tracker.Value, Is.EqualTo(value));
            Assert.That(tracker.PreviousValue, Is.EqualTo(expectedPreviousValue));

            Debug.Log(tracker);
        }
    }
}
