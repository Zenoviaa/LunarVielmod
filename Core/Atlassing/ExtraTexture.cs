using ReLogic.Content;
using Terraria.ModLoader;

namespace Stellamod.Core.Atlassing;

public readonly record struct ExtraTexture(string Texture, int FrameCount)
{
    public Asset<Texture2D> TextureAsset => ModContent.Request<Texture2D>(Texture);
    public string GetAtlasKey(int frameNumber)
    {
        return $"{Texture}_{frameNumber}";
    }
    public static string GetAtlasKey(string texture, int frameNumber)
    {
        return $"{texture}_{frameNumber}";
    }
}
