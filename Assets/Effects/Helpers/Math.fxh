
//Dithering Stuff
//Bayer matrices are just mapping a coordinate to a color offset for the most part I think
//We'll try these out, if it looks bad we'll go back to using the dithering textures we have lol
//https://gist.github.com/brihernandez/8f7dcdef528babfc4995bb6713e7d6bb

float GetBayer2x2(float2 pixelPosition)
{
    const float bayer_matrix_2x2[2][2] =
    {
        { 0.00, 1.00 },
        { 0.25, 0.75 },
    };
    return bayer_matrix_2x2[pixelPosition.x % 2][pixelPosition.y % 2];
}

float GetBayer4x4(float2 pixelPosition)
{
    const float bayer_matrix_4x4[4][4] =
    {
        { 0.0, 0.5, 0.125, 0.625 },
        { 0.75, 0.25, 0.875, 0.375 },
        { 0.1875, 0.6875, 0.0625, 0.5625 },
        { 0.9375, 0.4375, 0.8125, 0.3125 },
    };
    return bayer_matrix_4x4[pixelPosition.x % 4][pixelPosition.y % 4];
}

float GetBayer8x8(float2 pixelPosition)
{
    const float bayer_matrix_8x8[8][8] =
    {
        { 0.000, 0.500, 0.125, 0.625, 0.03125, 0.53125, 0.15625, 0.65625 },
        { 0.750, 0.250, 0.875, 0.375, 0.78125, 0.28125, 0.90625, 0.40625 },
        { 0.1875, 0.6875, 0.0625, 0.5625, 0.21875, 0.71875, 0.09375, 0.59375 },
        { 0.9375, 0.4375, 0.8125, 0.3125, 0.96875, 0.46875, 0.84375, 0.34375 },
        { 0.015625, 0.515625, 0.140625, 0.640625, 0.046875, 0.546875, 0.171875, 0.671875 },
        { 0.765625, 0.265625, 0.890625, 0.390625, 0.796875, 0.296875, 0.921875, 0.421875 },
        { 0.203125, 0.703125, 0.078125, 0.578125, 0.234375, 0.734375, 0.109375, 0.609375 },
        { 0.953125, 0.453125, 0.828125, 0.328125, 0.984375, 0.484375, 0.859375, 0.359375 },
    };
    return bayer_matrix_8x8[pixelPosition.x % 8][pixelPosition.y % 8];
}


//https://gist.github.com/mairod/a75e7b44f68110e1576d77419d608786
float3 ApplyHue(float3 col, float hueAdjust)
{
    const float3 k = float3(0.57735, 0.57735, 0.57735);
    half cosAngle = cos(hueAdjust);
    return col * cosAngle + cross(k, col) * sin(hueAdjust) + k * dot(k, col) * (1.0 - cosAngle);
}
float2 PolarCoordinates(in float2 coords)
{
    #define PI 3.14159
    float2 baseUV = coords;
    baseUV -= 0.5f;
    baseUV *= 2.0;
    
    float angle = atan2(baseUV.y, baseUV.x) / 2.0 * PI;
    float dist = length(float2(baseUV.x, baseUV.y));
    float2 polarUV = float2(angle, dist);
    return polarUV;
}

float2 Rotate(in float2 direction, in float radians)
{
    float2 center = float2(0.0, 0.0);
    float num = cos(radians);
    float num2 = sin(radians);
    float2 v = direction - center;
    float2 result = center;
    result.x += v.x * num - v.y * num2;
    result.y += v.x * num2 + v.y * num;
    return result;
}

float2 RotateAround(in float2 direction, in float2 center, in float radians)
{
    float num = cos(radians);
    float num2 = sin(radians);
    float2 v = direction - center;
    float2 result = center;
    result.x += v.x * num - v.y * num2;
    result.y += v.x * num2 + v.y * num;
    return result;
}

float CircleRatioFromCenter(in float2 coords)
{
    float d = length(coords - float2(0.5, 0.5));
    float s = saturate(d / 0.5);
    return s;
}
float CircleRatioFromCenter(in float2 coords, in float2 center)
{
    float d = length(coords - center);
    float s = saturate(d / 0.5);
    return s;
}

float QuadraticBump(float t)
{
    float factor = 4.0;
    return t * (factor - t * factor);
}