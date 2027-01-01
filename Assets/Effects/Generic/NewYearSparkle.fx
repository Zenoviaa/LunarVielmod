#include "../Helpers/Math.fxh"
sampler spriteSampler : register(s0);
float time;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0, float2 position : SV_Position) : COLOR0
{
    float hueShift = tintColor.r;
    float alpha = tintColor.a;
    float4 spriteColor = tex2D(spriteSampler, coords);
    spriteColor.rgb = ApplyHue(spriteColor.rgb, hueShift * 6.28);
    spriteColor *= lerp(0.3, 1.0, sin(time * 8.0 + position.x * 36.0 + position.y * 36.0) * 0.5 + 0.5);
    return spriteColor;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}