sampler spriteSampler : register(s0);
float4 skyColor;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0) : COLOR0
{
    float4 spriteColor = tex2D(spriteSampler, coords);
    

    float tintStrength = tintColor.r;
    float multiplyStrength = tintColor.g;
    float alpha = tintColor.a;
    
    float4 mutlipliedColor = tex2D(spriteSampler, coords) * skyColor * alpha;
    spriteColor = lerp(spriteColor, skyColor, tintStrength) * spriteColor.a;
    spriteColor *= alpha;
    
    float4 finalColor = lerp(spriteColor, mutlipliedColor, multiplyStrength);
    return finalColor;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}