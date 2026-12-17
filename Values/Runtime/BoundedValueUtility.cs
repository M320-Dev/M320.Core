using System;

namespace M320.Core.Values
{
    public static class BoundedValueUtility 
    {
        #region Int

        public static bool Change(ref int value, int amount, int min, int max, out int changed)
        {
            changed = Change(ref value, amount, min, max);
            return changed != 0;
        }
        public static bool Add(ref int value, int amount, int max, out int added)
        {
            added = Add(ref value, amount, max);
            return added != 0;
        }
        public static bool Subtract(ref int value, int amount, int min, out int subtracted)
        {
            subtracted = Subtract(ref value, amount, min);
            return subtracted != 0;
        }

        public static int Change(ref int value, int amount, int min, int max)
        {
            ThrowIfRangeNotValid(min, max);
            ThrowIfValueOutOfRange(value, min, max);

            int previousValue = value;
            
            value = (int)Math.Clamp((long)value + amount, min, max);

            return value - previousValue;
        }
        public static int Add(ref int value, int amount, int max)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));

            return Change(ref value, amount, int.MinValue, max);
        }
        public static int Subtract(ref int value, int amount, int min)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));

            return -Change(ref value, -amount, min, int.MaxValue);
        }

        public static void ThrowIfRangeNotValid(int min, int max) 
        {
            if (min <= max) return;

            throw new ArgumentException("Min must not be greater than Max.");
        }
        public static void ThrowIfValueOutOfRange(int value, int min, int max)
        {
            if (value >= min && value <= max) return;

            throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be within range.");
        }

        #endregion

        #region Float

        public static bool Change(ref float value, float amount, float min, float max, out float changed)
        {
            changed = Change(ref value, amount, min, max);
            return changed != 0;
        }
        public static bool Add(ref float value, float amount, float max, out float added)
        {
            added = Add(ref value, amount, max);
            return added != 0;
        }
        public static bool Subtract(ref float value, float amount, float min, out float subtracted)
        {
            subtracted = Subtract(ref value, amount, min);
            return subtracted != 0;
        }

        public static float Change(ref float value, float amount, float min, float max)
        {
            if (!float.IsFinite(min)) throw new ArgumentOutOfRangeException(nameof(min), min, "Min must be finite.");
            if (!float.IsFinite(max)) throw new ArgumentOutOfRangeException(nameof(max), max, "Max must be finite.");
            if (!float.IsFinite(amount)) throw new ArgumentOutOfRangeException(nameof(amount), amount, "Amount must be finite.");
            if (!float.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be finite.");

            ThrowIfRangeNotValid(min, max);
            ThrowIfValueOutOfRange(value, min, max);

            float previousValue = value;

            value = (float)Math.Clamp((double)value + amount, min, max);

            return value - previousValue;
        }
        public static float Add(ref float value, float amount, float max)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));

            return Change(ref value, amount, float.MinValue, max);
        }
        public static float Subtract(ref float value, float amount, float min)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));

            return -Change(ref value, -amount, min, float.MaxValue);
        }

        public static void ThrowIfRangeNotValid(float min, float max)
        {
            if (min <= max) return;

            throw new ArgumentException("Min must not be greater than Max.");
        }
        public static void ThrowIfValueOutOfRange(float value, float min, float max)
        {
            if (value >= min && value <= max) return;

            throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be within range.");
        }

        #endregion
    }
}
