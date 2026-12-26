using Stellamod.Core.ElementalEnchantmentSystem;
using Stellamod.Core.Particles;
using Stellamod.Core.SwingSystem;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.StaminaSystem;

public class StaminaGlobalProjectile : GlobalProjectile
{
    public override bool InstancePerEntity => true;
    public bool staminaEnchanted;
    public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
    {
        base.ReceiveExtraAI(projectile, bitReader, binaryReader);
        staminaEnchanted = binaryReader.ReadBoolean();
    }
    public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
    {
        base.SendExtraAI(projectile, bitWriter, binaryWriter);
        binaryWriter.Write(staminaEnchanted);
    }
    public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
    {
        base.ModifyHitNPC(projectile, target, ref modifiers);
        var t = (projectile.ModProjectile is BaseSwingProjectileV2 proj && proj.isStaminaMove);
        if ((staminaEnchanted || t) && target.HasBuff<DeeyaWeakness>())
        {
            modifiers.FinalDamage *= 1.5f;
            FXUtil.GlowCircleBoom(target.Center, Color.White, Color.Magenta, Color.DarkViolet);
            var fac = ParticleUtils.ParticleFactory.FromSmallBurst(target.Center, TriColorPalette.Bloody, new Vector2(5, 15));
            ParticleUtils.CreateSwirlingDustCircle(fac);
        }
    }
}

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
            if(projectile.TryGetGlobalProjectile<StaminaGlobalProjectile>(out var p))
            {
                p.staminaEnchanted = true;
            }
        
        }
    }
}
