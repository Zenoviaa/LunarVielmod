using Stellamod.Core.ZTileSystem;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class BigLushBush : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.BigLushBush.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 3;
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}
