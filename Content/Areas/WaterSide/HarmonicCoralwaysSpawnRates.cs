using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.WaterSide;

public class HarmonicCoralwaysSpawnRates : GlobalNPC
{
    public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
    {
        base.EditSpawnRate(player, ref spawnRate, ref maxSpawns);
        if (player.InModBiome<HarmonicCoralwaysBiome>())
        {
            spawnRate = (int)(spawnRate * 0.06f);
            maxSpawns *= (int)(maxSpawns * 2f);
        }
    }
}
