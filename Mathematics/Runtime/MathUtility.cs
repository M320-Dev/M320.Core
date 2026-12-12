using System;

namespace M320.Core.Mathematics
{
    public static class MathUtility
    {
        public static float Truncate(float x, int decimalCount = 0)
        {
            float pow = MathF.Pow(10f, decimalCount);
            return (int)(x * pow) / pow;
        }
        public static bool ApproxiamteTruncation(float a, float b, int decimalCount = 0)
        {
            return MathF.Abs(b - a) < MathF.Pow(10f, -(float)decimalCount);
        }
    }
}
