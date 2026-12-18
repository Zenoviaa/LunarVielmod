using Stellamod.Core.ZTileSystem;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class SmallLushBush : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.SmallLushBush.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 4;
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}
