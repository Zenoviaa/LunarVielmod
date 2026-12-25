using Stellamod.Core.ArmorRework;
using Stellamod.Core;
using Stellamod.Content.Gores;
using Stellamod.Visual.Particles;
using System.Collections.Generic;
using System.Threading;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;


namespace Stellamod.Core.GunSystem;

public static class GunExtensions
{
    extension(Item item)
    {
        public bool IsGun
        {
            get
            {
                if (item.ModItem is BaseGun)
                    return true;
                return false;
            }
        }
    }
}

public abstract class BaseGun : ModItem
{
    public int remainingAmmo = 6;
    public Vector2 muzzleOrigin;
    public override void SetDefaults()
    {
        base.SetDefaults();
        GunReloadParams reloadParams = new GunReloadParams();
        SetMagazine(ref reloadParams);
        remainingAmmo = reloadParams.maxAmmo;
        Item.DamageType = DamageClass.Ranged;
        Item.useAmmo = AmmoID.Bullet;
        Item.noUseGraphic = true;
    }

    public virtual bool UseDefaultHoldAnimation() => true;

    /// <summary>
    /// Set the max ammo and reload window counts for this weapon
    /// If none is set, defaults to 6 max ammo and 30 reload window
    /// </summary>
    /// <param name="fireParams"></param>
    public virtual void SetMagazine(ref GunReloadParams fireParams)
    {

    }


    public virtual bool UseHeatShader() => true;
    public virtual void ModifyMuzzleFlashColors(ref Color hottestColor, ref Color coldestColor)
    {
        hottestColor = Color.Yellow;
        coldestColor = Color.DarkRed;
    }
    public int GetMaxAmmo(Player player)
    {
        //We can use local player here can reloading is never checked over clients, I think
        //ehh
        GunReloadParams reloadParams = new GunReloadParams();
        SetMagazine(ref reloadParams);
        float maxAmmo = reloadParams.maxAmmo + player.GetModPlayer<ArmorStatsPlayer>().rangedGunAmmoAmount;
        maxAmmo *= 1.0f + player.GetModPlayer<ArmorStatsPlayer>().rangedGunAmmoAmountPct;
        return (int)maxAmmo;
    }

    public float GetReloadWindow()
    {
        GunReloadParams reloadParams = new GunReloadParams();
        SetMagazine(ref reloadParams);
        return reloadParams.reloadWindow;
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        base.ModifyTooltips(tooltips);
        var line = new TooltipLine(Mod, "", "");
        line = new TooltipLine(Mod, "AmmoCapacity", LangText.Common("MagazineHelp", GetMaxAmmo(Main.LocalPlayer)))
        {
            OverrideColor = Color.White
        };
        tooltips.Add(line);
    }

    public override bool CanUseItem(Player player)
    {
        GunHoldPlayer gunHoldPlayer = player.GetModPlayer<GunHoldPlayer>();
        return remainingAmmo > 0 && !player.HasBuff<Reloading>() && gunHoldPlayer.reloadFireDelay <= 0;
    }

    public bool NeedsReloading()
    {
        return remainingAmmo <= 0;
    }

    public virtual void Reload()
    {
        remainingAmmo = GetMaxAmmo(Main.LocalPlayer);
        SoundStyle gunReloadSound = AssetRegistry.Sounds.Gun.GunReload;
        gunReloadSound.PitchVariance = 0.2f;
        SoundEngine.PlaySound(gunReloadSound);
    }

    public sealed override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        if (remainingAmmo > 0)
        {
            if(!player.IsAmmoFreeThisShot(Item, new Item(Item.ammo), Item.shoot))
            {
                remainingAmmo--;
            }
          
            return GunShot(player, source, position, velocity, type, damage, knockback);
        }
        else
        {
            return false;
        }
    }

    public virtual bool ShootProjectile(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        return base.Shoot(player, source, position, velocity, type, damage, knockback);
    }
    public virtual void GunCasingEffects(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        for (int i = 0; i < 1; i++)
        {
            Vector2 vel = velocity.SafeNormalize(Vector2.Zero);
            vel *= -4;
            vel.Y -= 4;
            Gore.NewGore(player.GetSource_FromThis(), position, vel,
                ModContent.GoreType<BulletCasing>());
        }
    }

    public Vector2 GetMuzzlePosition(Player player, Vector2 velocity)
    {
        Texture2D texture = TextureAssets.Item[Type].Value;
        Vector2? holdOutOffset = HoldoutOffset();
        Vector2 offset = holdOutOffset.HasValue ? holdOutOffset.Value : Vector2.Zero;
        offset = offset.RotatedBy(velocity.ToRotation());

        SpriteEffects spriteEffects = player.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        if (player.direction == -1)
            spriteEffects |= SpriteEffects.FlipVertically;

        Vector2 muzzleOffset = muzzleOrigin;
        if (spriteEffects.HasFlag(SpriteEffects.FlipVertically))
            muzzleOffset.Y = TextureAssets.Item[Type].Height() - muzzleOffset.Y;
        muzzleOffset -= new Vector2(texture.Width, texture.Height) * 0.5f;
        muzzleOffset = muzzleOffset.RotatedBy(velocity.ToRotation());
        Vector2 muzzlePosition = player.MountedCenter - new Vector2(0, 7) + offset + muzzleOffset;
        return muzzlePosition;
    }

    public virtual bool GunShot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        GunCasingEffects(player, source, position, velocity, type, damage, knockback);

        Vector2 muzzlePosition = GetMuzzlePosition(player, velocity);

        //ctor2 muzzlePosition = player.MountedCenter + velocity.SafeNormalize(Vector2.Zero) * texture.Width / 2;
        ShootEffects(muzzlePosition, velocity);
        if (player.ownedProjectileCounts[ModContent.ProjectileType<GunHold>()] > 0)
        {
            foreach (var proj in Main.ActiveProjectiles)
            {
                if (proj.owner != player.whoAmI)
                    continue;
                if (proj.type != ModContent.ProjectileType<GunHold>())
                {
                    continue;
                }
                proj.ai[0] = 0;
                proj.ai[2] = 1;
                proj.netUpdate = true;
                break;
            }
        }
        return ShootProjectile(player, source, muzzlePosition, velocity, type, damage, knockback);
    }

    public void BasicMuzzleFlash(Vector2 position, Vector2 velocity, Color innerColor, Color outerColor)
    {
        var p = FXUtil.GlowCircleBoom(position, innerColor, outerColor, Color.Black);
        p.Scale *= Main.rand.NextFloat(0.4f, 0.65f);

        var sp = SmokeParticle.SpawnInAlphaLayer(position, velocity * 0.2f, Color.DarkGray);
        sp.initialColor = Color.Lerp(Color.Red, Color.Black, 0.6f);
        sp.fast = true;
        sp.dampening = 0.08f;

        MuzzleFlashParticle flashParticle = MuzzleFlashParticle.Spawn(position + velocity.SafeNormalize(Vector2.Zero) * 16, velocity.SafeNormalize(Vector2.Zero), innerColor);
        flashParticle.innerColor = innerColor;
        flashParticle.bloomColor = outerColor;
        flashParticle.Scale *= Main.rand.NextFloat(0.3f, 0.6f);
        // flashParticle.Scale *= Main.rand.NextFloat(0.15f, 0.3f);



        for (float f = 0; f < 3; f++)
        {
            DustParticleSpawnParams spawnParams = new DustParticleSpawnParams
            {
                gravity = 0f,
                innerColor = innerColor,
                outerColor = outerColor,
                scaleRange = new Vector2(0.3f, 1f)
            };
            var dp = DustParticle.Spawn(position, velocity.RotatedByRandom(0.35f) * Main.rand.NextFloat(0.25f, 0.6f), spawnParams);
            dp.dampening = 0.15f;
            dp.fast = true;
        }
    }


    public virtual void ShootEffects(Vector2 position, Vector2 velocity)
    {
        SoundStyle shootSound = new SoundStyle("Stellamod/Assets/Sounds/GunShootNew7");
        shootSound.PitchVariance = 0.3f;
        shootSound.Volume = 0.05f;
        SoundEngine.PlaySound(shootSound, position);
        BasicMuzzleFlash(position, velocity, Color.Yellow, Color.Red);
    }
}
