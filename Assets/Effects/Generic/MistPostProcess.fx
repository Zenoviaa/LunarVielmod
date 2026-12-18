sampler spriteSampler : register(s0);
sampler ditherSampler : register(s1);
sampler noiseSampler : register(s2);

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

float2 ditherTexelSize;
float2 noiseTexelSize;
float2 screenOffset;
float2 spriteSize;
float time;


float SampleNoise(float2 coords)
{
    float2 offsetCoords = (coords * spriteSize * noiseTexelSize) + float2(time * 0.2, 0.0);
    offsetCoords = frac(offsetCoords);
    float noise = tex2D(noiseSampler, offsetCoords);
    return noise;

}
float Dither(float2 screenUV)
{
    //Here we multiple the screen uv by the image size to get it back to 0-1, and then multiple by the texel size of the dither to normalize it
    float2 ditherTextureUV = screenUV * spriteSize * ditherTexelSize;
    ditherTextureUV += screenOffset;
    float dither = tex2D(ditherSampler, ditherTextureUV).r;
    return dither;
}

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0) : COLOR0
{
    float noise = SampleNoise(coords);
    coords.y += sin(noise * 6.28) * 0.002;
    
    float4 originalColor = tex2D(spriteSampler, coords);
    float4 baseColor = originalColor;
       
    //Dither as close as possible to the color quantization
    float texBrightness = max(baseColor.r, max(baseColor.g, baseColor.b));
    float ditherColor = Dither(coords);
  
    float3 ditheredColor = baseColor.rgb - ditherColor * 0.15;
    baseColor.rgb = ditheredColor;
    baseColor.rgb = saturate(baseColor.rgb);
    
    //The colors bug out if it ever reaches 1, so we need to just make it barely under
    //Smh this is stupid, so the bug was with the texture sampling.
    baseColor.rgb *= 0.99;
  
    float4 colorToMapTo = tex3D(ColorSpectrumTextureSampler, baseColor.rgb);
    baseColor.rgb = colorToMapTo.rgb;
    baseColor *= tintColor;
    baseColor *= originalColor.a;
    return baseColor;
}


technique SpriteDrawing
{
    pass ScreenPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
};