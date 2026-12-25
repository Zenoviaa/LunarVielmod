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

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0) : COLOR0
{
    //Screen color
    float4 color = tex2D(spriteSampler, coords);
    color *= tintColor;
    float4 colorToMapTo = tex3D(ColorSpectrumTextureSampler, color.rgb);
    color.rgb = colorToMapTo.rgb;
    return color;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}