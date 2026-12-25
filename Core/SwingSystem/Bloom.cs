using System;

namespace Stellamod.Core.SwingSystem;

public struct Bloom
{
    public Color innerBloomColor;
    public Color outerBloomColor;
    public Func<float, Color> bloomColorFunction;
    public Func<float, float> bloomWidthFunction;

    public Color GetBloomColor(float ratio)
    {
        if (bloomColorFunction == null)
            return Color.White;
        return bloomColorFunction(ratio);
    }

    public float GetBloomWidth(float ratio)
    {
        if (bloomWidthFunction == null)
            return 64;
        return bloomWidthFunction(ratio);
    }
}
