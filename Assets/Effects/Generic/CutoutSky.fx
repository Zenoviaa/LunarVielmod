#include "../Helpers/Math.fxh"
sampler spriteSampler : register(s0);
float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0, float2 position : SV_Position) : COLOR0
{
    return tintColor;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}