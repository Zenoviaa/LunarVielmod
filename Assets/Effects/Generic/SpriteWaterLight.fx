sampler spriteSampler : register(s0);
struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
    float3 TextureCoordinates : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float3 TextureCoordinates : TEXCOORD0;
};

struct HeightPixelShaderOutput
{
    float4 Height : SV_Target0;
    float4 Light : SV_Target1;
};

HeightPixelShaderOutput PixelShaderFunction(VertexShaderOutput input) : SV_Target
{
    //Lighting pos should already be converted to screen space by the cpu
    //So we can just do this
    float2 coords = input.TextureCoordinates;
    float4 color = tex2D(spriteSampler, coords);
    HeightPixelShaderOutput o;
    o.Height = color * input.Color;
    o.Light = o.Height;
    return o;
}


technique SpriteDrawing
{
    pass PixelPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
};