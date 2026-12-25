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
float2 screenSize;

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


float2 SampleNoise(float2 coords, float2 position)
{
    float dt = distortionStrength;
    float2 screenCoords = position / screenSize;
    screenCoords *= 12.0;
    screenCoords += float2(time, 0.0);
    
    float4 noiseColor = tex2D(noiseTex, screenCoords);
    float2 offsetCoords = float2(0.0, 0.0);
    offsetCoords.y += sin(noiseColor.r * 6.28) * dt;
    return offsetCoords;
}

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    //Ok, now it's time to actually make the visual
    float2 coords = input.TextureCoordinates.xy;
    float2 offsetCoords = SampleNoise(coords, input.Position.xy);

    //We now have the distorted trail color
    //We need to color the trail based on the 0-1 value in the r coordinate
    //Then mask it so it doesn't go outside of that
    
    float4 trailColor = tex2D(trailTex, coords + offsetCoords + float2(time , 0.0));
    float hueOscRange = 5.0;
    trailColor.rgb = ApplyHue(trailColor.rgb, sin(coords.x + time) * hueOscRange);
    trailColor *= input.Color;
    
    float ditherValue = GetBayer8x8(input.Position.xy * 0.5 + float2(time * 16.0, 0.0));
    float3 ditheredColor = trailColor.rgb - ditherValue * 0.4;
    trailColor.rgb = ditheredColor;
    trailColor = floor(trailColor * 16.0) / 16.0;
    return trailColor * 3.0;
}

technique Technique1
{
    pass CreatePixelPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}