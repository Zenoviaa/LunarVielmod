using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using Stellamod.Effects.RoyalMagic;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi.Projectiles;

public class NiiviFairy : ModProjectile,
    IDrawToRenderTarget
{
    enum AIState
    {
        Zap,
        SlowDown,

    }
    public override string Texture => AssetReferences.Assets.Textures.Illuria.NPCs.PrismFairy.KEY;
    ref float Timer => ref Projectile.ai[0];
    AIState State
    {
        get => (AIState)Projectile.ai[1];
        set => Projectile.ai[1] = (float)value;
    }

    ref float ZapCount => ref Projectile.ai[2];
    float SlowDownTime => 70;
    float ZapTime => 30F;
    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(8);
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = Projectile.height = 24;
        Projectile.hostile = true;
        Projectile.timeLeft = 360;
        Projectile.light = 0.6f;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;
    }
    public override void AI()
    {
        base.AI();

        switch (State)
        {
            case AIState.Zap:
                AI_Zap();
                break;
            case AIState.SlowDown:
                AI_SlowDown();
                break;
        }
    }

    void SwitchState(AIState state)
    {
        State = state;
        Timer = 0;
        Projectile.netUpdate = true;
    }
    void AI_Zap()
    {
        Timer++;
        if (Timer == 1)
        {
            ZapCount++;
        }
        if (Timer >= ZapTime)
        {
            SwitchState(AIState.SlowDown);
        }
    }
    void AI_SlowDown()
    {
        Timer++;
        Projectile.velocity *= 0.96F;
        Projectile.rotation = Projectile.velocity.X * 0.05f;
        if (Timer >= SlowDownTime)
        {
            SwitchState(AIState.Zap);
        }
    }
    public override void OnHitPlayer(Player target, Player.HurtInfo info)
    {
        base.OnHitPlayer(target, info);
    }
    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
    }
    public void DrawToRenderTargets()
    {

    }
}
public class NiiviPrisblastBreath : ModProjectile,
    IDrawToRenderTarget
{
    Vector2 _hitPoint;
    ref float Style => ref Projectile.ai[0];

    float Timer;
    NPC Parent => Main.npc[(int)Projectile.ai[1]];
    ref float LifeTime => ref Projectile.ai[2];
    float ContrastShockTime => 15;
    float FlashTime => 15;
    float ImpactParticleSpawnRadius => 300;
    float OutSine => EasingFunction.InOutSine((float)Projectile.timeLeft / 24F);
    public override string Texture => ModType.NoTexture;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 2560;
        Projectile.height = 16;
        Projectile.penetrate = -1;
        Projectile.light = 0.6f;
        Projectile.timeLeft = 240;
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
    {
        float collisionPoint = 0;
        var lineWidth = 111;
        Vector2 position = Projectile.Center + Projectile.velocity;
        Vector2 previousPosition = Projectile.Center;
        if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), position, previousPosition, lineWidth, ref collisionPoint))
            return true;
        return false;
    }

    public override void AI()
    {
        base.AI();
        if (Projectile.timeLeft > LifeTime)
            Projectile.timeLeft = (int)(LifeTime - Timer);

        Timer++;
        if (Timer == 1)
        {
            StartBlastEffect();
        }
        for (var i = 0; i < 2; i++)
        {
            MakeDust(Projectile.Center + MRand.NextVector2Circular(64, 64), Projectile.velocity.RotatedByRandom(0.2f).Resize(1));
            MakeSwirlDust(Projectile.Center + MRand.NextVector2Circular(64, 64), Projectile.velocity.RotatedByRandom(0.2f).Resize(1));
        }

        if (Timer % 8 == 0)
        {
            MakePrismRingDust(Projectile.Center, Projectile.velocity.Resize(15));
        }

        if(Timer < ContrastShockTime)
        {
            FXUtil.ApplyContrastBrightness(MathHelper.Lerp(16F, 1f, EasingFunction.InSine(Timer / ContrastShockTime)), 0f);
        }


        if (Timer % 6 == 0)
        {
            if (this.OwnedByLocalClient())
            {
                var pos = Vector2.Lerp(Projectile.Center, Projectile.Center + Projectile.velocity, MRand.NextFloat(0f, 0.2f));
                var projFirer = ProjFirer.From<PrismaticLightningZap>(Projectile);
                projFirer.position = pos;
                projFirer.velocity = Projectile.velocity.Resize(1024);

                var rot = MRand.NextBool(2) ? -1f : 1f;
                projFirer.velocity = projFirer.velocity.RotatedBy(rot * MRand.NextFloat(0.05f, 0.5f));
                projFirer.New();
            }
        }

        for (var i = 0; i < 6; i++)
        {
            MakeBitDust(Projectile.Center + MRand.NextVector2Circular(64, 64), Projectile.velocity.RotatedByRandom(0.2f).Resize(1));
        }

        Projectile.Center = Parent.Center +  Parent.rotation.ToRotationVector2() * 164;
        _hitPoint = CollisionHelper.SolidTileRayCast(Projectile.Center, Projectile.velocity, 2400);
        if(Style == 0)
            _hitPoint = Projectile.Center + Projectile.velocity;
        if(Style == 1)
        {
            ShakeScreenPosition.Shake = 4;
            MakeImpactDust();
            MakeImpactGlowStretch();
        }

        if (!Parent.active || Timer >= LifeTime)
            Projectile.Kill();
    }

    void MakeImpactGlowStretch()
    {
        if(Timer % 10 == 0)
        {
            var perpVelocityRight = Projectile.velocity.RotatedBy(MathHelper.PiOver2).SafeNormalize(Vector2.Zero);
            var perpVelocityLeft = -perpVelocityRight;
            var speed = 20;

            FXUtil.GlowStretch(_hitPoint, perpVelocityRight * speed);
            FXUtil.GlowStretch(_hitPoint, perpVelocityLeft * speed);
        }
    }

    void MakeImpactDust()
    {
        Vector2 GetRandomImpactPoint()
        {
            var pos = _hitPoint;
            var perpVelocityRight = Projectile.velocity.RotatedBy(MathHelper.PiOver2).SafeNormalize(Vector2.Zero) * ImpactParticleSpawnRadius;
            var perpVelocityLeft = -perpVelocityRight;
            var perpRight = pos + perpVelocityRight;
            var perpLeft = pos + perpVelocityLeft;
            var randPos = Vector2.Lerp(perpLeft, perpRight, MRand.NextFloat(0f, 1f));
            return randPos;
        }
        Vector2 GetRandomImpactVelocity()
        {
            var upVelocity = -Projectile.velocity.SafeNormalize(Vector2.Zero);
            upVelocity = upVelocity.RotatedBy(MRand.NextFloat(-0.3f, 0.3f));
            upVelocity *= MRand.NextFloat(15, 25);
            return upVelocity;
        }


        if (MRand.NextBool(2))
        {
            PS.PrismDust.Spawn(new()
            {
                position = GetRandomImpactPoint(),
                velocity = GetRandomImpactVelocity(),
                timeLeft = 60,
                scale = MRand.NextFloat(0.9f, 1.6f),
                color = Color.White
            });
        }


        PS.SwirlingFlameDust.Spawn(BitDustFactory.SlowingOverTime with
        {
            position = GetRandomImpactPoint(),
            velocity = GetRandomImpactVelocity(),
            timeLeft = 60,
            innerColor = Color.White.ToVector4(),
            outerColor = DrawUtilities.Prismatic.ToVector4(),
            color = Color.White.ToVector4(),
            scale = new Vector2(MRand.NextFloat(0.6f, 1f))
        });

        PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
        {
            position = GetRandomImpactPoint(),
            velocity = GetRandomImpactVelocity(),
            timeLeft = 60,
            innerColor = Color.White.ToVector4(),
            outerColor = DrawUtilities.Prismatic.ToVector4(),
            color = Color.White.ToVector4(),
            scale = new Vector2(MRand.NextFloat(0.6f, 1f))
        });
    }
    void MakePrismRingDust(Vector2 pos, Vector2 vel)
    {
        vel *= 2;
        var glow = Color.Red;
        glow.ScrollHue(Main.rand.NextFloat(0, 360f));
        PS.PrismRingDust.Spawn(new()
        {
            position = pos,
            velocity = vel,
            color = Color.White,
            timeLeft = 120,
            scale = new Vector2(0.2f, 1f)
        });
    }

    void MakeBitDust(Vector2 pos, Vector2 vel)
    {
        vel *= MRand.NextFloat(16, 25);
        var glow = Color.Red;
        glow.ScrollHue(Main.rand.NextFloat(0, 360f));
        PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
        {
            position = pos,
            velocity = vel,
            timeLeft = 60,
            innerColor = Color.White.ToVector4(),
            outerColor = glow.ToVector4(),
            scale = new Vector2(MRand.NextFloat(0.5f, 1f))
        });
    }

    void MakeSwirlDust(Vector2 pos, Vector2 vel)
    {
        vel *= MRand.NextFloat(16, 45);
        vel = vel.RotatedByRandom(0.25f);
        var glow = Color.Red;
        glow.ScrollHue(Main.rand.NextFloat(0, 360f));
        PS.SwirlingFlameDust.Spawn(BitDustFactory.SlowingOverTime with
        {
            position = pos,
            velocity = vel,
            timeLeft = 60,
            innerColor = Color.White.ToVector4(),
            outerColor = glow.ToVector4(),
            scale = new Vector2(MRand.NextFloat(0.5f, 1f))
        });
    }

    void MakeDustPerfect(Vector2 pos, Vector2 vel)
    {
        int timeLeft = 90;
        timeLeft += MRand.Next(0, 30);
        var scale = MRand.NextFloat(0.5f, 1f);
        PS.PrismDust.Spawn(new()
        {
            position = pos,
            velocity = vel,
            timeLeft = timeLeft,
            color = Color.White,
            scale = scale
        });

        if (MRand.NextBool(8))
        {
            PS.PrismDust.Spawn(new()
            {
                position = pos,
                velocity = vel,
                timeLeft = timeLeft,
                color = Color.White,
                scale = scale * 3
            });
        }

    }

    void MakeDust(Vector2 pos, Vector2 vel)
    {
        int timeLeft = 90;
        timeLeft += MRand.Next(0, 30);
        vel *= MRand.NextFloat(16, 45);
        vel = vel.RotatedByRandom(0.25f);
        var scale = MRand.NextFloat(0.5f, 1f);
        PS.PrismDust.Spawn(new()
        {
            position = pos,
            velocity = vel,
            timeLeft = timeLeft,
            color = Color.White,
            scale = scale
        });

        if (MRand.NextBool(8))
        {
            PS.PrismDust.Spawn(new()
            {
                position = pos,
                velocity = vel,
                timeLeft = timeLeft,
                color = Color.White,
                scale = scale * 3
            });
        }

    }

    public override bool PreDraw(ref Color lightColor)
    {
        return false;
        //return base.PreDraw(ref lightColor);
    }
    public override void OnHitPlayer(Player target, Player.HurtInfo info)
    {
        base.OnHitPlayer(target, info);
    }

    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
    }
    Color GetTrailColor(float ratio)
    {
        var color = Color.Red;
        color.ScrollHue(ratio * 360);
        return Color.Lerp(Color.White, color, 0.15f);
    }
    
    Color GetTrailColor2(float ratio)
    {
        return GetTrailColor(ratio).Towards(Color.Black, 0.45f) * 0.6f;
    }

    float GetTrailWidth(float ratio)
    {
        var endW = 512;
        if (Style == 1)
            endW = 1024;
        var w = MathHelper.SmoothStep(MathHelper.Lerp(96, 212, EasingFunction.OutExpo(ratio)), endW, ratio);
        var inSine = EasingFunction.OutExpo(Timer / FlashTime);
        var finalWidth = w * inSine * OutSine;
        return finalWidth;
    }

    float GetTrailWidth2(float ratio)
    {
        return GetTrailWidth(ratio) * 2.1f;
    }

    void StartBlastEffect()
    {
        FXUtil.ShakeCamera(Projectile.Center, 1024, 32);
        ShakeScreenPosition.Shake = 3;
        FXUtil.CreateRipple(Projectile.Center);
        for (var i = 0; i < 128; i++)
        {
            MakeDust(Projectile.Center + MRand.NextVector2Circular(64, 64), Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(0.8f));
        }

        for (var i = 0; i < 32; i++)
        {
            var pos = Projectile.Center + Vector2.UnitY.RotatedByRandom(i / 32f * MathHelper.TwoPi) * 64;
            var vel = (pos - Projectile.Center);
            vel = vel.Resize(25);
            MakeDustPerfect(pos, vel);
        }

        for (var i = 0; i < 6; i++)
        {
            var vel = Projectile.velocity.SafeNormalize(Vector2.Zero).Resize(MRand.NextFloat(16, 42));
            FXUtil.GlowStretch(Projectile.Center + MRand.NextVector2Circular(48, 48), vel);
        }
    }
    void DrawCircles(SpriteBatch sb, Vector2 screenPos)
    {
        if (Timer > 25)
            return;
        float time = 25;
        StarBombBoomShader shockwave = ShaderContent.GetInstance<StarBombBoomShader>();
        shockwave.Time = MathHelper.Lerp(0f, 0.5f, EasingFunction.InExpo(Timer / time));
        sb.Restart(effect: shockwave.Effect);
        for (int i = 0; i < 1; i++)
        {
            float offset = 192;
            float between = 128;
            Vector2 offse2t = Projectile.velocity.SafeNormalize(Vector2.Zero) * offset;
            Vector2 pos = Projectile.Center + offse2t + Projectile.velocity.SafeNormalize(Vector2.Zero) * between * i;

            float scale = MathHelper.Lerp(1f, 0.2f, i / 4f);
            SpritebatchDrawer circleDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Content.Areas.RoyalCapital.BossesRC.RoyalFox.Projectiles.StarBombLaserShockwave.Asset, pos);
            float yScale = MathHelper.Lerp(0.2f, 2.3f, EasingFunction.OutExpo(Timer / time)) * scale * 0.7f;
            circleDrawer.scale.Y *= yScale;
            circleDrawer.scale *= 0.75f;
            circleDrawer.rotation = Projectile.velocity.ToRotation();

            Color color = Color.Lerp(Color.White, Color.Red, scale);
            color = Color.Lerp(color, Color.DarkBlue, EasingFunction.OutExpo(Timer / (time / 2f)));

            circleDrawer.color = color;
            sb.Draw(circleDrawer);
        }
        sb.RestartDefaults();
    }


    void DrawRainbowCircle(SpriteBatch spriteBatch, Vector2 sp)
    {
        var pass = AssetReferences.Assets.Effects.Niivi.PrismMagicCircle.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Apply();
        using (spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader, blendState = BlendState.Additive }))
        {
            var tex = AssetReferences.Assets.Textures.Illuria.NPCs.PrismRayMagicCircle.Asset;
            var drawer = SpritebatchDrawer.FromTextureWhite(tex);
            drawer.worldPosition = Projectile.Center;
            var frameIndex = Main.GlobalTimeWrappedHourly * 16 % 4;
            drawer.CenterOrigin();
            drawer.rotation = Projectile.velocity.ToRotation();
            drawer.scale *= new Vector2(0.2f, 1f);


            var inSine = EasingFunction.OutSine(Timer / FlashTime);
            drawer.scale *= inSine;
            drawer.scale *= OutSine;
            drawer.worldPosition -= Projectile.velocity.Resize(64);
            spriteBatch.Draw(drawer);
        }
    }
    void DrawRainbowFlare(SpriteBatch spriteBatch, Vector2 sp)
    {
        var pass = AssetReferences.Assets.Effects.Niivi.PrismDust.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Apply();
        using (spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader, blendState = BlendState.Additive }))
        {
            var tex = AssetReferences.Assets.Textures.Illuria.NPCs.PrismRayFlare.Asset;
            var drawer = SpritebatchDrawer.FromTextureWhite(tex);
            drawer.worldPosition = Projectile.Center;
            var frameIndex = Main.GlobalTimeWrappedHourly * 16 % 4;

            drawer.VerticalFrame((int)frameIndex, 4);
            drawer.LeftCenterOrigin();
            drawer.rotation = Projectile.velocity.ToRotation();
            drawer.scale *= 1.5f;
            drawer.scale *= ExtraMath.Osc(0.94f, 1f, speed: 32);

            var inSine = EasingFunction.OutSine(Timer / FlashTime);
            drawer.scale *= inSine;
            drawer.scale *= OutSine;
            drawer.worldPosition -= Projectile.velocity.Resize(64);
            //drawer.rotation += ExtraMath.Osc(-0.05f, 0.05f, speed: )
            //  drawer.scale *= new Vector2(MRand.NextFloat(0.5f, 1.5f), MRand.NextFloat(0.5f, 1.5f));

            spriteBatch.Draw(drawer);

            if(Style == 1)
            {
                var tex2 = AssetReferences.Assets.Textures.Illuria.NPCs.PrismRayImpact.Asset;
                var drawer2 = SpritebatchDrawer.FromTextureWhite(tex2);
                drawer2.worldPosition = _hitPoint;
                drawer2.rotation = -Projectile.velocity.ToRotation();
                drawer2.scale *= inSine;
                drawer2.scale *= OutSine;
                drawer2.VerticalFrame((int)frameIndex, 4);
                drawer2.RightCenterOrigin();
          
                spriteBatch.Draw(drawer2);


                tex2 = AssetReferences.Assets.Textures.Illuria.NPCs.PrismRayImpactGlow.Asset;
                drawer2 = SpritebatchDrawer.FromTextureWhite(tex2);
                drawer2.worldPosition = _hitPoint;
                drawer2.rotation = -Projectile.velocity.ToRotation();
                drawer2.scale *= inSine;
                drawer2.scale *= OutSine;
                drawer2.scale.X *= 0.4f;
                drawer2.VerticalFrame((int)frameIndex, 4);
                drawer2.RightCenterOrigin();
                drawer2.color = Color.White * 0.3f;
                spriteBatch.Draw(drawer2);
            }

        }
        for (var i = 0; i < 6; i++)
        {
            var drawer2 = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.Star1.Asset);
            drawer2.worldPosition = Projectile.Center;
            drawer2.color = Color.Red;
            drawer2.color.ScrollHue(i * 60);
            drawer2.rotation = Main.GlobalTimeWrappedHourly * 2 * i;
            drawer2.color.A = 0;
            drawer2.color *= 0.1f;
            drawer2.scale *= 1.5f;
            spriteBatch.Draw(drawer2);
        }
    }

    void DrawImpactFrame(SpriteBatch spriteBatch, Vector2 sp)
    {
        if (Timer > 3)
            return;
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.Illuria.NPCs.PrismRayImpactFrame.Asset);
        drawer.worldPosition = Projectile.Center;
        drawer.rotation = Projectile.velocity.ToRotation();
        drawer.LeftCenterOrigin();
        spriteBatch.Draw(drawer);
    }

    void DrawPixelatedBeam(GraphicsDevice gDevice)
    {
        var points = DrawUtilities.InterpolateBetweenPoints(Projectile.Center, _hitPoint, 128);
        var pass = AssetReferences.Assets.Effects.Niivi.NiiviSuperRay.CreatePrimitivesPass();
        pass.Parameters.spriteSampler = new HlslSampler()
        {
            Texture = AssetReferences.Assets.LaserTextures.SuperPrismRayGlow.Asset.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
        pass.Apply();

        TrailDrawer.Draw(points, GetTrailColor2, GetTrailWidth2, pass.Shader);



        pass.Parameters.spriteSampler = new HlslSampler()
        {
            Texture = AssetReferences.Assets.LaserTextures.SuperPrismRay.Asset.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Apply();
        TrailDrawer.Draw(points, GetTrailColor, GetTrailWidth, pass.Shader);

    }

    public void DrawToRenderTargets()
    {
        PixelationManager.QueuePrimitivesDrawAction(DrawPixelatedBeam, DrawLayer.OverNPCs);
        PixelationManager.QueueSpritebatchDrawAction(DrawRainbowFlare, DrawLayer.OverNPCs);
        PixelationManager.QueueSpritebatchDrawAction(DrawRainbowCircle, DrawLayer.OverNPCs);
        PixelationManager.QueueSpritebatchDrawAction(DrawCircles, DrawLayer.OverPlayers);
        PixelationManager.QueueSpritebatchDrawAction(DrawImpactFrame, DrawLayer.OverPlayers);
    }
}
