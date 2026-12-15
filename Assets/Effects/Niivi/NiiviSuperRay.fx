#include "../Helpers/Math.fxh"
matrix transformMatrix;

sampler spriteSampler : register(s0);
sampler noiseSampler : register(s1);
float time;

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
    float3 TextureCoordinates : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float3 TextureCoordinates : TEXCOORD0;
};

VertexShaderOutput VertexShaderFunction(in VertexShaderInput input)
{
    VertexShaderOutput output;
    output.Position = mul(input.Position, transformMatrix);
    output.Color = input.Color;
    output.TextureCoordinates = input.TextureCoordinates;
    return output;
}


float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TextureCoordinates.xy;
    coords.y += sin(time * 8.0 + coords.x * 8.0) * 0.02;
    float2 offsetCoords = coords;
    offsetCoords.x += -time * 1.4;
    float4 spriteColor = tex2D(spriteSampler, offsetCoords);
    float4 originalColor = spriteColor;
    offsetCoords.x += -time * 0.5 + 0.5;
    offsetCoords.y += 0.1;
    float4 yColor = tex2D(spriteSampler, offsetCoords);
    yColor.rgb = ApplyHue(yColor.rgb, -time * 16.0 + coords.x * 6.0 + coords.y * 26.0);
    
    spriteColor.rgb = ApplyHue(spriteColor.rgb, -time * 24.0 + coords.x * 6.0);
    spriteColor *= 0.7;
    spriteColor += yColor * 0.5;
    spriteColor *= input.Color;
    
    float s = sin(-time * 40.0 + coords.x * 16.0) * 0.5 + 0.5;
    s *= 0.5;
    //s += QuadraticBump(coords.y) * 0.2;
    spriteColor += s * spriteColor.a;
    
    float x = (1.0 - coords.x) * spriteColor.a;
    x *= 0.3;
    spriteColor += x;
    spriteColor = floor(spriteColor * 4.0) / 4.0;
    //spriteColor *= originalColor.a;
    return spriteColor;
}

technique Technique1
{
    pass PrimitivesPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}