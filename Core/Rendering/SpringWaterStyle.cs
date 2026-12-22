using Stellamod.Core.Palettes;
using Terraria;

namespace Stellamod.Core.Rendering;

public class SpringWaterStyle : PixelWaterStyle
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
    }
    public override void ModifyPixelWater(ref PixelWater pixelWater)
    {
        base.ModifyPixelWater(ref pixelWater);
        pixelWater.StartGradientColor = Color.LightGreen;
        pixelWater.EndGradientColor = Color.DarkGreen;
        pixelWater.BackgroundColor = Color.SeaGreen;
        pixelWater.CausticsColor = Color.White;
        pixelWater.NoiseTexture = AssetReferences.Assets.NoiseTextures.WaterCaustics.Asset;
        pixelWater.CausticsTexture = AssetReferences.Assets.NoiseTextures.WaterCaustics.Asset;
        pixelWater.TilingMultiplier = Vector2.One;
        pixelWater.Palette = PaletteAssets.FromPaletteFile(PaletteAssets.SPRINGWATER).Value;
        //   pixelWater.vibrant = true;
        //   pixelWater.ignoreSkyColor = true;
        //pixelWater.noLighting = true;
        pixelWater.glossy = true;
        pixelWater.reflectionAlpha = 0.5f;
        pixelWater.maxHeight = 15;
        pixelWater.levels = 17;
    }
    public override bool IsActive(Player player)
    {
        return player.ZoneNormalUnderground;
    }
}
