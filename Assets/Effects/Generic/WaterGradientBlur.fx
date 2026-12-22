#include "../Helpers/Math.fxh"
sampler2D spriteSampler : register(s0);
sampler2D tileSampler = sampler_state
{

};
float2 texelSize;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0) : COLOR0
{
    const float2 offsets[5] =
    {
        float2(-texelSize.x, 0.0),
        float2(texelSize.x, 0.0),
        float2(0.0, -texelSize.y),
        float2(-texelSize.x, -texelSize.y),
        float2(texelSize.x, -texelSize.y)
    };
    
    float4 mask = tex2D(tileSampler, coords);
    if(mask.a > 0.0)
        return float4(0.0, 0.0, 0.0, 0.0);
    float4 currentColor = tex2D(spriteSampler, coords);
    if (currentColor.a > 0.0)
    {
        return currentColor;
    }
    float a = 0.0;
    for (int i = 0; i < 5; i++)
    {
        float2 offset = offsets[i];
        float2 offsetCoords = coords + offset;
        float4 spriteColor = tex2D(spriteSampler, offsetCoords);
        a = max(spriteColor.a, a);
    }
    
    a *= tintColor.a;
    return float4(a, a, a, a); 
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}