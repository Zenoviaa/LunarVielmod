using Stellamod.Content.Areas.WaterSide;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills;

public class SpringCaveWatersStyleLoader : ModSystem 
{
    public override void Load()
    {
        base.Load();
        On_Main.CalculateWaterStyle += SelectBetterWaterStyle;
    }

    private int SelectBetterWaterStyle(On_Main.orig_CalculateWaterStyle orig, bool ignoreFountains)
    {
        if (Main.LocalPlayer.ZoneNormalUnderground)
        {
            return ModContent.GetInstance<HarmonicWaterStyle>().Slot;
        }
        return orig(ignoreFountains);
    }
}
