#include "../Helpers/Math.fxh"
sampler spriteSampler : register(s0);
sampler maskSampler = sampler_state
{

};

float2 texelSize;
float2 screenSize;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0, float2 position : SV_Position) : COLOR0
{

    float2 screenPixel = position / screenSize;
    float4 maskColor = tex2D(maskSampler, screenPixel);
    
 //   return maskColor;
    
    float4 godrayColor = tintColor;
  //  godrayColor *= smoothstep(1.0, 0.0, pow(coords.x, 0.2));
   // godrayColor *= QuadraticBump(coords.y);
    godrayColor *= maskColor;
    return godrayColor;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}