using Microsoft.Xna.Framework.Graphics.PackedVector;
using Stellamod.Content.CommonMaterials;
using Stellamod.Core.Bases;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.SwingSystem;
using Stellamod.Items;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.WondrousDarkspace.WeaponsWD;

public class Ripper : BaseSwingItemV2
{
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Items.Ripper.KEY;
    public override void SetDefaults2()
    {
        base.SetDefaults2();
        Item.damage = 18;
        Item.useTime = Item.useAnimation = 19;

        Item.useStyle = ItemUseStyleID.Swing;
        Item.rare = ItemRarityID.Green;
        Item.knockBack = 6;
        Item.shoot = ModContent.ProjectileType<RipperSlash>();
        Item.shootSpeed = 20;
        staminaProjectileShoot = ModContent.ProjectileType<RipperSwordSpawner>();
        meleeWeaponType = MeleeWeaponType.Sword;
    }
    public override void ShootSwing(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        Projectile.NewProjectile(source, position, velocity, Item.shoot, damage, knockback, player.whoAmI);
        //base.ShootSwing(player, source, position, velocity, type, damage, knockback);
    }


    public override void AddRecipes()
    {
        base.AddRecipes();
        this.RegisterBrew(mold: ModContent.ItemType<BlankSword>(), material: ModContent.ItemType<HypnotizedSoul>());
    }
}

public class RipperSlash : ModProjectile
{
    Vector2 _startBouncePoint;
    enum AIState
    {
        Throw,
        Bounce
    }
    float Gravity => 0.25f;
    ref float Timer => ref Projectile.ai[0];
    AIState State
    {
        get => (AIState)Projectile.ai[1];
        set => Projectile.ai[1] = (float)value;
    }
    ref float BounceTime => ref Projectile.ai[2];
    float BounceSpeed => 7;
    float BounceHeight => 96;
    float MaxThrowDistance => 384;
    float _traveledDistance;
    Player Owner => Projectile.PlayerOwner;
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Items.Ripper.KEY;
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_startBouncePoint);
        writer.Write(_traveledDistance);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _startBouncePoint = reader.ReadVector2();
        _traveledDistance = reader.ReadSingle();
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(32);
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = Projectile.height = 15;

        Projectile.friendly = true;
        Projectile.LocalHitOnce = true;
        Projectile.timeLeft = 360;
        Projectile.light = 0.45f;
        Projectile.tileCollide = true;

    }
    public override void AI()
    {
        base.AI();

      //  Main.NewText(Projectile.velocity);
        switch (State)
        {
            case AIState.Throw:
                AI_Throw();
                break;
            case AIState.Bounce:
                AI_Bounce();
                break;
        }

        AI_OrientHand();
    }
    private void AI_OrientHand()
    {

        float rotation = Projectile.rotation;
        Owner.ChangeDir(Projectile.direction);

        if (Main.myPlayer == Projectile.owner)
        {
            Owner.direction = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;
        }

        //  Owner.GetModPlayer<SwingPlayerV2>().isSwinging = true;
   
        Owner.itemTime = 2;
        Owner.itemAnimation = 2;
        // Set composite arm allows you to set the rotation of the arm and stretch of the front and back arms independently
        Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.ToRadians(135));// set arm position (90 degree offset since arm starts lowered)

    }

    void HoldHand()
    {

    }
    public override bool ShouldUpdatePosition()
    {
        return State == AIState.Throw;
    }

    void SwitchState(AIState state)
    {
        Timer = 0;
        State = state;
        Projectile.netUpdate = true;
    }

    void AI_Throw()
    {
        Projectile.extraUpdates = 1;
        Timer++;
        if(Timer % 8 == 0)
        {
            var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, Projectile.Center + Projectile.velocity, TriColorPalette.Moonly, new Vector2(1, 2));
            fac.particleCount = 1;
            ParticleUtils.CreateSwirlingDustBurst(fac);
        }

        if(Timer % 5 == 0)
        {
            var pos = Projectile.Center + Rnd.NextVector2Circular(24, 24);
            PS.HypnoticSparkle.Spawn(new()
            {
                position = pos,
                timeLeft = 60,
                scale = 0.6f,
                rot = 0,
            });
        }

        if(Timer >= 3)
            _traveledDistance += Vector2.Distance(Projectile.position, Projectile.oldPosition);
        Projectile.velocity.Y += Gravity;
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        if(_traveledDistance >= MaxThrowDistance)
        {
            Projectile.Kill();
        }
    }

    void AI_Bounce()
    {
        Projectile.extraUpdates = 0;
        Timer++;
        if(Timer == 1)
        {
            _startBouncePoint = Projectile.Center;
        }

        var ratio = Timer / BounceTime;
        var pos = Vector2.Lerp(_startBouncePoint, Projectile.PlayerOwner.Center, ratio);
        pos.Y -= MathHelper.Lerp(0, BounceHeight, EasingFunction.QuickOutSlowIn(ratio));
        Projectile.Center = pos;
        Projectile.velocity = (Projectile.PlayerOwner.Center - Projectile.Center).SafeNormalize(Vector2.Zero);
        var dir = MathF.Sign(Projectile.velocity.X);
        Projectile.rotation += dir * 0.15f;
        if (Timer >= BounceTime)
        {
            Projectile.Kill();
        }
    }

    void Bounce()
    {
        if (this.OwnedByLocalClient())
        {

            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity,
ModContent.ProjectileType<BaseHitEffect>(), Projectile.damage * 0, 0f, Projectile.owner, 0f, 0f);
        }
        var factory = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, Projectile.Center + Projectile.velocity, TriColorPalette.Moonly, new Vector2(2, 5));
        ParticleUtils.CreateSwirlingDustCircle(factory);
        SoundStyle spearHit = AssetRegistry.Sounds.Melee.SpearHit1;
        spearHit.PitchVariance = 0.5f;
        SoundEngine.PlaySound(spearHit, Projectile.position);


        BounceTime = Vector2.Distance(Projectile.PlayerOwner.Center, Projectile.Center) / BounceSpeed; ;
        if (BounceTime <= 8)
            BounceTime = 8;
        SwitchState(AIState.Bounce);
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        if (State != AIState.Bounce)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
            ModContent.ProjectileType<RipperSlashProjBig>(), 0, 0f, Projectile.owner,
            ai1: Projectile.velocity.ToRotation() + MathHelper.ToRadians(45) + Rnd.NextFloat(0, 6f));

            Bounce();
        }
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        if(State != AIState.Bounce)
        {
            Bounce();
        }
        return false;
    }

    void DrawOutline(SpriteBatch sb, Vector2 sp)
    {
        var alpha = 1f;
        if (State == AIState.Throw)
            alpha = MathHelper.Lerp(1f, 0f, _traveledDistance / MaxThrowDistance);
        var outlineDraw = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.Darkspace.Items.Ripper_Outline.Asset);
        outlineDraw.worldPosition = Projectile.Center;
        var t = State == AIState.Throw ? Timer / 24f : 0;
        var fadeRatio = MathHelper.Lerp(0f, 1f, t);
        outlineDraw.color = Color.Lerp(Color.LightGreen, Color.Transparent, fadeRatio) * alpha;
        outlineDraw.rotation = Projectile.rotation;
        sb.Draw(outlineDraw);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        var alpha = 1f;
        if (State == AIState.Throw)
            alpha = MathHelper.Lerp(1f, 0f, _traveledDistance / MaxThrowDistance);
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.Magenta with { A = 0}, Color.Transparent, 0.15f * alpha);
        var drawer = Projectile.Drawer;
        drawer.color *= alpha;
        Main.spriteBatch.Draw(drawer);
        DrawOutline(Main.spriteBatch, Main.screenPosition);
        return false;
    }
}




public class RipperSwordSpawner : ModProjectile
{
    ref float Timer => ref Projectile.ai[0];
    public override string Texture => ModType.NoTexture;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 64;
        Projectile.height = 64;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.timeLeft = 90;
    }
    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer % 10 == 0 && this.OwnedByLocalClient())
        {
            var firer = ProjFirer.From<RipperSwordProj>(Projectile);
            firer.velocity = new Vector2(0, -12);
            firer.New();
        }
    }
    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }
}

public class RipperSwordProj : ModProjectile
{
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Items.Ripper.KEY;
    enum AIState
    {
        ReadyUp,
        Throw
    }
    AIState State
    {
        get => (AIState)Projectile.ai[1];
        set => Projectile.ai[1] = (float)value;
    }
    ref float Timer => ref Projectile.ai[0];
    private Vector2 _targetCenter;
    private Vector2 _velocity;
    float ReadyTime => 35;
    public override void SendExtraAI(BinaryWriter writer)
    {
        writer.WriteVector2(_targetCenter);
        writer.WriteVector2(_velocity);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        _targetCenter = reader.ReadVector2();
        _velocity = reader.ReadVector2();
    }

    public override void SetStaticDefaults()
    {
        Projectile.SetTrailCacheLength(16);
    }

    public override void SetDefaults()
    {
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.friendly = true;
        Projectile.tileCollide = false;
        Projectile.LocalHitOnce = true;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.light = 0.5f;
    }
    public override void AI()
    {
        base.AI();
        switch (State)
        {
            case AIState.ReadyUp:
                AI_ReadyUp();
                break;
            case AIState.Throw:
                AI_Throw();
                break;
        }
    }

    void SwitchState(AIState state)
    {
        if (this.OwnedByLocalClient())
        {
            Timer = 0;
            State = state;
            Projectile.netUpdate = true;
        }
    }

    void AI_ReadyUp()
    {
        Timer++;
        if(Timer == 1 && this.OwnedByLocalClient())
        {
            Projectile.velocity = new Vector2(0, -15);
            Projectile.velocity = Projectile.velocity.RotatedByRandom(1.5f);
            Projectile.netUpdate = true;
        }

        Projectile.rotation += 0.24f;
        Projectile.velocity.Y += 0.12f;
        Projectile.velocity.X *= 0.96f;
        if (Timer >= ReadyTime)
        {
            SwitchState(AIState.Throw);
        }
        
    }

    void AI_Throw()
    {
        Timer++;
        if(Timer == 1 && this.OwnedByLocalClient())
        {
            Projectile.velocity = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.Zero);
        }
        Projectile.extraUpdates = 1;
        if(Projectile.velocity.Length() < 16)
            Projectile.velocity *= 1.1f;
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        if(Timer >= 60)
        {
            Projectile.Kill();
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.Magenta with { A = 0 }, Color.Transparent, 0.15f);
        var drawer = Projectile.Drawer;
        Main.spriteBatch.Draw(drawer);
        return false;
    }
    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        Projectile.Kill();
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        base.ModifyHitNPC(target, ref modifiers);
        modifiers.FinalDamage *= 3;
    }

    public override void OnKill(int timeLeft)
    {

        for (float f = 0; f < 2f; f++)
        {
            float progress = f / 2f;
            float rot = progress * MathHelper.ToRadians(360);
            rot += Main.rand.NextFloat(-0.5f, 0.5f);
            Vector2 velocity = rot.ToRotationVector2() * Main.rand.NextFloat(4f, 25f);
            var particle = FXUtil.GlowStretch(Projectile.Center, velocity);
            particle.InnerColor = Color.LightPink;
            particle.GlowColor = Color.Purple;
            particle.OuterGlowColor = Color.Black;
            particle.Duration = Main.rand.NextFloat(25, 50);
            particle.BaseSize = Main.rand.NextFloat(0.09f, 0.18f);
            particle.VectorScale *= 0.5f;

        }
        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Circular(1, 1),
          ModContent.ProjectileType<RipperSlashProjBig>(), 0, 0f, Projectile.owner,
          ai1: Projectile.velocity.ToRotation() + MathHelper.ToRadians(45));
        for (int i = 0; i < 16; i++)
        {
            Vector2 speed = Main.rand.NextVector2CircularEdge(1f, 1f);
            var d = Dust.NewDustPerfect(Projectile.Center, DustID.GemAmethyst, speed, Scale: 3f);
            d.noGravity = true;
        }
    }
}




public class RipperSlashProjBig : ModProjectile
{
    float _scale;
    public override void SetStaticDefaults()
    {
        Main.projFrames[Projectile.type] = 7;
    }

    public override void SetDefaults()
    {
        Projectile.width = 400;
        Projectile.height = 400;
        Projectile.friendly = false;
        Projectile.hostile = false;
        Projectile.penetrate = 110;
        Projectile.timeLeft = 900;
        Projectile.tileCollide = false;
        Projectile.aiStyle = -1;
    }

    public override bool ShouldUpdatePosition()
    {
        //Returning false here makes the position not change
        return false;
    }

    public override bool PreAI()
    {
        if (_scale == 0f)
            _scale = Rnd.NextFloat(0.5f, 0.8f);
        Projectile.ai[0]++;
        Projectile.alpha -= 40;
        if (Projectile.alpha < 0)
            Projectile.alpha = 0;

        if (Projectile.ai[0] <= 1)
        {        var factory = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, Projectile.Center + Projectile.velocity, TriColorPalette.Moonly, new Vector2(3, 12));
        ParticleUtils.CreateSwirlingDustCircle(factory);
            SoundStyle soundStyle = new SoundStyle("Stellamod/Assets/Sounds/RipperSlash1");
            soundStyle.PitchVariance = 0.5f;
            soundStyle.Volume = 0.4f;
            SoundEngine.PlaySound(soundStyle, Projectile.position);
            FXUtil.GlowCircleBoom(Projectile.Center, Color.LightPink, Color.Purple, Color.Violet);
        }

        Projectile.rotation = Projectile.ai[1];
        Projectile.frameCounter++;
        if (Projectile.frameCounter >= 2)
        {
            Projectile.frame++;
            Projectile.frameCounter = 0;
            if (Projectile.frame >= 7)
            {
                Projectile.active = false;
            }
        }

        return true;
    }

    void DrawSlash(SpriteBatch sb, Vector2 sp)
    {
        var drawer = Projectile.Drawer;
        drawer.scale *= _scale;
        sb.Draw(drawer);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        PixelationManager.QueueSpritebatchDrawAction(DrawSlash);
        return false;
    }
}



public class RipperSlashProjSmall : ModProjectile
{
    public override void SetStaticDefaults()
    {
        Main.projFrames[Projectile.type] = 7;
    }
    public override void SetDefaults()
    {
        Projectile.width = 192;
        Projectile.height = 192;
        Projectile.friendly = false;
        Projectile.hostile = false;
        Projectile.penetrate = 110;
        Projectile.timeLeft = 900;
        Projectile.tileCollide = false;
        Projectile.aiStyle = -1;
    }

    public override bool PreAI()
    {
        Projectile.ai[0]++;
        Projectile.alpha -= 40;
        if (Projectile.alpha < 0)
            Projectile.alpha = 0;

        if (Projectile.ai[0] <= 1)
        {
            SoundStyle soundStyle = new SoundStyle("Stellamod/Assets/Sounds/RipperSlash2");
            soundStyle.PitchVariance = 0.5f;
            SoundEngine.PlaySound(soundStyle, Projectile.position);
        }

        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(45);
        Projectile.frameCounter++;
        if (Projectile.frameCounter >= 2)
        {
            Projectile.frame++;
            Projectile.frameCounter = 0;
            if (Projectile.frame >= 7)
            {
                Projectile.active = false;
            }


        }
        return true;
    }

    public override void OnKill(int timeLeft)
    {
        for (int i = 0; i < 20; i++)
        {
            Dust.NewDust(Projectile.Center, Projectile.width, Projectile.height, DustID.ShimmerSplash, 0, 60, 133);
        }
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }
}
