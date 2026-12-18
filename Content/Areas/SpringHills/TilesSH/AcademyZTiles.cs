using Stellamod.Core.ZTileSystem;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class AcademyFlagPost : AbstractFlagPostZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.AcademyFlagPost.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}
