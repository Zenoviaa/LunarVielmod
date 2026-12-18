using Stellamod.Core.ZTileSystem;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class RoundBrokenCarriage : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.RoundBrokenCarriage.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}
