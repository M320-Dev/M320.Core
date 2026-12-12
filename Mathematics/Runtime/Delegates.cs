using System.Collections.Generic;

namespace M320.Core.Mathematics
{
    public delegate float ScalarFunc1(float x);
    public delegate float ScalarFunc2(float x, float y);
    public delegate float ScalarFunc3(float x, float y, float z);
    public delegate float ScalarFunc4(float x, float y, float z, float w);
    public delegate float ScalarFuncN(IReadOnlyList<float> X);
}
