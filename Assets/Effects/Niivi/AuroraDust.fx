#include "../Helpers/Math.fxh"
sampler spriteSampler : register(s0);
float time;
float2 screenSize;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0, float2 screenPosition : SV_Position) : COLOR0
{
    //Base color red
    //coords = floor(coords * 64.0) / 64.0;
    float4 spriteColor = float4(1.0, 0.0, 0.0, 1.0);
    float dist = distance(coords, float2(0.5, 0.5));
    float a = lerp(1.0, 0.0, saturate(dist / 0.5));
    spriteColor *= a;
  
    
    //Take the normal screen coordinate and offset the hues based on that
    //This will create coloration based on screen position and move around as you move, which should look very cool
    float2 normalScreenCoordinate = screenPosition / screenSize;
    float2 dirToPixel = (normalScreenCoordinate - float2(0.5, 0.5));
    float offset = atan2(dirToPixel.y, dirToPixel.x);
       
    spriteColor.rgb = ApplyHue(spriteColor.rgb, -time * 2.0 + normalScreenCoordinate.x * 8.0);
//    spriteColor = floor(spriteColor * 8.0) / 8.0;
    spriteColor += pow(a, 3.0);
    spriteColor *= 2.0;
    return spriteColor * tintColor.a;
}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}