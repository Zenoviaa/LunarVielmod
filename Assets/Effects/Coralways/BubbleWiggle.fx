sampler spriteSampler : register(s0);
sampler noiseSampler : register(s1);
float time;
float2 spriteSize;
float2 noiseTexelSize;


float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0) : COLOR0
{
    float2 noiseCoords = coords * spriteSize * noiseTexelSize;
    noiseCoords += float2(0.0, time * 0.13);
    noiseCoords = frac(noiseCoords);
    float4 noiseColor = tex2D(noiseSampler, noiseCoords);
    float2 distortionOffset = float2(sin(noiseColor.r) * 0.2, 0.0);
    float4 spriteColor = tex2D(spriteSampler, coords + distortionOffset);
    spriteColor *= tintColor;
    
    float glowOsc = sin(time * 2.0 + coords.y * 2.0) * 0.5 + 1.2;
    spriteColor *= glowOsc * spriteColor.a;
    return spriteColor * tintColor * 2.0;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}