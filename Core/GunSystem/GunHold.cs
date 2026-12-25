using Stellamod.Core.Shaders;
using Stellamod.Effects.Generic;
using Terraria;
using Terraria.ModLoader;


namespace Stellamod.Core.GunSystem;

public class GunHold : ModProjectile
{
    private float _heatTimer;
    private float _startRotation;
    private Vector2 _recoilOffset;
    public override string Texture => TextureRegistry.EmptyTexture;
    private enum AIState
    {
        Hold,
        Shoot,
        Reload
    }

    private ref float Timer => ref Projectile.ai[0];
    private ref float HoldRotation => ref Projectile.ai[1];

    private AIState State
    {
        get => (AIState)Projectile.ai[2];
        set => Projectile.ai[2] = (float)value;
    }
    private Vector2 HoldDirection => HoldRotation.ToRotationVector2();
    private Player Owner => Main.player[Projectile.owner];
    private GunHoldPlayer GunHoldPlayer => Owner.GetModPlayer<GunHoldPlayer>();

    public override void SetDefaults()
    {
        base.SetDefaults();
        //   Projectile.hide = false;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.timeLeft = 120;
    }

    /*
    public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
    {
        base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        overPlayers.Add(index);
    }*/
    public override void AI()
    {
        base.AI();
        if (Owner.HeldItem.ModItem is BaseGun && (Owner.channel || Owner.controlUseItem))
        {
            Projectile.timeLeft = 120;
        }

        if (Owner.HeldItem.ModItem is BaseGun gun && !gun.UseDefaultHoldAnimation())
        {
            Projectile.Kill();
        }

        if (Main.myPlayer == Projectile.owner)
        {
            Vector2 mousePos = Main.MouseWorld;
            Vector2 rotationVector = mousePos - Owner.Center;
            HoldRotation = rotationVector.ToRotation();
            Projectile.netUpdate = true;
        }

        if (Owner.HeldItem.ModItem != null)
        {
            Vector2? holdOutOffset = Owner.HeldItem.ModItem.HoldoutOffset();
            Vector2 offset = holdOutOffset.HasValue ? holdOutOffset.Value : Vector2.Zero;
            offset = offset.RotatedBy(HoldRotation);
            Projectile.Center = Owner.MountedCenter - new Vector2(0, 7) + offset + _recoilOffset;
            Projectile.rotation = HoldRotation;
        }


        if (State != AIState.Reload && GunHoldPlayer.doCoolReloadAnimation)
        {
            SwitchState(AIState.Reload);
            GunHoldPlayer.doCoolReloadAnimation = false;
        }

        _heatTimer *= 0.95f;
        switch (State)
        {
            case AIState.Hold:
                AI_Hold();
                break;
            case AIState.Shoot:
                AI_Shoot();
                break;
            case AIState.Reload:
                AI_Reload();
                break;
        }
        AI_OrientHand();
    }

    private void SwitchState(AIState state)
    {
        if (Main.myPlayer == Projectile.owner)
        {
            Timer = 0;
            State = state;
            Projectile.netUpdate = true;
        }

    }
    private void AI_OrientHand()
    {

        float rotation = Projectile.rotation;
        Owner.ChangeDir(Projectile.direction);
        Projectile.spriteDirection = Owner.direction;
        if (Main.myPlayer == Projectile.owner)
        {
            Owner.direction = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;
        }

        //Owner.itemRotation = rotation * Owner.direction;

        // Set composite arm allows you to set the rotation of the arm and stretch of the front and back arms independently
        Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.ToRadians(90));// set arm position (90 degree offset since arm starts lowered)
        Owner.heldProj = Projectile.whoAmI;
    }

    private void AI_Reload()
    {
        Timer++;
        if (Timer == 1)
        {
            _startRotation = Projectile.rotation;
        }
        float interp = Timer / 60f;
        float ease = EasingFunction.InOutExpo7(interp);
        Projectile.rotation = MathHelper.Lerp(_startRotation, _startRotation + MathHelper.TwoPi * 2, ease);
        if (Timer >= 60f)
        {
            SwitchState(AIState.Hold);
        }
    }
    private void AI_Hold()
    {

    }
    private void AI_Shoot()
    {
        Timer++;
        if (Timer == 1)
        {
            _startRotation = Projectile.rotation;
        }
        float recoilTime = 10f;
        float ratio = Timer / recoilTime;
        float ease = EasingFunction.QuadraticBump(ratio);

        float shootRadians = MathHelper.ToRadians(-5 * Owner.direction);
        float offset = MathHelper.Lerp(0f, shootRadians, ease);
        Projectile.rotation = _startRotation + offset;
        _heatTimer = 1f;

        _recoilOffset = Vector2.Lerp(-HoldDirection * 8, Vector2.Zero, EasingFunction.InOutSine(ratio));
        if (Timer >= recoilTime)
        {
            SwitchState(AIState.Hold);
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        if (GunHoldPlayer.gunSling && GunHoldPlayer.isReloading)
            return false;
        if (Owner.HeldItem.ModItem == null)
            return false;

        Texture2D texture = ModContent.Request<Texture2D>(Owner.HeldItem.ModItem.Texture).Value;
        Vector2 drawPos = Projectile.Center - Main.screenPosition;
        SpriteBatch spriteBatch = Main.spriteBatch;

        SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        if (Owner.direction == -1)
            spriteEffects |= SpriteEffects.FlipVertically;

        if (GunHoldPlayer.HeldGun == null)
            return false;

        bool useHeatShader = GunHoldPlayer.HeldGun.UseHeatShader();
        if (useHeatShader)
        {
            GunHeatShader gunHeatShader = ShaderContent.GetInstance<GunHeatShader>();
            gunHeatShader.Time = _heatTimer;

            Color hottestColor = Color.Yellow;
            Color coldestColor = Color.DarkRed;
            GunHoldPlayer.HeldGun.ModifyMuzzleFlashColors(ref hottestColor, ref coldestColor);
            gunHeatShader.HottestColor = hottestColor;
            gunHeatShader.ColdestColor = coldestColor;
            SpritebatchParams spritebatchParams = SpritebatchParams.InWorldAndZoomed() with { effect = gunHeatShader, sortMode = SpriteSortMode.Immediate };
            using (SpritebatchStarter.Begin(Main.spriteBatch, spritebatchParams))
            {
                spriteBatch.Draw(texture, drawPos, null, Color.White.MultiplyRGB(lightColor), Projectile.rotation, texture.Size() / 2f, Projectile.scale, spriteEffects, 0);
            }
        }
        else
        {
            spriteBatch.Draw(texture, drawPos, null, Color.White.MultiplyRGB(lightColor), Projectile.rotation, texture.Size() / 2f, Projectile.scale, spriteEffects, 0);
        }

        /*
        Vector2? holdOutOffset = Owner.HeldItem.ModItem.HoldoutOffset();
        Vector2 offset = holdOutOffset.HasValue ? holdOutOffset.Value : Vector2.Zero;
        offset = offset.RotatedBy(Projectile.rotation);


        Vector2 muzzleOffset = (Owner.HeldItem.ModItem as BaseGun).muzzleOrigin;
        if (spriteEffects.HasFlag(SpriteEffects.FlipVertically))
            muzzleOffset.Y = TextureAssets.Item[Type].Height() - muzzleOffset.Y;
        muzzleOffset -= new Vector2(texture.Width, texture.Height) * 0.5f;
        muzzleOffset = muzzleOffset.RotatedBy(Projectile.rotation);
        Vector2 muzzlePosition = Owner.MountedCenter - new Vector2(0, 7) + offset + muzzleOffset;// + muzzleOffset;



        SpritebatchDrawer flareDrawer = SpritebatchDrawer.FromTextureAsset(AssetManager.GlowMask.JumbledGlowCircle.Asset, muzzlePosition);
        flareDrawer.color = Color.OrangeRed * _heatTimer * 0.4f;
        flareDrawer.worldPosition += new Vector2(0, 0);
        flareDrawer.color.A = 0;
        flareDrawer.scale *= 0.15f;
        spriteBatch.Draw(flareDrawer);
*/
        return false;
    }
}
