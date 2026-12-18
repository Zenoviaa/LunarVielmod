using Stellamod.Assets;
using Stellamod.Content.CommonMaterials;
using Stellamod.Core.Bases;
using Stellamod.Core.CameraHelpers;
using Stellamod.Core.Effects.Trails;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using Stellamod.Core.Shaders.MagicTrails;
using Stellamod.Core.StaminaSystem;
using Stellamod.Core.SwingSystem;
using Stellamod.Items;
using Stellamod.Trailing;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Collosseum.WeaponsCL;

public class Gutinier : BaseSwingItemV2
{
    public override void SetDefaults2()
    {
        base.SetDefaults2();
        Item.damage = 18;
        Item.shoot = ModContent.ProjectileType<GutinierSlash>();
        staminaProjectileShoot = ModContent.ProjectileType<GutinierCorkscrew>();
        meleeWeaponType = MeleeWeaponType.Spear;
    }

    public override void AddRecipes()
    {
        base.AddRecipes();
        this.RegisterBrew(mold: ModContent.ItemType<BlankSword>(), material: ModContent.ItemType<GintzlMetal>());
    }
}

public class GutinierCorkscrew : ModProjectile,
    IDrawToRenderTarget
{
    Vector2 StartPosition;
    float ScrewTime => 90F;
    float ScrewDistance => 164;
    Player Owner => Main.player[Projectile.owner];
    ref float Timer => ref Projectile.ai[0];
    float _progress;
    public override string Texture => ModContent.GetInstance<Gutinier>().Texture;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(16);
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 164;
        Projectile.height = 96;
        Projectile.friendly = true;
        Projectile.LocalPiercingImmunityTime = 10;
        Projectile.timeLeft = (int)ScrewTime;
        Projectile.tileCollide = false;
        Projectile.light = 0.5f;
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(StartPosition);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        StartPosition = reader.ReadVector2();
    }
    public override void OnSpawn(IEntitySource source)
    {
        base.OnSpawn(source);
        StartPosition = Owner.Center;
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    void PlayScrewSound()
    {
        var saw = AssetReferences.Assets.Sounds.Melee.ChainSawSwing.Asset with { Pitch = 0.6f, PitchVariance = 0.3f };
        SoundEngine.PlaySound(saw, Projectile.position);
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        Owner.GetModPlayer<StaminaNDashPlayer>().noRecharge = true;
        if (Timer == 1)
        {
            PlayScrewSound();
        }
        if(Timer % 6 == 0)
        {
            var pos2 = Projectile.Center;
            pos2 += MRand.NextVector2Circular(36, 36);
            var vel = -Projectile.velocity.SafeNormalize(Vector2.Zero);
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos2,
                velocity = vel * 25,
                color = Color.White.ToVector4(),
                innerColor = Color.LightGray.ToVector4(),
                outerColor = Color.DarkGray.ToVector4(),
                timeLeft= 90,
                scale = new Vector2(MRand.NextFloat(0.4f, 1.3f))
            });
        }
        _progress = Timer / ScrewTime;
        var ease = EasingFunction.QuickOutSlowIn(_progress);
        var offset = Vector2.Lerp(Vector2.Zero, Projectile.velocity.SafeNormalize(Vector2.Zero) * ScrewDistance, ease);
        var pos = StartPosition + offset + Projectile.velocity.Resize(64);
        Projectile.Center = pos;
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        AI_OrientHand();
        Owner.moveToPosition = pos - Projectile.velocity.Resize(64);
    }

    private void AI_OrientHand()
    {
        float rotation = Projectile.rotation;
        Owner.ChangeDir(Projectile.direction);
      //  Projectile.spriteDirection = Owner.direction;
        if (Main.myPlayer == Projectile.owner)
        {
            Owner.direction = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;
        }

        //  Owner.GetModPlayer<SwingPlayerV2>().isSwinging = true;
        Owner.itemRotation = rotation * Owner.direction;
        Owner.itemTime = 64;
        Owner.itemAnimation = 64;
        // Set composite arm allows you to set the rotation of the arm and stretch of the front and back arms independently
        Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.ToRadians(135));// set arm position (90 degree offset since arm starts lowered)
    }

    public override bool PreDraw(ref Color lightColor)
    {
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.White, Color.Transparent, 0.12f);
        var drawer = Projectile.Drawer;
        Main.spriteBatch.Draw(drawer);
        return false;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        for (float i = 0; i < 2; i++)
        {
            float progress = i / 2f;
            float rot = progress * MathHelper.ToRadians(360);
            rot += Main.rand.NextFloat(-0.5f, 0.5f);
            Vector2 offset = rot.ToRotationVector2() * 24;
            var particle = FXUtil.GlowCircleLongBoom(target.Center,
                innerColor: Color.White,
                glowColor: Color.LightGray,
                outerGlowColor: Color.Black,
                baseSize: Main.rand.NextFloat(0.05f, 0.1f),
                duration: Main.rand.NextFloat(5, 10));
            particle.Rotation = rot + MathHelper.ToRadians(45);
            particle.VectorScale.X *= 2f;
        }
        FXUtil.ShakeCamera(target.Center, 1024, 4);
        FXUtil.GlowCircleBoom(target.Center,
            innerColor: Color.White,
            glowColor: Color.Black,
            outerGlowColor: Color.Black, duration: 12, baseSize: 0.24f);

        SoundStyle spearHit = AssetRegistry.Sounds.Melee.SpearHit1;
        spearHit.PitchVariance = 0.5f;
        SoundEngine.PlaySound(spearHit, Projectile.position);
    }


    float GetTrailWidth(float progress)
    {
        return MathHelper.SmoothStep(0, 256, progress);
    }
    
    Color GetTrailColor(float progress)
    {
        var ease = EasingFunction.QuickOutSlowIn(_progress);
        return Color.Lerp(Color.White, Color.Transparent, progress) * ease * 2;
    }

    void DrawCorkscrew(GraphicsDevice gDevice)
    {
        var offset = Projectile.velocity.Resize(182);
        var points = DrawUtilities.InterpolateBetweenPoints(Projectile.Center + offset, Projectile.Center - Projectile.velocity.Resize(384) + offset, 32);
        var shader = ShaderContent.GetInstance<BasicLaserAlphaShader>();
        shader.TransformMatrix = TrailDrawer.WorldViewPoint2;
        shader.LaserTexture = AssetReferences.Assets.LaserTextures.DrillTrail.Asset;
        TrailDrawer.Draw(points, GetTrailColor, GetTrailWidth, shader);
    }

    public void DrawToRenderTargets()
    {
        PixelationManager.QueuePrimitivesDrawAction(DrawCorkscrew, DrawLayer.OverPlayers);
    }
}

public class GutinierShockwave : ModProjectile
{
    ref float Timer => ref Projectile.ai[0];
    public override string Texture => ModType.NoTexture;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 256;
        Projectile.height = 256;
        Projectile.friendly = true;
        Projectile.tileCollide = false;
        Projectile.LocalHitOnce = true;
        Projectile.ignoreWater = true;
        Projectile.timeLeft = 30;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if (Timer == 1)
        {
            PixelPrimitiveCircleFactory.CreateGenericBoom(Projectile.Center, Color.White, Color.Transparent, 60, 256);
            var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, TriColorPalette.Moonly, new Vector2(5, 25));
            fac.particleCount *= 3;
            ParticleUtils.CreateSwirlingDustCircle(fac);

            for (var i = 0; i < 16; i++)
            {
                var pos = Projectile.Center;
                pos += MRand.NextVector2Circular(32, 32);

                var vel = -Vector2.UnitY * MRand.NextFloat(10, 30);
                vel = vel.RotatedByRandom(2.5f);
                var fx = FXUtil.GlowStretch(pos, vel);
                fx.VectorScale.X *= 1.5f;
            }

            var impactSound = AssetReferences.Assets.Sounds.Astalaiya.Asset with { PitchVariance = 0.6F };
            SoundEngine.PlaySound(impactSound, Projectile.position);
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }
}

public class GutinierDive : ModProjectile
{
    Player Owner => Main.player[Projectile.owner];
    ref float Timer => ref Projectile.ai[0];
    public override string Texture => ModContent.GetInstance<Gutinier>().Texture;

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(18);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 64;
        Projectile.height = 64;
        Projectile.friendly = true;
        Projectile.timeLeft = 600;
        Projectile.light = 0.8F;
        Projectile.penetrate = -1;
        Projectile.LocalPiercingImmunityTime = 30;
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        return false;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer == 1)
        {
            Projectile.velocity.Y = -12.2f;
        }
        if (Timer % 6 == 0)
        {
            PS.StabTriangle.Spawn(new()
            {
                position = Projectile.Center,
                velocity = Projectile.velocity.SafeNormalize(Vector2.Zero),
                timeLeft = 30,
                color = Color.White * 0.25f,
                rotation = Projectile.velocity.ToRotation(),
                scale = 1f
            });
        }

        if (Timer % 4 == 0)
        {
            var pos = Projectile.Center;
            pos += MRand.NextVector2Circular(36, 36);
            var vel = -Projectile.velocity.SafeNormalize(Vector2.Zero);
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = vel,
                color = Color.White.ToVector4(),
                innerColor = Color.LightGray.ToVector4(),
                outerColor = Color.DarkGray.ToVector4(),
            });
        }
        //grounded
        AI_OrientHand();
        Owner.moveToPosition = Projectile.Center;
        OffsetCameraModifier.FocusTargetOffset = new Vector2(0, 32);
        if (Owner.IsGrounded())
        {
            Projectile.Kill();
        }

        if (Projectile.velocity.Y < 15)
            Projectile.velocity.Y += 0.5f;
        Projectile.velocity.X = 0;
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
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

        //  Owner.GetModPlayer<SwingPlayerV2>().isSwinging = true;
        Owner.itemRotation = rotation * Owner.direction;
        Owner.itemTime = 2;
        Owner.itemAnimation = 2;
        // Set composite arm allows you to set the rotation of the arm and stretch of the front and back arms independently
        Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.ToRadians(135));// set arm position (90 degree offset since arm starts lowered)
    }

    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        if (this.OwnedByLocalClient())
        {
            var firer = ProjFirer.From<GutinierShockwave>(Projectile);
            firer.velocity = -Projectile.velocity.SafeNormalize(Vector2.Zero);
            firer.New();
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.White * 0.3f, Color.Transparent, 0.15f);
        var drawer = Projectile.Drawer;
        //drawer.rotation += MathHelper.PiOver4;
        Main.spriteBatch.Draw(drawer);

        var thrustArrowTex = AssetReferences.Assets.GlowMasks.ThrustArrow.Asset;
        var drawer2 = SpritebatchDrawer.FromTextureWhite(thrustArrowTex);
        drawer2.worldPosition = Projectile.Center;
        drawer2.rotation = Projectile.velocity.ToRotation();
        drawer2.color *= 0.66f;
        drawer2.scale *= new Vector2(1f, 0.5f);
        Main.spriteBatch.Draw(drawer2);
        return false;
    }
}

public class GutinierSlash : BaseSwingProjectileV2
{
    bool _thrust;
    bool _hit;
    float RecoilSpeed => 5.5f;
    float ThrustSpeed => 5;
    public override void DefineCombo()
    {
        base.DefineCombo();
        SoundStyle spearSlash1 = SoundRegistry.SpearSlash1;
        SoundStyle spearSlash2 = SoundRegistry.SpearSlash2;

        spearSlash1.PitchVariance = 0.25f;
        spearSlash2.PitchVariance = 0.25f;
        // SwingV2Helper.AddSpearSwingStyle(this);
        SlashTrailBuilder slashTrailBuilder = new SlashTrailBuilder();
        SlashTrailer slashTrailer = slashTrailBuilder.Instantiate();
        slashTrailer.TrailWidthFunction = GetTrailWidth;
        Trailer = slashTrailer;

        useBloom = true;
        bloom.innerBloomColor = Color.White;
        bloom.outerBloomColor = Color.DarkGray;
        bloom.bloomWidthFunction = GetBloomWidth;
        bloom.bloomColorFunction = GetBloomColor;
        Add(new SwordSwing
        {
            baseSwingTime = 20,
            swordMovementFunction = new Swings.CurlSwing
            {
                frequency = 6,
                swingRadians = 0.7f,
                xRange = 90
            },
            hitCount = 1,
            sound = spearSlash1,
        });
        Add(new SwordSwing
        {
            baseSwingTime = 20,
            swordMovementFunction = new Swings.CurlSwing
            {
                frequency = 6,
                swingRadians = 0.7f,
                xRange = 90
            },
            hitCount = 1,
            sound = spearSlash1,
        });

        Add(new ThrustSwing
        {
            Duration = 15,
            ThrowDistance = 60,
            Easing = (float lerpValue) => EasingFunction.QuadraticBump(lerpValue),
            Sound = spearSlash2
        });

        Add(new ThrustSwing
        {
            Duration = 15,
            ThrowDistance = 60,
            Easing = (float lerpValue) => EasingFunction.QuadraticBump(lerpValue),
            Sound = spearSlash2
        });


        Add(new ThrustSwing
        {
            Duration = 36,
            ThrowDistance = 120,
            Easing = (float lerpValue) => EasingFunction.QuadraticBump(lerpValue),
            Sound = spearSlash2
        });
        useAfterImage = true;
    }
    float GetTrailWidth(float ratio)
    {
        return MathHelper.SmoothStep(10, 0, ratio);
    }
    private float GetBloomWidth(float ratio)
    {
        return MathHelper.SmoothStep(32, 4, ratio) * 1.15f * MathHelper.Lerp(1f, 0f, EasingFunction.InExpo(Interpolant));
    }

    private Color GetBloomColor(float ratio)
    {
        Color blue = Color.Lerp(Color.Lerp(Color.White, Color.DarkGray, 0.5f), Color.DarkGray, ExtraMath.Osc(0f, 1f, speed: 4));
        return Color.Lerp(blue * 0.9f, Color.Black, ratio);
    }


    public override void AI()
    {
        base.AI();

        if (Timer == 1)
        {
            var downDp = Vector2.Dot(Vector2.UnitY, Projectile.velocity.SafeNormalize(Vector2.Zero));
            if (!Owner.IsGrounded() && downDp > 0.95F)
            {
                if (this.OwnedByLocalClient())
                {
                    var firer = ProjFirer.From<GutinierDive>(Projectile);
                    firer.velocity = Projectile.velocity;
                    firer.New();
                }
                Projectile.Kill();
            }
        }
        Vector2 swingDirection = Projectile.velocity.SafeNormalize(Vector2.Zero);
        swingDirection.Y = 0;
        if (EasingFunction.OutSine(Interpolant) > 0.15f && ComboIndex >= 2)
        {
            if (!_thrust)
            {
                Owner.velocity += swingDirection * ThrustSpeed;
                _thrust = true;
            }
        }
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        if (!_hit && ComboIndex >= 2)
        {
            var swingDirection = -Projectile.velocity.SafeNormalize(Vector2.Zero);
            var kbVelocity = swingDirection * RecoilSpeed;
            Owner.velocity += kbVelocity;
            _hit = true;
        }
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        base.ModifyHitNPC(target, ref modifiers);
        SoundStyle spearHit = SoundRegistry.SpearHit1;
        spearHit.PitchVariance = 0.5f;
        SoundEngine.PlaySound(spearHit, Projectile.position);
        if (IsFinishingSwing())
        {
            DamageHelper.PercentIncreasedamage(ref modifiers, 1f);
        }
    }
}

public class GutinierGustBlast : ModProjectile
{
    private Vector2[] _windPositions;
    private Vector2[] WindPositions
    {
        get
        {
            if (_windPositions == null)
            {
                _windPositions = new Vector2[60];
            }

            float maxRange = 128f;
            float ease = EasingFunction.QuadraticBump(Timer / 30f);
            float range = ease * maxRange;

            Vector2 start = Projectile.Center - Vector2.UnitX * range;
            Vector2 end = Projectile.Center + Vector2.UnitX * range;
            VectorMath.FillArr(_windPositions, start, end);
            return _windPositions;
        }
    }

    private ref float Timer => ref Projectile.ai[0];
    public override string Texture => TextureRegistry.EmptyTexture;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 64;
        Projectile.height = 64;
        Projectile.friendly = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 30;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        Player owner = Main.player[Projectile.owner];
        Projectile.Center = owner.Center;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        SoundStyle windHit = Main.rand.NextBool(2) ? AssetRegistry.Sounds.Magic.WindHit1 : AssetRegistry.Sounds.Magic.WindHit2;
        windHit.PitchVariance = 0.3f;
        SoundEngine.PlaySound(windHit, target.position);
    }

    private Color StripColors(float progressOnStrip)
    {
        return Color.Lerp(Color.Transparent, Color.LightGray, EasingFunction.QuadraticBump(progressOnStrip)) * 0.5f;
    }

    private float StripWidth(float progressOnStrip)
    {
        float baseWidth = 80;
        return MathHelper.SmoothStep(baseWidth, baseWidth, progressOnStrip);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        PixelationManager.QueuePrimitivesDrawAction(DrawPixelated);
        return false;
    }

    public void DrawPixelated(GraphicsDevice graphicsDevice)
    {
        var shader = MagicRadianceShader.Instance;
        shader.PrimaryTexture = TrailRegistry.GlowTrail;
        shader.NoiseTexture = TrailRegistry.CloudsSmall;
        shader.OutlineTexture = TrailRegistry.DottedTrailOutline;
        shader.PrimaryColor = Color.Lerp(Color.White, Color.LightGray, 0.5f);
        shader.NoiseColor = Color.LightGray;
        shader.OutlineColor = Color.Transparent;
        shader.BlendState = BlendState.Additive;
        shader.SamplerState = SamplerState.PointWrap;
        shader.Speed = 5.2f;
        shader.Distortion = 0.15f;
        shader.Power = 0.25f;

        //This just applis the shader changes
        TrailDrawer.Draw(Main.spriteBatch, WindPositions, StripColors, StripWidth, shader);
    }
}

public class GutinierSpearThrow : ScarletProjectile
{
    private ref float Timer => ref Projectile.ai[0];
    public override void SetDefaults()
    {
        base.SetDefaults();
        TrailCacheLength = 24;
        Projectile.width = 24;
        Projectile.height = 24;
        Projectile.penetrate = -1;
        Projectile.friendly = true;
        Projectile.extraUpdates = 1;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        Projectile.velocity *= 1.01f;
        Projectile.rotation = Projectile.velocity.ToRotation();
    }

    public override bool PreDraw(ref Color lightColor)
    {
        SpriteBatch spriteBatch = Main.spriteBatch;
        //Draw cool little trailing effect
        Texture2D zuiEffectTexture = ModContent.Request<Texture2D>(TextureRegistry.ZuiEffect).Value;
        Vector2 zuiEffectDrawOrigin = zuiEffectTexture.Size() / 2f;

        Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
        Vector2 drawOrigin = texture.Size() / 2f;
        //Cool little after image on the trail
        for (int i = 0; i < TrailCacheLength; i++)
        {
            Vector2 oldDrawCenter = OldCenterPos[i];
            oldDrawCenter -= Main.screenPosition;
            float oldRot = OldCenterRot[i];
            float completionRatio = i / (float)TrailCacheLength;

            Color afterImageColor = Color.Lerp(Color.White, Color.Transparent, completionRatio);
            afterImageColor *= 0.15f;
            afterImageColor.A = 0;

            float drawScale = MathHelper.SmoothStep(1f, 0f, completionRatio);
            drawScale *= 0.5f;
            spriteBatch.Draw(zuiEffectTexture, oldDrawCenter, null, afterImageColor, oldRot, zuiEffectDrawOrigin, drawScale, SpriteEffects.None, 0);

            spriteBatch.Draw(texture, oldDrawCenter, null, afterImageColor * 0.5f, oldRot, drawOrigin, 1f, SpriteEffects.None, 0);
        }


        Vector2 drawCenter = Projectile.Center - Main.screenPosition;
        drawCenter.Y += ExtraMath.Osc(0f, -4f, speed: 3);
        spriteBatch.Draw(texture, drawCenter, null, lightColor, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
        return false;
    }

    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        float num = 2f;
        for (float f = 0; f < num * 3; f++)
        {
            float progress = f / num * 3;
            float rot = progress * MathHelper.ToRadians(360);
            rot += Main.rand.NextFloat(-0.5f, 0.5f);
            Vector2 velocity = rot.ToRotationVector2() * Main.rand.NextFloat(4f, 25f);
            var particle = FXUtil.GlowStretch(Projectile.Center, velocity);
            particle.InnerColor = Color.White;
            particle.GlowColor = Color.LightGray;
            particle.OuterGlowColor = Color.Black;
            particle.Duration = Main.rand.NextFloat(12, 25);
            particle.BaseSize = Main.rand.NextFloat(0.09f, 0.18f);
            particle.VectorScale *= 0.25f;
        }
    }
}

