using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.StaminaSystem;

public class StaminaRegenerationSystem : ModSystem
{
    public override void PostUpdateEverything()
    {
        base.PostUpdateEverything();
        foreach(var player in Main.ActivePlayers)
        {
            player.GetModPlayer<StaminaNDashPlayer>().UpdateStamina();
        }
    }
}
