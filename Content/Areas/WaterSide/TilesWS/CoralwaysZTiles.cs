using Stellamod.Core.ZTileSystem;

namespace Stellamod.Content.Areas.WaterSide.TilesWS;

public class RedCoralMedium : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Tiles.RedCoralMedium.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}

public class BlueCoralLarge : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Tiles.BlueCoralLarge.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}

public class PinkCoralLarge : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Tiles.PinkCoralLarge.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}