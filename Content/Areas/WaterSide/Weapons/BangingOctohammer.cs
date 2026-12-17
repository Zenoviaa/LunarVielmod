using Stellamod.Content.CommonMaterials;
using Stellamod.Core.Bases;
using Stellamod.Core.Effects.Trails;
using Stellamod.Core.Particles;
using Stellamod.Core.SwingSystem;
using Stellamod.Items;
using Stellamod.Trailing;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;


namespace Stellamod.Content.Areas.WaterSide.Weapons;

public class BangingOctohammer : BaseSwingItemV2
{
    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Items.BangingOctohammer.KEY;
    public override void SetDefaults2()
    {
        base.SetDefaults2();
        Item.damage = 16;
        Item.shoot = ModContent.ProjectileType<BangingOctohammerSwing>();
        staminaProjectileShoot = ModContent.ProjectileType<BangingOctoTentacle>();
        meleeWeaponType = MeleeWeaponType.Hammer;
        staminaCost = 1;
        staminaDamageMultiplier = 3;
    }

    public override void AddRecipes()
    {
        base.AddRecipes();
        this.RegisterBrew(mold: ModContent.ItemType<BlankSword>(), material: ModContent.ItemType<MusicalHarmonise>());
    }
}

public class OctoWave : ModProjectile
{
    ref float Timer => ref Projectile.ai[0];
    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Items.OctoWave.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 8;
        Projectile.SetTrailCacheLength(8);
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 96;
        Projectile.height = 96;
        Projectile.friendly = true;
        Projectile.LocalPiercingImmunityTime = 24;
        Projectile.ignoreWater = true;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if (Timer % 4 == 0)
        {
            Vector2 pos = Projectile.Center;
            pos += MRand.NextVector2Circular(32, 32);

            PS.HarmonicBubble.Spawn(new()
            {
                position = pos,
                color = Color.White * 0.7F,
                timeLeft = 45,
                scale = MRand.NextFloat(0.3f, 0.6f),
                velocity = new Vector2(0, -9.2f)
            });
        }

        if (Timer == 9)
        {
            var wave = AssetReferences.Assets.Sounds.Melee.OctoWave.Asset with { PitchVariance = 0.7f };
            SoundEngine.PlaySound(wave, Projectile.position);
        }
        if (Timer == 1)
        {
            var cast = AssetReferences.Assets.Sounds.UvilisCast.Asset with { PitchVariance = 0.6f };
            SoundEngine.PlaySound(cast, Projectile.position);
        }
        if (Timer % 2 == 0)
        {
            var pos = Projectile.Bottom;
            pos.X += MRand.NextFloat(-36, 36);
            var vel = new Vector2(0, -8);
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = vel,
                scale = new Vector2(MRand.NextFloat(0.6f, 1f)),
                color = Color.White.ToVector4(),
                innerColor = Color.SkyBlue.ToVector4(),
                outerColor = Color.DarkSeaGreen.ToVector4(),
                timeLeft = 45
            });
        }

        Projectile.velocity *= 0.96f;
        Projectile.frameCounter++;
        if (Projectile.frameCounter >= 4)
        {
            Projectile.frameCounter = 0;
            Projectile.frame++;
        }
        if (Timer >= 32)
        {
            Projectile.Kill();
        }
        Projectile.spriteDirection = Projectile.velocity.X < 0 ? -1 : 1;
    }
    public override bool PreDraw(ref Color lightColor)
    {
        var drawer = Projectile.Drawer;
        drawer.BottomCenterOrigin();
        drawer.worldPosition = Projectile.Bottom;
        Main.spriteBatch.Draw(drawer);

        drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.HarmonicCoralways.Items.OctoWaveLine.Asset);
        drawer.worldPosition = Projectile.Bottom;
        drawer.BottomCenterOrigin();
        drawer.color *= ExtraMath.Osc(0.5f, 1f, speed: 16);
        Main.spriteBatch.Draw(drawer);
        return false;
    }
}
public class BangingOctohammerSwing : BaseSwingProjectileV2
{
    bool _waveHit;
    private float _oldRot;
    private float _traveledRotation;
    private float _hitCount;
    private bool _hit;
    private bool _playSound;

    public override void DefineCombo()
    {
        base.DefineCombo();
        SlashTrailBuilder slashTrailBuilder = new SlashTrailBuilder();
        slashTrailBuilder.baseColor = new Color(247, 125, 152);
        slashTrailBuilder.windColor = Color.LightPink;
        slashTrailBuilder.lightColor = Color.White;
        slashTrailBuilder.colorFunction = GetTrailColor;
        slashTrailBuilder.widthFunction = GetTrailWidth;

        SlashTrailer slashTrailer = slashTrailBuilder.Instantiate();
        Trailer = slashTrailer;

        //Bloom
        useBloom = true;
        bloom.innerBloomColor = Color.White;
        bloom.outerBloomColor = new Color(238, 55, 163);
        bloom.bloomWidthFunction = GetBloomWidth;
        bloom.bloomColorFunction = GetBloomColor;

        SoundStyle hammerSlash1 = SoundRegistry.HeavySwordSlash1;
        hammerSlash1.PitchVariance = 0.2f;

        SoundStyle hammerSlash2 = SoundRegistry.HeavySwordSlash2;
        hammerSlash2.PitchVariance = 0.2f;

        Add(new OvalSwing
        {
            Duration = 66,
            SwingDegrees = 310,
            XSwingRadius = 54,
            YSwingRadius = 32,
            Easing = (float lerpValue) => Easing.InOutBack(lerpValue),
            Sound = hammerSlash1,
            HitCount = 2
        });


        Add(new OvalSwing
        {
            Duration = 66,
            SwingDegrees = 310,
            XSwingRadius = 54,
            YSwingRadius = 32,
            Easing = (float lerpValue) => Easing.InOutBack(lerpValue),
            Sound = hammerSlash1,
            HitCount = 2
        });

        Add(new OvalSwing
        {
            Duration = 90,
            SwingDegrees = 310,
            XSwingRadius = 64,
            YSwingRadius = 64,
            Easing = (float lerpValue) => Easing.InOutBack(lerpValue),
            Sound = hammerSlash1,
            HitCount = 2
        });

        useAfterImage = true;
        hitStopTime = 4 * EXTRA_UPDATE_COUNT;
    }

    private Color GetTrailColor(float completionRatio)
    {
        return Color.Lerp(Color.White, Color.DarkGray, EasingFunction.InCirc(completionRatio)) * MathHelper.Lerp(0f, 1f, EasingFunction.InCirc(completionRatio));
    }
    private float GetBloomWidth(float ratio)
    {
        return MathHelper.SmoothStep(8, 64, ratio) * 1.5f * MathHelper.SmoothStep(1f, 0f, EasingFunction.InExpo(Interpolant));
    }
    private Color GetBloomColor(float ratio)
    {
        return Color.Lerp(Color.Aqua * 0.9f, Color.Transparent, EasingFunction.InExpo(ratio)) * 0.3f;
    }

    private float GetTrailWidth(float interpolant)
    {
        return EasingFunction.QuadraticBump(interpolant) * 14;
    }

    public override void AI()
    {
        base.AI();
        if (!_playSound && Interpolant >= 0.5f)
        {
            SoundStyle swingSound = AssetReferences.Assets.Sounds.Melee.OctoSwing.Asset with { PitchVariance = 0.4f };
            SoundEngine.PlaySound(swingSound, Projectile.position);
            _playSound = true;
        }

        if (_hit)
        {
            Projectile.damage = Owner.HeldItem.OriginalDamage;
        }
        outlineColor = Color.Lerp(Color.LightSeaGreen, Color.White, ExtraMath.Osc(0f, 1f, speed: 6));

        _traveledRotation += MathF.Abs(Projectile.rotation - _oldRot);
        _oldRot = Projectile.rotation;

        if (_traveledRotation > 0.12f)
        {
            _traveledRotation = 0f;
            int index = (int)(Interpolant * swingTrailCache.Length) % swingTrailCache.Length;
            Vector2 spawnPos = swingTrailCache[index];

            index = (int)(Interpolant * swingTrailCache.Length) % swingTrailCache.Length;
            int nextIndex = index + 4;
            nextIndex %= swingTrailCache.Length;

            spawnPos = swingTrailCache[index];
            Vector2 spawnPos2 = swingTrailCache[nextIndex];
            Vector2 spawnVelocity = spawnPos2 - spawnPos;
            spawnVelocity = spawnVelocity.SafeNormalize(Vector2.Zero);
            spawnVelocity *= 4;

            if (MRand.NextBool(2))
            {
                PS.SwirlingFlameDust.Spawn(BitDustFactory.SlowingOverTime with
                {
                    position = spawnPos2,
                    velocity = spawnVelocity,
                    color = Color.White.ToVector4(),
                    innerColor = Color.SkyBlue.ToVector4(),
                    outerColor = Color.DarkSeaGreen.ToVector4(),
                    scale = new Vector2(MRand.NextFloat(0.15f, 0.3f)),
                    timeLeft = 45
                });
            }
        }

        growScale = MathHelper.Lerp(0f, 0.3f, EasingFunction.QuadraticBump(Interpolant));
    }

    void MakeWave(Vector2 vel, Vector2 pos)
    {
        pos.Y -= 26;
        if (this.OwnedByLocalClient())
        {
            var firer = ProjFirer.From<OctoWave>(Projectile);
            firer.velocity = vel;
            firer.position = pos;
            firer.New();
        }
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        float pitch = MathHelper.Clamp(_hitCount * 0.05f, 0f, 1f);
        SoundStyle smashSound = MRand.NextBool(2) ? SoundRegistry.HammerHit1 : SoundRegistry.HammerHit2;
        smashSound.PitchVariance = 0.3f;
        SoundEngine.PlaySound(smashSound, Projectile.position);

        if (_hitCount < 4 && IsFinishingSwing())
        {
            Bounce(8);
        } 
        else if (_hitCount < 1 && !IsFinishingSwing())
        {
            Bounce(8);
        }
        if (!_waveHit && IsFinishingSwing() && _hitCount >= 4)
        {
            MakeWave(Vector2.UnitX * 15, target.Bottom);
            MakeWave(-Vector2.UnitX * 15, target.Bottom);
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
            var fx = FXUtil.GlowCircleBoom(target.Center,
                innerColor: Color.White,
                glowColor: Color.Black,
                outerGlowColor: Color.Black, duration: 12, baseSize: 0.24f);
            fx.Scale *= 1.2f;
            _waveHit = true;
        }
        _hitCount++;
        base.OnHitNPC(target, hit, damageDone);

        if (!_hit)
        {


            FXUtil.ShakeCamera(target.Center, 1024, 12);
            FXUtil.PunchCamera(target.Center, Projectile.velocity, 0.5f, 2, 15);
            _hit = true;
        }
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        base.ModifyHitNPC(target, ref modifiers);
        if (!_hit)
        {
            modifiers.Knockback *= 0.5f;
        }
        else
        {
            modifiers.Knockback *= 2;
        }

        if (IsFinishingSwing())
        {
            modifiers.FinalDamage += 0.15f;
        }
    }
}

public class BangingOctoTentacleNPC : GlobalNPC
{

    public static int OctoGrabType
    {
        get
        {
            if (field == 0)
            {
                field = ModContent.BuffType<OctoGrab>();
            }
            return field;
        }
    }
    public override bool PreAI(NPC npc)
    {
        if (npc.HasBuff(OctoGrabType))
            return false;
        return base.PreAI(npc);
    }
}

public class OctoGrab : ModBuff
{
    public override string Texture => AssetReferences.Assets.Textures.Buffs.OctoGrab.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.debuff[Type] = true;
    }

    public override void Update(NPC npc, ref int buffIndex)
    {
        base.Update(npc, ref buffIndex);
        var pos = npc.RandomPositionInNPCRect();
        PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
        {
            position = pos,
            velocity = new Vector2(0, -3),
            color = Color.White.ToVector4(),
            innerColor = Color.DarkGray.ToVector4(),
            outerColor = Color.DarkBlue.ToVector4(),
            scale = new Vector2(MRand.NextFloat(0.5f, 0.9f)),
            timeLeft = 30
        });
    }
}


public class BangingOctoTentacle : ModProjectile
{
    bool _playedSound;
    Vector2 _startPosition;
    Vector2 _endPosition;
    ref float Timer => ref Projectile.ai[0];
    int Target
    {
        get => (int)Projectile.ai[1];
        set => Projectile.ai[1] = value;
    }
    int OctoGrabType
    {
        get
        {
            if (field == 0)
            {
                field = ModContent.BuffType<OctoGrab>();
            }
            return field;
        }
    }

    ref float GrabTime => ref Projectile.ai[2];
    float TravelSpeed => 8;

    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Items.OctoTentacle.KEY;
    public override void SendExtraAI(BinaryWriter writer)
    {

        base.SendExtraAI(writer);
        writer.WriteVector2(_startPosition);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _startPosition = reader.ReadVector2();
    }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 4;
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.tileCollide = false;
        Projectile.friendly = true;
        Projectile.LocalHitOnce = true;
        Projectile.penetrate = -1;
        Projectile.ignoreWater = true;

    }
    public override void OnSpawn(IEntitySource source)
    {
        base.OnSpawn(source);
        var npc = NPCHelper.FindClosestNPC(Main.MouseWorld, 2048);
        _startPosition = Projectile.Center;
        if (npc != null)
        {
            Target = npc.whoAmI;
            _endPosition = npc.Center;
            GrabTime = Vector2.Distance(_startPosition, _endPosition) / TravelSpeed;

        }

    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if (GrabTime <= 3)
        {
            Projectile.Kill();
        }


        var progress = Timer / GrabTime;
        if (!_playedSound && progress >= 0.4f)
        {
            var snd = AssetReferences.Assets.Sounds.BubbleIn.Asset with { PitchVariance = 0.4f };
            SoundEngine.PlaySound(snd, Projectile.Center);
            var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, TriColorPalette.Moonly, new Vector2(5, 24));
            ParticleUtils.CreateSwirlingDustCircle(fac);
            _playedSound = true;
        }

        if (progress >= 0.4f)
        {
            var target = Main.npc[Target];
            if (!target.active)
            {
                Projectile.Kill();
            }
            else
            {
                target.AddBuff(OctoGrabType, 4);
                target.Center = Projectile.Center;
                target.velocity = Vector2.Zero;
            }
        }

        if(progress >= 0.96f)
        {
            Projectile.Kill();
        }
        var pos = Vector2.Lerp(_startPosition, _endPosition, EasingFunction.QuadraticBump(progress) * EasingFunction.InOutCubic(progress / 0.5f));
        Projectile.Center = pos;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        var dist = Vector2.Distance(_startPosition, Projectile.Center);
        var rot = (_endPosition - _startPosition).ToRotation();
        var steps = dist / 24f;
        var sI = (int)steps;
        var sb = Main.spriteBatch;
        var fc = Main.projFrames[Type];
        for (var s = sI - 1; s >= 0; s--)
        {
            var ratio = s / steps;
            var pos = Vector2.Lerp(_startPosition, Projectile.Center, ratio);
            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(TextureAssets.Projectile[Type], pos);
            drawer.rotation = rot;
            drawer.VerticalFrame(2, fc);
            drawer.LeftCenterOrigin();
            if (s == sI - 1)
            {
                drawer.VerticalFrame(3, fc);
            }
            drawer.color = Color.LightGreen * ExtraMath.Osc(0.5f, 1f, speed: 3, s);
            sb.Draw(drawer);
        }

        for (var s = sI - 1; s >= 0; s--)
        {
            var ratio = s / steps;
            var pos = Vector2.Lerp(_startPosition, Projectile.Center, ratio);
            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(TextureAssets.Projectile[Type], pos);
            drawer.rotation = rot;
            drawer.VerticalFrame(0, fc);
            drawer.LeftCenterOrigin();
            if (s == sI - 1)
            {
                drawer.VerticalFrame(1, fc);
            }
            sb.Draw(drawer);
        }

        return false;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        for (var i = 0; i < 2; i++)
        {
            Vector2 pos = Projectile.Center;
            pos += MRand.NextVector2Circular(32, 32);

            PS.HarmonicBubble.Spawn(new()
            {
                position = pos,
                color = Color.White * 0.7F,
                timeLeft = 80,
                scale = MRand.NextFloat(0.3f, 0.6f),
                velocity = new Vector2(0, -9.2f)
            });
        }
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        var death = AssetReferences.Assets.Sounds.BloodletCast1.Asset with { PitchVariance = 0.5f };
        SoundEngine.PlaySound(death, Projectile.position);
        for (var i = 0; i < 12; i++)
        {
            Vector2 pos = Projectile.Center;
            pos += MRand.NextVector2Circular(32, 32);
            Vector2 vel = MRand.NextVector2Circular(6, 6);
            PS.HarmonicBubble.Spawn(new()
            {
                position = pos,
                color = Color.White * 0.7F,
                timeLeft = 55,
                scale = MRand.NextFloat(0.3f, 0.6f),
                velocity = vel
            });
        }
    }
}

