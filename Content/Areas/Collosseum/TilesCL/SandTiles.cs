using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Collosseum.TilesCL;

internal class SandTiles : ModSystem
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        TileID.Sets.SandBiome[TileID.Sandstone] = 1;
        TileID.Sets.isDesertBiomeSand[TileID.Sandstone] = true;

    }
}
