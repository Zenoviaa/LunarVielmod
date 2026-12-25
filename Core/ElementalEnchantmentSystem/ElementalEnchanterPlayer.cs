using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public class ElementalEnchanterPlayer: ModPlayer
{
    public override void PostUpdateEquips()
    {
        base.PostUpdateEquips();
        if (Player.HeldItem.ElementEnchantment == ElementEnchantment.Radiance)
            Player.GetAttackSpeed(DamageClass.Generic) += 0.25f;
    }
}
