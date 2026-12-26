sampler spriteSampler : register(s0);
sampler2D noiseTex = sampler_state
{

};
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
float distortionStrength;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0, float2 pos : SV_Position) : COLOR0
{
    //Screen color
    float2 cloudCoords = pos / float2(1920.0, 1080.0);
    cloudCoords *= 12.0;
    cloudCoords = frac(cloudCoords);
    float4 cloudColor = tex2D(noiseTex, cloudCoords);
    float4 color = tex2D(spriteSampler, coords);
    color *= tintColor;
    color *= cloudColor;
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