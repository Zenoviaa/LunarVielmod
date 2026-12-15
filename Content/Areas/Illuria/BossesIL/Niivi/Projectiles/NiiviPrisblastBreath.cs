using Stellamod.Core;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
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
        if(Timer == 1)
        {
            ZapCount++;
        }
        if(Timer >= ZapTime)
        {
            SwitchState(AIState.SlowDown);
        }
    }
    void AI_SlowDown()
    {
        Timer++;
        Projectile.velocity *= 0.96F;
        Projectile.rotation = Projectile.velocity.X * 0.05f;
        if(Timer >= SlowDownTime)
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
    ref float Timer => ref Projectile.ai[0];
    NPC Parent => Main.npc[(int)Projectile.ai[1]];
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
        var lineWidth = 80;
        Vector2 position = Projectile.Center + Projectile.velocity;
        Vector2 previousPosition = Projectile.Center;
        if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), position, previousPosition, lineWidth, ref collisionPoint))
            return true;
        return false;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        for(var i = 0; i < 2; i++)
        {
            MakeDust(Projectile.Center + MRand.NextVector2Circular(64, 64), Projectile.velocity.RotatedByRandom(0.2f).Resize(1));
            MakeSwirlDust(Projectile.Center + MRand.NextVector2Circular(64, 64), Projectile.velocity.RotatedByRandom(0.2f).Resize(1));
        }

        for(var i =0;i < 6; i++)
        {
            MakeBitDust(Projectile.Center + MRand.NextVector2Circular(64, 64), Projectile.velocity.RotatedByRandom(0.2f).Resize(1));
        }

        Projectile.Center = Parent.Center;
        _hitPoint = CollisionHelper.SolidTileRayCast(Projectile.Center, Projectile.velocity, 2400);
        if (!Parent.active)
            Projectile.Kill();
    }

    void MakeStretchDust(Vector2 pos, Vector2 vel)
    {
        vel *= MRand.NextFloat(16, 45);
        var fx = FXUtil.GlowStretch(pos, vel);
        var glow = Color.Red;
        glow.ScrollHue(Main.rand.NextFloat(0, 360f));
        fx.InnerColor = Color.White;
        fx.GlowColor = glow;
        fx.OuterGlowColor = glow;
        fx.VectorScale.Y *= 20.6f;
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
    void MakeDust(Vector2 pos, Vector2 vel)
    {
        int timeLeft = 90;
        timeLeft += MRand.Next(0, 30);
        vel *= MRand.NextFloat(16, 45);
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

        return MathHelper.SmoothStep(MathHelper.Lerp(96, 212, EasingFunction.OutExpo(ratio)), 384, ratio);
    }
    float GetTrailWidth2(float ratio)
    {
        return GetTrailWidth(ratio) * 2.1f;
    }

    void DrawRainbowFlare(SpriteBatch spriteBatch, Vector2 sp)
    {
        var pass = AssetReferences.Assets.Effects.Niivi.PrismDust.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Apply();
        using(spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader, blendState = BlendState.Additive }))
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
            drawer.worldPosition -= Projectile.velocity.Resize(64);
            //drawer.rotation += ExtraMath.Osc(-0.05f, 0.05f, speed: )
          //  drawer.scale *= new Vector2(MRand.NextFloat(0.5f, 1.5f), MRand.NextFloat(0.5f, 1.5f));

            spriteBatch.Draw(drawer);



        }
        for(var i = 0; i < 6; i++)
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

    }
}
