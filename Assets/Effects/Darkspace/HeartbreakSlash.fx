#include "../Helpers/Math.fxh"
matrix transformMatrix;

texture spriteTexture;
sampler2D spriteSampler = sampler_state
{
    texture = <spriteTexture>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = wrap;
    AddressV = clamp;
};

texture noiseTexture;
sampler2D noiseSampler = sampler_state
{
    texture = <noiseTexture>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = wrap;
    AddressV = wrap;
};

float time;
float2 texelSize;
float4 outlineColor;
Texture3D ColorSpectrumTexture;
sampler3D ColorSpectrumTextureSampler = sampler_state
{
    Texture = <ColorSpectrumTexture>;
    magfilter = POINT;
    minfilter = POINT;
    mipfilter = POINT;
    AddressU = clamp;
    AddressV = clamp;
};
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

    //first calculate some coords and oise
    float2 originalCoords = input.TextureCoordinates.xy;
    float2 coords = input.TextureCoordinates.xy;
    coords = floor(coords * 8.0) / 8.0;
    coords += float2(time, 0.0);
    float4 laserColor = tex2D(spriteSampler, coords);
    
    float2 noiseCoords = input.TextureCoordinates.xy;
    noiseCoords += float2(time * 2.0, 0.0);
    float4 noiseColor = tex2D(noiseSampler, noiseCoords);

    noiseColor = floor(noiseColor * 6.0) / 6.0;
    noiseColor = 1.0 - noiseColor;
    noiseColor.a = 1.0;
    
    noiseColor *= input.Color;
    noiseColor.rgb = ApplyHue(noiseColor.rgb, sin(time * 4.0 + originalCoords.x * 16.0) * 0.5);
    noiseColor *= 2.3;
    
    float4 finalColor = laserColor * noiseColor;
    finalColor += QuadraticBump(coords.y / 0.5) * 0.5;
    finalColor += QuadraticBump((1.0 - coords.y) / 0.5) * 0.5;
   // finalColor *= (1.0 - originalCoords.x);

    float4 lines = float4(0.0, 0.0, 0.0, 0.0);
    lines += sin(originalCoords.y * 64.0 + 32.0) * 0.5 + 0.5;
    lines += sin(originalCoords.x * 64.0) * 0.5 + 0.5;
    lines *= 0.05;
    
    float4 finalFinalColor = finalColor - lines;
    finalFinalColor.r += QuadraticBump(originalCoords.y) * 0.15;
    finalFinalColor *= QuadraticBump(originalCoords.y);

    return finalFinalColor;

}

technique Technique1
{
    pass PrimitivesPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}