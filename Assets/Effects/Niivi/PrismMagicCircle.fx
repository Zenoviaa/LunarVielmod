#include "../Helpers/Math.fxh"
sampler spriteSampler : register(s0);
float time;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0) : COLOR0
{
    float2 rotatedCoords = coords;
    rotatedCoords = RotateAround(rotatedCoords, float2(0.5, 0.5), -time * 4.0);
    float4 spriteColor = tex2D(spriteSampler, rotatedCoords);
    
    float2 dirToPixel = (coords - float2(0.5, 0.5));
    float offset = atan2(dirToPixel.y, dirToPixel.x);
    spriteColor.rgb = ApplyHue(spriteColor.rgb, -time * 9.0 + tintColor.r * 36.0 + offset);
    spriteColor *= spriteColor.a;
    spriteColor = floor(spriteColor * 8.0) / 8.0;
    
    spriteColor *= 2.0;
    //spriteColor *= QuadraticBump(coords.)
    //spriteColor *= pow(1.0 - coords.x, 3.0);
    return spriteColor * tintColor.a;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}