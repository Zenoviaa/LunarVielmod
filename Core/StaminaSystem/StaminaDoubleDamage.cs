using Stellamod.Core.ElementalEnchantmentSystem;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.StaminaSystem;

/*
public class StaminaGlobalProjectile : GlobalProjectile
{
    public override bool InstancePerEntity => true;
    public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
    {
        base.SendExtraAI(projectile, bitWriter, binaryWriter);
    }
}*/
public class StaminaDoubleDamage : GlobalProjectile
{
    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        base.OnSpawn(projectile, source);
        Player player = Main.player[projectile.owner];
        StaminaNDashPlayer dashPlayer = player.GetModPlayer<StaminaNDashPlayer>();
        if(dashPlayer.justConsumedStamina && dashPlayer.doubleStaminaCost)
        {
            projectile.damage *= 2;
        }
        if(dashPlayer.justConsumedStamina && player.HeldItem.ElementEnchantment == ElementEnchantment.Deeya)
        {
            projectile.damage *= 2;
        }
    }
}
