using System;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;


namespace Stellamod.Core.GunSystem;

public class GunHoldPlayer : ModPlayer
{
    bool _quickReloadedThisFrame;
    public bool gunSling;
    public bool isReloading;
    public float reloadTimer;
    public float reloadTime;
    public float marginOfError;
    public float reloadFireDelay;
    public bool doCoolReloadAnimation;
    public bool doFailAnimation;
    public bool forgivingReload;
    public int numberOfReloadsNeeded;
    public int successfulReloads;
    public bool forceReload;
    public float reloadRatio => reloadTimer / reloadTime;
    public BaseGun HeldGun
    {
        get
        {
            BaseGun mouseGun = Main.mouseItem.ModItem as BaseGun;

            if (mouseGun != null)
                return mouseGun;
            BaseGun myGun = Player.HeldItem.ModItem as BaseGun;
            return myGun;

        }
    }
    public static event Action<Player, BaseGun> OnReload;
    public override void ResetEffects()
    {
        base.ResetEffects();
        _quickReloadedThisFrame = false;
        gunSling = false;
        forgivingReload = false;
        isReloading = false;
        numberOfReloadsNeeded = 1;
        marginOfError = 10;
        var heldGun = HeldGun;
        if (heldGun == null)
            reloadTime = 60;
        else
            reloadTime = heldGun.GetReloadWindow();
    }

    bool TriedInput()
    {
        if (Main.mouseLeft && Main.mouseLeftRelease)
            return true;
        if (LunarVeilKeybinds.ReloadKeybind.JustPressed && !_quickReloadedThisFrame)
            return true;
        return false;

    }
    public bool TimedReload()
    {
        if (!TriedInput())
            return false;

        float center = reloadTime / 2f;
        float diff = MathF.Abs(center - reloadTimer);
        bool hasTimed = diff <= marginOfError;
        if (!hasTimed)
        {
            SoundStyle jamSound = AssetRegistry.Sounds.Gun.GunJam;
            jamSound.PitchVariance = 0.1f;
            SoundEngine.PlaySound(jamSound, Player.position);
            if (!forgivingReload)
                reloadTimer = 0;
            doFailAnimation = true;
            successfulReloads--;
            if (successfulReloads <= 0)
                successfulReloads = 0;
            return false;
        }
        return true;

    }

    public override void PostUpdateMiscEffects()
    {
        base.PostUpdateMiscEffects();
        HandleReloading();
    }

    public override void PreUpdateMovement()
    {
        base.PreUpdateMovement();
        if(Main.myPlayer == Player.whoAmI && LunarVeilKeybinds.ReloadKeybind.JustPressed)
        {
            _quickReloadedThisFrame = true;
            forceReload = true;
        }
    }


    bool NeedsToReload(BaseGun gun)
    {
        return gun.NeedsReloading() || forceReload;
    }

    private void HandleReloading()
    {
        if (reloadFireDelay > 0)
            reloadFireDelay--;

        var heldGun = HeldGun;
        if (heldGun == null)
        {
            reloadTimer = 0;
            return;
        }

        if (heldGun.remainingAmmo > heldGun.GetMaxAmmo(Player))
        {
            heldGun.remainingAmmo = heldGun.GetMaxAmmo(Player);
        }
        if (Main.myPlayer == Player.whoAmI &&
            Player.ownedProjectileCounts[ModContent.ProjectileType<GunHold>()] == 0 && (Player.channel || Player.controlUseItem) && HeldGun.UseDefaultHoldAnimation())
        {
            Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero,
                ModContent.ProjectileType<GunHold>(), 1, 1, Player.whoAmI);
        }
        if (NeedsToReload(heldGun) && !Player.channel)
        {
            var type = ModContent.ProjectileType<GunSlingThrow>();
            if (gunSling && Player.ownedProjectileCounts[type]== 0)
            {
                if (Main.myPlayer == Player.whoAmI)
                {
                    var firer = ProjFirer.From<GunSlingThrow>(Player);
                    firer.velocity = (Main.MouseWorld - Player.Center);
                    firer.velocity = firer.velocity.SafeNormalize(Vector2.Zero);
                    firer.velocity *= 252;
                    firer.damage = heldGun.Item.damage * 2;
                    firer.New();
                }
                return;
            }

            isReloading = true;
            if (gunSling)
                return;

            Player.AddBuff(ModContent.BuffType<Reloading>(), 2);
            reloadTimer++;
            if (reloadTimer >= reloadTime)
            {
                reloadTimer = 0;
            }


            if (Main.myPlayer == Player.whoAmI)
            {
                if (TimedReload())
                {
                    Reload();
                }

                if (Player.ownedProjectileCounts[ModContent.ProjectileType<ReloadBar>()] == 0)
                {
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero,
                        ModContent.ProjectileType<ReloadBar>(), 1, 1, Player.whoAmI);
                }
            }

        }
        else
        {
            reloadTimer = 0;
        }

    }

    /// <summary>
    /// Reloads the currently held gun
    /// </summary>
    public void Reload()
    {
        var heldGun = HeldGun;
        if (heldGun == null)
        {
            reloadTimer = 0;
            return;
        }
        successfulReloads++;
        if (successfulReloads >= numberOfReloadsNeeded)
        {
            forceReload = false;
            successfulReloads = 0;
            heldGun.Reload();
            reloadFireDelay = 60;
            OnReload?.Invoke(Player, heldGun);
        }
        else
        {
            SoundStyle gunReloadSound = AssetRegistry.Sounds.Gun.GunReload;
            gunReloadSound.PitchVariance = 0.2f;
            gunReloadSound.Pitch = MathHelper.Lerp(0f, 1f, successfulReloads / numberOfReloadsNeeded);
            gunReloadSound.Volume = 0.4f;
            SoundEngine.PlaySound(gunReloadSound);

            int combatText = CombatText.NewText(Player.getRect(), Color.White, $"{successfulReloads} / {numberOfReloadsNeeded}", true);
            CombatText numText = Main.combatText[combatText];
            numText.lifeTime = 60;
        }
        doCoolReloadAnimation = true;
    }
}
