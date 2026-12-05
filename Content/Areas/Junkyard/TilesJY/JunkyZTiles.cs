using Stellamod.Common.ZTileSystem;
using Terraria.ID;

namespace Stellamod.Content.Areas.Junkyard.TilesJY;

public class JunkyRefrigerator : ZTile
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
      
    }
}
public class JunkyBall : ZTile
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 5;
        drawOrigin = TileDrawOrigin.Center;

    }
}