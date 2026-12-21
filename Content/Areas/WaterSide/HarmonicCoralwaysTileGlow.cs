
using Stellamod.Content.Biomes;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.WaterSide;

public class HarmonicCoralwaysTileGlow : GlobalTile
{
    public override void ModifyLight(int i, int j, int type, ref float r, ref float g, ref float b)
    {
        base.ModifyLight(i, j, type, ref r, ref g, ref b);
        if (!Main.LocalPlayer.ZoneHarmonicCoralways && !Main.LocalPlayer.ZoneNormalUnderground)
            return;
        
        if (Main.LocalPlayer.ZoneDeepBelowCoralways)
            return;
        Tile tile = Main.tile[i, j];
        if(Main.LocalPlayer.ZoneNormalUnderground && tile.LiquidAmount > 0)
        {
            r = 0.5f;
            g = 0.51f;
            b = 0.8f;
            return;
        }
        if(WorldGen.TileIsExposedToAir(i, j))
        {
            r = 0.5f;
            g = 0.51f;
            b = 0.8f;
        }
    }
}
