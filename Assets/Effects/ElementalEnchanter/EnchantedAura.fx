#include "../Helpers/Math.fxh"
sampler spriteSampler : register(s0);
float time;
float4 topColor;
float4 bColor;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0, float2 position : SV_Position) : COLOR0
{
    //Screen color

    coords = floor(coords * 32.0) / 32.0;
    float2 offsetCoords = coords + float2(0.0, time);
    offsetCoords.x += sin(offsetCoords.y * 4.0) * 0.2;
    offsetCoords = frac(offsetCoords);
    float4 color = tex2D(spriteSampler, offsetCoords);
    float4 gradientizedColor = lerp(topColor, bColor, coords.y);
    float a = coords.y;
    float b = a < color.a;
    color *= gradientizedColor;
    color *= tintColor;
    color *= QuadraticBump(coords.x) * QuadraticBump(coords.y);
    
    color += coords.y * color.a;
    color *= b;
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