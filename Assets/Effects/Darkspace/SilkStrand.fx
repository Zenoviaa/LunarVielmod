#include "../Helpers/Math.fxh"
sampler spriteSampler : register(s0);
sampler noiseSampler : register(s1);
float3 bloomColor;
float time;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 inputColor : COLOR0, float2 position : SV_Position) : COLOR0
{
    float2 offsetCoords = coords;
    offsetCoords.x *= 0.7;
    offsetCoords.x += time * 0.1;

    float oscOffset = position.x / 1920.0 * 26.0;
    offsetCoords.y += sin(coords.x * 2.0 + time * 1.5) * 0.02;
    float4 color = tex2D(spriteSampler, offsetCoords) * inputColor;
    float y = abs(coords.y - 0.5) / 0.5;
    float x = abs(coords.x - 0.5) / 0.5;
    color.rgb *= 1.0 - y;
    color *= 0.7;
    float3 bColor = bloomColor;
    bColor = ApplyHue(bColor, sin(time) * 0.5);

    color.rgb *= bColor;
    
   
//    color.rgb *= 2.0;
    
    float4 detailColor = tex2D(spriteSampler, frac(offsetCoords + float2(-time * 0.4, -0.03)));

    color += detailColor * 0.5 * inputColor;
    color = floor(color * 6.0) / 6.0;
    
    float tx = coords.x;
    float t = time * -3.0;
    t += oscOffset;
  //  t += position.x / 512.0 * 12.0;
    float osc = sin(tx + t) * 0.5 + 0.92;
    float osc2 = sin(tx * 6.0 + t) * 0.2 + 1.0;
    color *= osc * osc2;
    color *= QuadraticBump(coords.x / 16.0);
    float tint = QuadraticBump(offsetCoords.y) * 0.28;
    float4 tintColor = float4(0.4, 0.1, 0.8, 1.0) * tint;
    color += tintColor * QuadraticBump(coords.x / 16.0);
    //   color *= QuadraticBump(position.y - 0.5);
//    color.rgb *= lerp(1.0, 0.0, x);
   
    return color;
}

technique Technique1
{
    pass BlackPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}