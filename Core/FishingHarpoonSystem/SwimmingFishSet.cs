using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.FishingHarpoonSystem;

public class SwimmingFishSet : ModSystem
{
    public static bool[] SwimmingFish;
    public override void ResizeArrays()
    {
        base.ResizeArrays();
        SwimmingFish = NPCID.Sets.Factory.CreateBoolSet(false);
    }
}
