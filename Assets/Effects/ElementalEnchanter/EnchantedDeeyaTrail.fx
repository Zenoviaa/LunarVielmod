#include "../Helpers/Math.fxh"
matrix transformMatrix;
sampler2D trailTex = sampler_state
{

};

sampler2D noiseTex = sampler_state
{

};

float time;
float distortionStrength;
float4 leftColor;
float4 rightColor;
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


float2 SampleNoise(float2 coords)
{
    float dt = lerp(0.0, distortionStrength, coords.x);
    coords += float2(time, 0.0);
    
    float4 noiseColor = tex2D(noiseTex, coords);
    float2 offsetCoords = coords;
    offsetCoords.y += sin(noiseColor.r * 6.28) * dt;
    return offsetCoords;
}

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    
    
    //Ok, now it's time to actually make the visual
    float2 coords = input.TextureCoordinates.xy;
    float2 offsetCoords = SampleNoise(coords);
    float4 trailColor = tex2D(trailTex, offsetCoords);
    float4 multipleColor = lerp(leftColor, rightColor, coords.x);
    float4 gradientizedColor = trailColor * multipleColor;
    return gradientizedColor * input.Color * 2.0;
}

technique Technique1
{
    pass PixelPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}