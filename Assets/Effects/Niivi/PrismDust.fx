#include "../Helpers/Math.fxh"
sampler spriteSampler : register(s0);
float time;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0) : COLOR0
{
    float4 spriteColor = tex2D(spriteSampler, coords);
    float2 dirToPixel = (coords - float2(0.5, 0.5));
    float offset = atan2(dirToPixel.y, dirToPixel.x);
    spriteColor.rgb = ApplyHue(spriteColor.rgb, time * 4.0 + tintColor.r * 36.0 + offset * 36.0);
    return spriteColor * tintColor.a;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}