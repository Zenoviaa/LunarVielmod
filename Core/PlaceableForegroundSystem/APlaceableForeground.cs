using ReLogic.Content;
using Terraria.ModLoader;

namespace Stellamod.Core.PlaceableForegroundSystem;

public record struct PlaceableForegroundDrawData(Asset<Texture2D> TextureAsset);
public abstract class APlaceableForeground : ModType
{
    public int Type { get; set; }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
    }
    public sealed override void SetupContent()
    {
        base.SetupContent();
        SetStaticDefaults();
    }
    protected sealed override void Register()
    {
        ModTypeLookup<APlaceableForeground>.Register(this);
    }

    public abstract PlaceableForegroundDrawData GetDrawData();
}

public readonly record struct PlaceableForegroundData(Point Start, int Type);
