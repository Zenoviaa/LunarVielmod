#include "../Helpers/Math.fxh"
matrix transformMatrix;
sampler2D trailTex = sampler_state
{

};
float time;
float distortionStrength;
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
    //We have to multiply the position by the matrix so it appears in the correct spot
    VertexShaderOutput output;
    output.Position = mul(input.Position, transformMatrix);
    output.Color = input.Color;
    output.TextureCoordinates = input.TextureCoordinates;
    return output;
}




float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{

    //Ok, now it's time to actually make the visual
    float2 coords = input.TextureCoordinates.xy;
    float4 trailColor = float4(1.0, 1.0, 1.0, 1.0);
    float4 bottomColor = float4(0.1, 0.6, 0.3, 1.0);
    float4 backColor = float4(0.1, 0.4, 1.0, 1.0);
    float d = abs(coords.y - 0.5) / 0.5;
    float d2 = smoothstep(1.0, 0.0, d / 0.9);
    d = pow(d, 0.4);
    float4 glowColor = lerp(trailColor, bottomColor,  d);

    float4 finalColor = glowColor * input.Color;
    finalColor *= lerp(backColor, trailColor, coords.x);

    finalColor = floor(finalColor * 4.0) / 4.0;
    finalColor *= d2;
    finalColor *= 1.9;
    return finalColor;
}

technique Technique1
{
    pass PixelPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}