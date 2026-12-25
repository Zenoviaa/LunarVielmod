using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.SwingSystem;

public abstract class AbstractMeleeAddon : ModItem
{
    public sealed override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToAccessory();
    }
    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        base.UpdateAccessory(player, hideVisual);
        player.GetModPlayer<MeleeEffectsPlayer>().addons.Add(this);
    }

    public virtual void DefineCombo(BaseSwingProjectileV2 projectile) { }
    public virtual void OnSpawn(BaseSwingProjectileV2 projectile) { }
    public virtual void AI(BaseSwingProjectileV2 projectile) { }
    public virtual void OnModifyHitNPC(BaseSwingProjectileV2 projectile, NPC target, ref NPC.HitModifiers modifiers) { }
    public virtual void OnHitNPC(BaseSwingProjectileV2 projectile, NPC target, NPC.HitInfo hit, int damageDone) { }
    public virtual void PreDrawEffects(BaseSwingProjectileV2 projectile, ref Color lightColor) { }
    public virtual void PostDrawEffects(BaseSwingProjectileV2 projectile, ref Color lightColor) { }
}
