
using Stellamod.Content.Biomes;
using Stellamod.Core.Backgrounds;
using Stellamod.Core.LunarLightingSystem;
using Stellamod.WorldG;
using Terraria;
using Terraria.Graphics.Capture;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.WaterSide;
public class HarmonicCoralwaysBiome : ModBiome,
    IBackLightModifier
{
    public override CaptureBiome.TileColorStyle TileColorStyle => CaptureBiome.TileColorStyle.Normal;

    // Select Music
    public override SceneEffectPriority Priority => SceneEffectPriority.Environment;

    public override int Music
    {
        get
        {
            Player localPlayer = Main.LocalPlayer;
            if (IsDeepBelow)
            {
                return AssetReferences.Assets.Music.SongsDeepBelow.Slot;
            } 
            else
            {
                return AssetReferences.Assets.Music.HarmonicCoralways.Slot;
            }
        }
    }


    public override string BestiaryIcon => base.BestiaryIcon;
    public override string BackgroundPath => base.BackgroundPath;
    public override Color? BackgroundColor => base.BackgroundColor;
    public override ModWaterStyle WaterStyle => ModContent.GetInstance<HarmonicWaterStyle>();
    public bool IsDeepBelow
    {
        get
        {
            return Main.LocalPlayer.GetModPlayer<BiomePlayer>().ZoneDeepBelowCoralways;
        }
    }
    public override bool IsBiomeActive(Player player)
    {
        StellaWorld stellaWorld = ModContent.GetInstance<StellaWorld>();
        int heightOffset = 100;
        Rectangle biomeRect = new Rectangle(stellaWorld.CoralwaysLocation.X, stellaWorld.CoralwaysLocation.Y + heightOffset, 1000, 1800 - heightOffset);
        if (biomeRect.X == 0)
            return false;
        return biomeRect.Contains(player.Center.ToTileCoordinates());
    }

    public void ModifyBackLight(ref Color backLightColor)
    {
        if (IsDeepBelow)
        {
            if(ModContent.GetInstance<LunarLightingRenderer>().leviathanDarken)
                backLightColor = Color.Lerp(backLightColor, Color.Black, 0.6f);
            ModContent.GetInstance<CustomBGManager>().darkenBGColor = Color.Lerp(Color.White, Color.Black, 0.25f);
            return;
        }
        backLightColor = Color.Lerp(backLightColor, Color.White, 0.9f);
    }

    public override void OnEnter(Player player)
    {
        base.OnEnter(player);
        player.GetModPlayer<BiomePlayer>().ZoneHarmonicCoralways = true;
        if (Main.netMode == NetmodeID.Server)
            return;

        ModContent.GetInstance<LunarLightingRenderer>().AddBackLight(this);
    }
    public override void OnLeave(Player player)
    {
        base.OnLeave(player);
        player.GetModPlayer<BiomePlayer>().ZoneHarmonicCoralways = false;
        if (Main.netMode == NetmodeID.Server)
            return;

        ModContent.GetInstance<LunarLightingRenderer>().RemoveBackLight(this);
    }
}
