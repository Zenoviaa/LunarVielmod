#include "../Helpers/Math.fxh"
sampler spriteSampler : register(s0);
sampler maskSampler = sampler_state
{

};

float2 texelSize;
float2 screenSize;
float2 castTexel;


float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0, float2 position : SV_Position) : COLOR0
{
    float2 screenPixel = position / screenSize;
    float4 maskColor = tex2D(maskSampler, screenPixel);
    float4 lightColor = tintColor;
    float steps = 0;
    float stepSize = 1 / 16.0;
    for (float i = 0.0; i < 16.0; i++)
    {
        float2 nextPixel = screenPixel + castTexel * i;
        float4 offsetMaskColor = tex2D(maskSampler, nextPixel);
        lightColor -= stepSize;
        if (offsetMaskColor.a > 0.1)
        {
            steps = i;
            break;
        }
    }
   
    

    return lightColor;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}