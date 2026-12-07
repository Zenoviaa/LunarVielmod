using Microsoft.Xna.Framework;
using Stellamod.Content.Biomes;
using System.Diagnostics;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.Skies;

public class SkyPlayer : ModPlayer
{
    bool ShouldSkyBeActive()
    {


        if (Player.ZoneUnderworldHeight || Player.ZoneCinder)
            return true;
        if (Player.GetModPlayer<BiomePlayer>().ZoneAegislavSurface)
            return true;
        return false;
    }
    public override void PostUpdateMiscEffects()
    {
        base.PostUpdateMiscEffects();
        if (Main.netMode == NetmodeID.Server)
            return;

        if (!SkyManager.Instance["CrystalMoon:CloudySky"].IsActive()
            && ShouldSkyBeActive())
        {
            Vector2 targetCenter = Player.Center;
            SkyManager.Instance.Activate("CrystalMoon:CloudySky", targetCenter);
        }
        else if (SkyManager.Instance["CrystalMoon:CloudySky"].IsActive() && !ShouldSkyBeActive())
        {
            SkyManager.Instance.Deactivate("CrystalMoon:CloudySky");
        }
    }
}
