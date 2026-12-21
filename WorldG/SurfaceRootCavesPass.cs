using Stellamod.WorldG.Caves;
using Terraria;
using Terraria.IO;
using Terraria.WorldBuilding;

namespace Stellamod.WorldG;

public class SurfaceRootCavesPass : GenPass
{
    public SurfaceRootCavesPass() : base("SurfaceRoots", 449.3721923828125)
    {

    }

    protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
    {
        progress.Message = "Deep Root Galactic.";

        //Carve out the organic caves!
        var top = (int)GenVars.worldSurfaceLow + 50;
        var bottom = (int)GenVars.rockLayerHigh;

        int worldsEndEdge = 3300;
        int maxX = (int)(Main.maxTilesX * 0.7f);
        var operationRect = new Rectangle(worldsEndEdge, top, maxX - worldsEndEdge, bottom - top);
        OrganicCaveRegion region = new(1.5f);
        region.Generate(new(operationRect, CaveType.Organic));
        progress.Set(0.1f);
    }
}
