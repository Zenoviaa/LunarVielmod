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
float4 insideColor;
float4 outsideColor;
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

    //We now have the distorted trail color
    //We need to color the trail based on the 0-1 value in the r coordinate
    //Then mask it so it doesn't go outside of that
    
    float4 trailColor = tex2D(trailTex, offsetCoords);
    float4 multiplyColor = lerp(outsideColor, insideColor, trailColor.r * coords.x);
    float4 mixedColor = trailColor * multiplyColor;
  
    //Apply dithering
    float ditherValue = GetBayer8x8(input.Position.xy * 0.5 + float2(time * 16.0, 0.0));
    float3 ditheredColor = mixedColor.rgb - ditherValue * 0.4;
    mixedColor.rgb = ditheredColor;
    mixedColor.rgb = saturate(mixedColor.rgb);
    
    
    float mask = trailColor.r > 0;
    float4 finalColor = mixedColor * mask;
    finalColor.rgb = saturate(finalColor.rgb);
    
    //The colors bug out if it ever reaches 1, so we need to just make it barely under
    //Smh this is stupid, so the bug was with the texture sampling.
    finalColor.rgb *= 0.99;
   // finalColor.r += QuadraticBump(input.TextureCoordinates.y) * 0.4 * finalColor.r;
    finalColor.r *= input.TextureCoordinates.x;

    float bp = pow(QuadraticBump(coords.y), 7.0);
    finalColor.rgb += bp * coords.x * 0.5 * finalColor.r;
    finalColor.rg += bp * coords.x * finalColor.r;
    
    float4 colorToMapTo = tex3D(ColorSpectrumTextureSampler, finalColor.rgb);
    finalColor.rgb = colorToMapTo.rgb;
    finalColor.r += pow(QuadraticBump(coords.y), 3.0) * coords.x;
    
    finalColor *= input.Color;

    //now we need to posterize and dither the effect
    
    return finalColor;
    

    
    


}

technique Technique1
{
    pass Pass0
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}