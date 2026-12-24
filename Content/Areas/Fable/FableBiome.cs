using Stellamod.Core.Particles;
using Stellamod.Content.Areas.Ishtar;
using Stellamod.Content.Biomes;
using Stellamod.Core.Biomes;
using Stellamod.Core.LunarLightingSystem;
using Terraria;
using Terraria.Graphics.Capture;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;
using Stellamod.WorldG;

namespace Stellamod.Content.Areas.Fable;
public class FableBiome : BaseUrdveilBiome,
    ISunColor
{
    public static Color[] FableSunColors
    {
        get
        {
            field = new Color[]
            {
                  Color.SkyBlue,

                    new Color(255, 173, 63),
                       new Color(255, 173, 63),
                                new Color(255, 173, 63),
                                         new Color(255, 173, 63),
                                            new Color(255, 173, 63),



                    Color.White,
                   Color.White,
                        Color.White,
                             Color.White,
                    Color.White,
                    Color.White,
                   Color.White,
                        Color.White,
                    Color.White,
                    Color.White,

                    new Color(255, 173, 63),
                    new Color(255, 173, 63),
                    new Color(255, 173, 63),
                    new Color(255, 173, 63),
                    new Color(255, 173, 63),
                    Color.SkyBlue
            };
            return field;
        }
    }
    // Select all the scenery
    public override ModWaterStyle WaterStyle => ModContent.GetInstance<IshtarWaterStyle>(); // Sets a water style for when inside this biome
    public override ModSurfaceBackgroundStyle SurfaceBackgroundStyle => ModContent.GetInstance<NoBackgroundStyle>(); //ModContent.Find<ModSurfaceBackgroundStyle>("Stellamod/FabledBackgroundStyle");
    public override CaptureBiome.TileColorStyle TileColorStyle => CaptureBiome.TileColorStyle.Normal;

    public override int Music
    {
        get
        {
            //Put your if statement here


            //Normal music
            if (Main.dayTime)
            {
                return AssetReferences.Assets.Music.GetSpookyYaWitch.Slot;
                //return MusicLoader.GetMusicSlot(Mod, "Assets/Music/GetSpookyYaWitch");
            }
            else
            {
                return AssetReferences.Assets.Music.LightedFable.Slot;
              //  return MusicLoader.GetMusicSlot(Mod, "Assets/Music/LightedFable");
            }
        }
    }

    public override SceneEffectPriority Priority => SceneEffectPriority.BossLow;

    // Populate the Bestiary Filter
    public override string BestiaryIcon => base.BestiaryIcon;
    public override string BackgroundPath => base.BackgroundPath;
    public override Color? BackgroundColor => base.BackgroundColor;
    public override bool IsBiomeActive(Player player)
    {
        return SavedGenerationParameters.FableTileRectangle.Contains(player.position.ToTileCoordinates());
    }

    public override void SpecialVisuals(Player player, bool isActive)
    {
        string name = "LunarVeil:FableSky";
        if (!SkyManager.Instance[name].IsActive() && isActive)
            SkyManager.Instance.Activate(name, player.Center);
        if (SkyManager.Instance[name].IsActive() && !isActive)
            SkyManager.Instance.Deactivate(name);
    }

    public override void OnEnter(Player player)
    {
        base.OnEnter(player);
        player.ZoneWitchesFable = true;
        if (Main.netMode == NetmodeID.Server)
            return;
        LunarLightingRenderer.AddSunColor(this);
    }
    public override void OnLeave(Player player)
    {
        base.OnLeave(player);
        player.ZoneWitchesFable = false;
        if (Main.netMode == NetmodeID.Server)
            return;
        LunarLightingRenderer.RemoveSunColor(this);
    }

    public void ModifySunColor(ref SkySettings skySettings, float sunInterpolant)
    {
        var endColor = new Color(97, 93, 110);
        var endTintSunColor = new Color(135, 206, 235);
        FableSunColors[0] = endColor;

        if (!Main.dayTime)
            skySettings.TargetTintSunColor = FableSunColors[0];
        else
            skySettings.TargetTintSunColor = DrawUtilities.InterpolateColorArray(sunInterpolant, FableSunColors);

        var endDayColorNightColor = DrawUtilities.InterpolateColorArray(0.96f, FableSunColors);


        if (!Main.dayTime)
        {
            skySettings.TargetColorOfTheSkies = endColor;
            skySettings.TargetTintSunColor = endTintSunColor;
        }
        else
        {

            skySettings.TargetColorOfTheSkies = Color.Lerp(skySettings.TargetColorOfTheSkies,
                Color.Lerp(endTintSunColor, skySettings.TargetTintSunColor, EasingFunction.InOutSine(sunInterpolant / 0.4f)), 0.25f);
        }

    }
}
