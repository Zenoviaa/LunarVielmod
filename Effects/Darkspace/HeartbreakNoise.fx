#include "../Helpers/Math.fxh"
sampler spriteSampler : register(s0);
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


float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 inputColor : COLOR0, float2 position : SV_Position) : COLOR0
{
    //first calculate some coords and oise
    float4 laserColor = tex2D(spriteSampler, coords);
    
    float2 noiseCoords = coords;
    noiseCoords += float2(time * 1.0, 0.0);
    noiseCoords = frac(noiseCoords);
    float4 noiseColor = tex2D(noiseSampler, noiseCoords * 8.0 * float2(1.0, 2.0));
    noiseColor = floor(noiseColor * 4.0) / 4.0;

    float4 myColor = inputColor;
    myColor.rgb = ApplyHue(myColor.rgb, time * 3.0 + coords.x * 4.0 + coords.y * 4.0);
    myColor += sin(coords.y * 512.0 + time * 32.0) * 0.5 + 0.2;
    myColor += sin(coords.x * 512.0 + time * 32.0) * 0.5 + 0.2;
    noiseColor *= myColor;
    noiseColor *= 0.6;
    if (laserColor.a == 0.0)
    {
        float4 left = tex2D(spriteSampler, coords + float2(-texelSize.x, 0.0));
        float4 right = tex2D(spriteSampler, coords + float2(texelSize.x, 0.0));
        float4 up = tex2D(spriteSampler, coords + float2(0.0, -texelSize.y));
        float4 down = tex2D(spriteSampler, coords + float2(0.0, texelSize.y));
        
        float a = max(left, max(right, max(up, down)));
        if (a > 0.0)
        {
            return outlineColor * inputColor.a;
        }
    }
    
    float4 baseColor = laserColor * noiseColor;
    

    
    return baseColor * inputColor.a;

}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}