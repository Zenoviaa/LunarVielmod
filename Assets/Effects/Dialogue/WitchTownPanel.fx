sampler spriteSampler : register(s0);
float time;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0) : COLOR0
{
    float2 myCoords = coords;
    myCoords *= 0.6;
    float4 spriteColor = tex2D(spriteSampler, frac(myCoords + float2(-time, time))) * tintColor;
    return spriteColor;
  
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}