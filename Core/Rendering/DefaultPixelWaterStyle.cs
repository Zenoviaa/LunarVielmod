using Terraria;

namespace Stellamod.Core.Rendering;

/// <summary>
/// Default pixel water that looks like the ocean
/// </summary>
public class DefaultPixelWaterStyle : PixelWaterStyle
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        //Set a priority to negative one so it goes dead last
        priority = -1;
    }
}
public class SpringWaterStyle : PixelWaterStyle
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
    }
    public override void ModifyPixelWater(ref PixelWater pixelWater)
    {
        base.ModifyPixelWater(ref pixelWater);
        pixelWater.StartGradientColor = Color.Green;
        pixelWater.levels = 36;
    }
    public override bool IsActive(Player player)
    {
        return player.ZoneNormalUnderground;
    }
}
