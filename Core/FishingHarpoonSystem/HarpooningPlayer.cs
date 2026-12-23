using Terraria.ModLoader;

namespace Stellamod.Core.FishingHarpoonSystem;

public class HarpooningPlayer : ModPlayer
{
    public bool isUsingHarpoon;
    public float harpooningTimer;
    public override void ResetEffects()
    {
        base.ResetEffects();
        isUsingHarpoon = false;
        if (harpooningTimer > 0)
            harpooningTimer--;
    }
}
