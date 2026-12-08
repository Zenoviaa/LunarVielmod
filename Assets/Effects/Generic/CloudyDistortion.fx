sampler spriteSampler : register(s0);
texture cloudNoiseTex;
sampler2D cloudNoiseSampler = sampler_state
{
    texture = <cloudNoiseTex>;
    magfilter = POINT;
    minfilter = POINT;
    mipfilter = POINT;
    AddressU = wrap;
    AddressV = wrap;
};


texture cloudNormalTex;
sampler2D cloudNormalSampler = sampler_state
{
    texture = <cloudNormalTex>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = clamp;
    AddressV = clamp;
};
float time;
float2 texelSize;
float3 lightDir;
float2 sunScreenPosition;
float2 screenSize;
float sunStrength;

float4 PixelShaderFunction(float2 coords : TEXCOORD0, float4 tintColor : COLOR0, float2 screenPosition : SV_Position) : COLOR0
{
  
    float dist = distance(sunScreenPosition, screenPosition);
    float strength = 1.0 - saturate(dist / 800.0);
    strength *= 3.0;
    float glowStrength = 1.0 - saturate(dist / 256.0);

    float2 offsetCoords = coords + float2(-time, time);
    float4 noiseColor = tex2D(cloudNoiseSampler, offsetCoords * 4.0);
    coords += float2(-1.0, -1.0) * texelSize * noiseColor.r * 19.0;
    coords = saturate(coords);
    float4 spriteColor = tex2D(spriteSampler, coords);
    
    float3 normal = tex2Dlod(cloudNormalSampler, float4(coords.x, coords.y, 0.0, 0.1)).rgb;
    normal = normalize(normal * 2.0 - 1.0);
    
    float diff = max(dot(normal, lightDir), 0.0);
    float4 finalColor = spriteColor * tintColor;
    float4 lightColor = diff * finalColor.a * strength * 0.6 * sunStrength;
    lightColor.gb *= 0.85;
    finalColor += lightColor ;
    
    float4 ambColor = glowStrength * finalColor.a * sunStrength;
    ambColor.gb *= 0.85;
    ambColor *= 0.5;
    finalColor += ambColor;
    return finalColor;

}

technique Technique1
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}