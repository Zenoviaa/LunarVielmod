using ReLogic.Content;
using Stellamod.Assets;
using Stellamod.Content.Special.DeadRomancesExcalibur;
using Stellamod.Core.Bases;
using Stellamod.Core.Effects.Trails;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using Stellamod.Core.StaminaSystem;
using Stellamod.Core.SwingSystem;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;


namespace Stellamod.Content.Patreon;


public class DarkBloodSwitchSword : BaseSwingItemV2
{
    public override string Texture => AssetReferences.Assets.Textures.Patreon.DarkBloodSword.KEY;
    public override void SetDefaults2()
    {
        base.SetDefaults2();
        Item.damage = 10;
        Item.shoot = ModContent.ProjectileType<DarkBloodSlash>();
        staminaProjectileShoot = ModContent.ProjectileType<DarkBloodBind>();
        meleeWeaponType = MeleeWeaponType.Sword;
    }
}

public class DarkBloodPlayer : ModPlayer
{
    //So what does the dark blood player do?
    //It's simple, while you have the sword in hand, your life regen should slowly tick down.
    public int DarkBloodSwitchType
    {
        get
        {
            if (field == 0)
                field = ModContent.ProjectileType<DarkBloodSlash>();
            return field;
        }
    }
    public int DarkBloodItemType
    {
        get
        {
            if (field == 0)
                field = ModContent.ItemType<DarkBloodSwitchSword>();
            return field;
        }
    }
    public int DarkBloodDrainingType
    {
        get
        {
            if (field == 0)
                field = ModContent.BuffType<DarkDraining>();
            return field;
        }
    }

    public bool lifedrain;
    public float ChargeProgress => StoredCharge / MaxCharge;
    public float MaxCharge => 15;
    public float StoredCharge;
    public int TimePerCharge => 20;
    public int ConsumeStoredTime()
    {
        var time = StoredCharge * TimePerCharge;
        StoredCharge = 0;
        return (int)time;
    }

    public void Charge(Vector2 startPos, float amount)
    {
        bool canMaxChargeEffect = StoredCharge < MaxCharge;
        StoredCharge += amount;
        if (StoredCharge >= MaxCharge)
        {
            if (canMaxChargeEffect)
            {
                SoundStyle chargeSound = new SoundStyle("Stellamod/Assets/Sounds/SingularityFragment_Shot") with { PitchVariance = 0.3f };
                SoundEngine.PlaySound(chargeSound, startPos);
                FXUtil.GlowCircleBoom(startPos, Color.Red, Color.DarkRed, Color.Black, duration: 30, baseSize: 0.2f);
            }
            StoredCharge = MaxCharge;
        }
        for(var n = 0; n < 4; n++)
        {
            var pos = startPos;
            pos += Rnd.NextVector2Circular(64, 64);
            var vel = (Player.Center - pos);
            vel *= 0.05f;
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = vel,
                color = Color.Red.ToVector4(),
                innerColor = Color.IndianRed.ToVector4(),
                outerColor = Color.DarkRed.ToVector4(),
                scale = new Vector2(Rnd.NextFloat(0.15f, 0.5f)),
                timeLeft = 64
            });
        }
        for (var n = 0; n < 4; n++)
        {
            var pos = startPos;
            pos += Rnd.NextVector2Circular(64, 64);
            var vel = (Player.Center - pos);
            vel *= 0.05f;
            ParticleUtils.ElementalMagic.CreateDarkBloodParticle(pos, vel, 0.3f);
        }
    }

    public override void ResetEffects()
    {
        base.ResetEffects();
        lifedrain = false;
    }
    public override void PostUpdateEquips()
    {
        base.PostUpdateEquips();
        MakeLifeRegenBad();
    }

    void MakeLifeRegenBad()
    {
        if (Player.HeldItem.type == DarkBloodItemType)
        {
            Player.AddBuff(DarkBloodDrainingType, 2);
        }


    }
    public override void UpdateBadLifeRegen()
    {
        base.UpdateBadLifeRegen();
        if (lifedrain)
        {
            Player.lifeRegen = 0;
            Player.lifeRegenTime = 0;
            Player.lifeRegen -= 5;
        }
    }

}

public class DarkDraining : ModBuff
{
    public override string Texture => AssetReferences.Assets.Textures.Patreon.DarkDraining.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.debuff[Type] = true;
    }
    public override void Update(Player player, ref int buffIndex)
    {
        base.Update(player, ref buffIndex);
        player.GetModPlayer<DarkBloodPlayer>().lifedrain = true;

        if (Rnd.NextBool(16))
        {
            var pos = player.position;
            pos.X += Rnd.NextFloat(0, player.width);
            pos.Y += Rnd.NextFloat(0, player.height);
            var vel = new Vector2(0, 1);
            ParticleUtils.ElementalMagic.CreateDarkBloodParticle(pos, vel, 0.3f);
        }
    }
}

public class DarkBloodied : ModBuff
{
    public override string Texture => AssetReferences.Assets.Textures.Patreon.DarkBloodied.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.debuff[Type] = true;
    }
    public override void Update(Player player, ref int buffIndex)
    {
        base.Update(player, ref buffIndex);
    }
}
public class DarkBloodBind : ModProjectile
{
    public override string Texture => AssetReferences.Assets.Textures.Patreon.DarkBloodSwordMark.KEY;
    ref float Timer => ref Projectile.ai[0];
    float BindingTime => 60;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.friendly = false;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.light = 0.7f;

    }
    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    void CreateUpwardBloodParticle()
    {
        var pos = Projectile.Top;
        pos.X += Rnd.NextFloat(-32, 32);
        var vel = new Vector2(0, -1);
        ParticleUtils.ElementalMagic.CreateDarkBloodParticle(pos, vel, Rnd.NextFloat(0.5f, 1f));
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer == 1)
        {
            var player = Projectile.PlayerOwner;
            var darkBloodPlayer = player.GetModPlayer<DarkBloodPlayer>();
            var timeLeft = darkBloodPlayer.ConsumeStoredTime();
            player.AddBuff(ModContent.BuffType<DarkBloodied>(), timeLeft);
            SoundStyle rageSound = AssetReferences.Assets.Sounds.DMHeart_Spawn.Asset;// new SoundStyle("Stellamod/Assets/Sounds/DMHeart__Spawn");
            rageSound.Volume = 0.4f;
            SoundEngine.PlaySound(rageSound, player.position);
            FXUtil.ShakeCamera(player.position, 1024, 8);
            if(Main.myPlayer == Projectile.owner)
            {
                ModContent.GetInstance<ScreenShaderSystem>().TintScreen(Color.Red, 0.2f, 15);
            }
        
        }
        if (Timer % 2 == 0)
        {
            CreateUpwardBloodParticle();
        }
        Projectile.Center = Projectile.PlayerOwner.Top;
        if (Timer >= BindingTime)
        {
            Projectile.active = false;
        }
    }

    void DrawBind(SpriteBatch sb, Vector2 sp)
    {
        var drawer = Projectile.Drawer;
        var ease = EasingFunction.OutExpo(Timer / BindingTime);
        var inScale = Vector2.Lerp(new Vector2(3f), Vector2.One, ease);
        drawer.scale = inScale;
        drawer.color = Color.Lerp(Color.Transparent, Color.White, ease);
        drawer.color *= MathHelper.Lerp(1f, 0f, EasingFunction.InExpo(Timer / BindingTime)) * 0.85f;

        sb.Draw(drawer);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        PixelationManager.QueueSpritebatchDrawAction(DrawBind, DrawLayer.OverPlayers);

        return false;
    }
}
public class DarkBloodWave : ModProjectile
{
    public override string Texture => AssetReferences.Assets.Textures.Patreon.DarkBloodWave.KEY;
    ref float Timer => ref Projectile.ai[0];
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(64);
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 64;
        Projectile.height = 64;
        Projectile.friendly = true;
        Projectile.LocalHitOnce = true;
        Projectile.light = 0.5f;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;
        Projectile.timeLeft = 90;
        Projectile.extraUpdates = 3;
    }

    public override void AI()
    {

        base.AI();
        Timer++;
        Projectile.rotation = Projectile.velocity.ToRotation();
        }
    void DrawWaterTrail(GraphicsDevice gDevice)
    {
        Color GetTrailColor(float ratio)
        {
            return Color.Lerp(Color.DarkRed, Color.Red, ratio) * EasingFunction.QuadraticBump(ratio) * MathHelper.Lerp(1f, 0f, Timer / 90F);
        }

        float GetTrailWidth(float ratio)
        {
            return MathHelper.SmoothStep(90, 65, ratio);
        }

        var pass = AssetReferences.Assets.Effects.ElementalEnchanter.EnchantedUvilisTrail.CreateCreatePixelPass();
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.distortionStrength = 0.035f;
        pass.Parameters.screenSize = new Vector2(Main.screenWidth, Main.screenHeight);
        pass.Parameters.trailTex = new()
        {
            Texture = AssetReferences.Assets.GlowMasks.UvilisTrail.Asset.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Parameters.noiseTex = new()
        {
            Texture = AssetReferences.Assets.Noise.PerlinBlurred.Asset.Value,
            Sampler = SamplerState.PointWrap
        };

        pass.Apply();
        TrailDrawer.Draw(Projectile.oldPos, GetTrailColor, GetTrailWidth, pass.Shader, Projectile.Size * 0.5f);
    }
    void DrawWave(SpriteBatch sb, Vector2 sp)
    {
        var pass = AssetReferences.Assets.Effects.ElementalEnchanter.UvilisWavey.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;

        pass.Apply();
        var alpha = MathHelper.Lerp(1f, 0f, EasingFunction.InOutSine(Timer / 80F));
        using (sb.Ctx(sb.Parameters with { effect = pass.Shader }))
        {
            DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.DarkViolet, Color.Transparent, alpha * 0.125f);
            DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.SkyBlue, Color.Transparent, alpha * 0.25f);
            var drawer = Projectile.Drawer;
            drawer.color = Color.White;
            drawer.color *= alpha;
            var scale2 = Vector2.Lerp(new Vector2(1f, 1f), new Vector2(2f, 0.25f), (Projectile.velocity.Length() / 15F));
            drawer.scale *= scale2;
            Main.spriteBatch.Draw(drawer);
        }

    }

    public override bool PreDraw(ref Color lightColor)
    {
        PixelationManager.QueuePrimitivesDrawAction(DrawWaterTrail, DrawLayer.OverNPCsAdditive);
        PixelationManager.QueueSpritebatchDrawAction(DrawWave, DrawLayer.OverNPCsAdditive);
        return false;
        //return base.PreDraw(ref lightColor);
    }
    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        var player = Projectile.PlayerOwner;
        player.Heal(2);
        FXUtil.GlowCircleBoom(target.Center, Color.Red, Color.DarkRed, Color.Black, 25);
        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(target.Center, TriColorPalette.Bloody, new Vector2(3, 14));
        ParticleUtils.CreateSwirlingDustCircle(fac);
        for (var i = 0; i < 16; i++)
        {
            var pos = target.Center;
            var vel = Rnd.NextVector2Circular(8, 8);
            ParticleUtils.ElementalMagic.CreateDarkBloodParticle(pos, vel, 0.6f);
        }
    }
}

public class DarkBloodSlash : BaseSwingProjectileV2
{
    bool _fired;
    float _oldRot;
    float _traveledRotation;
    float _flashTimer;
    public override void DefineCombo()
    {
        base.DefineCombo();
        var slash1 = AssetReferences.Assets.Sounds.Melee.SlashMetal1.Asset with { PitchVariance = 0.4f, Volume= 0.25f };
        var slash2 = AssetReferences.Assets.Sounds.Melee.SlashMetal2.Asset with { PitchVariance = 0.4f, Volume = 0.25f };
        var slash3 = AssetReferences.Assets.Sounds.Melee.SlashMetal3.Asset with { PitchVariance = 0.4f, Volume = 0.46f };
        var speedMult = 1f;
        if (IsCharged)
            speedMult *= 0.35f;
        for(var n = 0; n < 6; n++)
        {

            Add(new OvalSwing
            {
                Duration = 12 * speedMult,
                XSwingRadius = 80,
                YSwingRadius = 45,
                SwingDegrees = 135,
                Easing = EasingFunction.SwordSwingAnticipationLarge,
                Sound = n % 2 == 0 ? slash1 : slash2,
            });
        }

        Add(new OvalSwing
        {
            Duration = 33 * speedMult,
            XSwingRadius = 80,
            YSwingRadius = 45,
            SwingDegrees = 270,
            Easing = EasingFunction.SwordSwingAnticipationLarge,
            Sound = slash1,
        });

        Add(new OvalSwing
        {
            Duration = 33 * speedMult,
            XSwingRadius = 80,
            YSwingRadius = 45,
            SwingDegrees = 270,
            Easing = EasingFunction.SwordSwingAnticipationLarge,
            Sound = slash2,
        });
        if (!IsCharged)
        {
            Add(new OvalSwing
            {
                Duration = 54 * speedMult,
                XSwingRadius = 80,
                YSwingRadius = 80,
                SwingDegrees = 360,
                Easing = EasingFunction.SwordSwingAnticipationLarge,
                Sound = slash3,
            });
        }
  


        //swordBeamLength = 180;
        bigTrailAlpha = 0.16f;
        hitStopTime = 4 * EXTRA_UPDATE_COUNT;
        var trailer = BuildBladeSlashesTrailer();
        Trailer = trailer;
        useAfterImage = true;
        outlineColor = Color.DarkRed;
    }


    public SlashTrailer BuildBladeSlashesTrailer()
    {
        float GetTrailWidth(float interpolant)
        {
            if (EasedInterpolant < 0.2f)
                return 0;
            float w = ComboIndex > 1 ? 0.35f : 1f;
            return MathHelper.SmoothStep(0, 64, interpolant) * MathHelper.SmoothStep(1f, 0f, EasingFunction.InQuad(Interpolant));
        }
        Color GetTrailColor(float interpolant)
        {
            float ratio = _flashTimer / 120f;
            ratio = 1f - ratio;
            Color lerp1 = Color.Lerp(Color.White, Color.DarkGray, interpolant);
            Color lerp2 = Color.Lerp(Color.Transparent, lerp1, interpolant);
            return Color.Lerp(lerp2, Color.Black, 0.75f * ratio);
        }
        SlashEffect slashEffect = new SlashEffect();
        slashEffect.BaseColor = Color.DarkGray;
        slashEffect.HighlightColor = Color.DarkRed;
        slashEffect.RimHighlightColor = Color.DarkRed;
        slashEffect.WindColor = Color.Black;
        slashEffect.BlendState = BlendState.Additive;
        slashEffect.WindTexture = AssetReferences.Assets.Textures.Patreon.DarkBloodTrail.Asset.Value;
        slashEffect.TrailTexture = AssetReferences.Assets.Textures.Patreon.DarkBloodTrail.Asset.Value;
        slashEffect.RimHighlightTexture = AssetReferences.Assets.Textures.Patreon.DarkBloodTrail.Asset.Value;
        slashEffect.HighlightTexture = AssetReferences.Assets.Textures.Patreon.DarkBloodTrail.Asset.Value;

        SlashTrailer bladeSlashes = new SlashTrailer();
        bladeSlashes.Shader = slashEffect;
        bladeSlashes.TrailWidthFunction = GetTrailWidth;
        bladeSlashes.TrailColorFunction = GetTrailColor;
        return bladeSlashes;
    }
    public override Asset<Texture2D> RequestHologramTexture()
    {
        return AssetReferences.Assets.Textures.Patreon.DarkBloodSwordExtender.Asset;
    }

    bool IsCharged => Owner.HasBuff<DarkBloodied>();
    public override void AI()
    {
        base.AI();
        if(this.OwnedByLocalClient() && !_fired && EasedInterpolant >= 0.3f && IsCharged)
        {
            var firer = ProjFirer.From<DarkBloodWave>(Projectile);
            firer.position = Owner.Center;
            firer.velocity = Projectile.velocity.Resize(12);
            firer.New();
            _fired = true;
        }
        if (IsCharged)
        {
            Owner.GetModPlayer<StaminaNDashPlayer>().noRecharge = true;
        }
        growScale = EasingFunction.QuadraticBump(EasedInterpolant) * 0.2f;
        if (_flashTimer > 0)
            _flashTimer--;
        glowAfterImageColor = Color.Red * (0.12f + 0.15f * Owner.GetModPlayer<DarkBloodPlayer>().ChargeProgress);
        _traveledRotation += MathF.Abs(Projectile.rotation - _oldRot);
        _oldRot = Projectile.rotation;


        if (_traveledRotation > 0.1f)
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
            spawnVelocity *= 24;

            if (Main.rand.NextBool(2))
            {
                Color color = new Color(41, 43, 66);
                PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
                {
                    position = spawnPos,
                    velocity = spawnVelocity,
                    color = Color.Red.ToVector4(),
                    innerColor = Color.IndianRed.ToVector4(),
                    outerColor = Color.DarkRed.ToVector4(),
                    scale = new Vector2(Rnd.NextFloat(0.15f, 0.5f)),
                    timeLeft = 64
                });
            }


 


        }
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        _flashTimer = 120;
        if (!IsCharged)
        {
            DarkBloodPlayer darkBloodPlayer = Owner.GetModPlayer<DarkBloodPlayer>();
            darkBloodPlayer.Charge(target.Center, 1);
            for (var n = 0; n < 4; n++)
            {
                var pos = target.Center;
                pos += Rnd.NextVector2Circular(64, 64);
                var vel = Projectile.velocity.RotatedByRandom(0.8F);
                vel *= 0.05f;
                ParticleUtils.ElementalMagic.CreateDarkBloodParticle(pos, vel, 0.48f);
            }

        }

        int Sound = Main.rand.Next(1, 3);
        SoundStyle s;
        if (Sound == 1)
        {
            s = new SoundStyle("Stellamod/Assets/Sounds/CleanestCleaver1");
        }
        else
        {
            s = new SoundStyle("Stellamod/Assets/Sounds/CleanestCleaver2");
        }
        s = s with { PitchVariance = 0.8F, Volume = 0.12F };
        SoundEngine.PlaySound(s, Projectile.position);

        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(target.Center, Projectile.velocity, TriColorPalette.Bloody, new Vector2(5, 15));
        ParticleUtils.CreateSwirlingDustBurst(fac);
    }

    public override void RenderSwingTrail(ref Color lightColor, Vector2[] points)
    {
        base.RenderSwingTrail(ref lightColor, points);
    }


    public override void PostDrawSword(Vector2 position, Rectangle srcRect, Color drawColor, float rotation, Vector2 origin, Vector2 drawScale, SpriteEffects spriteEffect, float layerDepth)
    {
        base.PostDrawSword(position, srcRect, drawColor, rotation, origin, drawScale, spriteEffect, layerDepth);
        void DrawFlash()
        {
            if (_flashTimer <= 0)
            {
                return;
            }

            Texture2D texture = AssetReferences.Assets.Textures.Patreon.DarkBloodSwordGlow.Asset.Value;
            float ratio = _flashTimer / 120f;

            float ease = EasingFunction.InOutSine(ratio);
            drawColor = Color.Lerp(Color.Transparent, Color.Red, ease) * ExtraMath.Osc(0.85f, 1f, speed: 16);
            drawColor.A = 0;
            SpriteBatch spriteBatch = Main.spriteBatch;
            spriteBatch.Draw(texture, position,
                srcRect, drawColor, rotation, origin, drawScale, spriteEffect, 0);
        }
        void DrawGlow()
        {
            var charge = Owner.GetModPlayer<DarkBloodPlayer>().ChargeProgress;
            Texture2D texture = AssetReferences.Assets.Textures.Patreon.DarkBloodSwordGlow.Asset.Value;
 

            float ease = EasingFunction.InOutSine(charge);
            drawColor = Color.Lerp(Color.Transparent, Color.Red, ease) * ExtraMath.Osc(0.85f, 1f, speed: 16);
            drawColor.A = 0;
            SpriteBatch spriteBatch = Main.spriteBatch;
            spriteBatch.Draw(texture, position,
                srcRect, drawColor, rotation, origin, drawScale, spriteEffect, 0);
            spriteBatch.Draw(texture, position,
    srcRect, drawColor * 0.3f, rotation, origin, drawScale * ExtraMath.Osc(1.1f, 1.25f, speed: 6), spriteEffect, 0);

            if(charge >= 1f)
            {
                texture = AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset.Value;
                var drawer = SpritebatchDrawer.FromTextureWhite(texture);
                drawer.worldPosition = Projectile.Center;
                drawer.color = Color.Red * 0.25f;
                drawer.color.A = 0;
                drawer.scale *= ExtraMath.Osc(0.6f, 1f, speed: 16);
                spriteBatch.Draw(drawer);
     
            }
        }
        DrawGlow();
        DrawFlash();
        
    }
}