sampler spriteSampler : register(s0);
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
float time;
float4 leftColor;
float4 rightColor;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0) : COLOR0
{
    //Screen color
    float4 color = tex2D(spriteSampler, coords);
    float4 gradientizedColor = lerp(leftColor, rightColor, coords.x);
    color *= gradientizedColor;
    color *= tintColor;
   // color = floor(color * 5.0) / 5.0;
    color *= 1.76;
    /*
    float4 colorToMapTo = tex3D(ColorSpectrumTextureSampler, color.rgb);
    color.rgb = colorToMapTo.rgb;*/
    return color;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}