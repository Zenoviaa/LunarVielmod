sampler spriteSampler : register(s0);
float time;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0) : COLOR0
{
    //Screen color
    float2 offsetCoords = coords;
    offsetCoords.y += sin(time * 4.0 + coords.x * 2.0) * 0.04f;
    float4 color = tex2D(spriteSampler, offsetCoords);
    color *= tintColor;
    return color;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}