using Stellamod.Assets;
using Stellamod.Common;
using Stellamod.Common.Particles;
using Stellamod.Common.Shaders;
using Stellamod.Content.Dusts;
using Stellamod.Common.Particles;
using Stellamod.Common.Pixelation;
using Stellamod.Visual.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static ReLogic.Peripherals.RGB.Corsair.CorsairDeviceGroup;
using static Stellamod.Common.AssetReferences.Assets.NoiseTextures;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;

[Autoload(Side = ModSide.Client)]
public class HarpisEggTrailRenderer : ModSystem
{
    public static readonly List<int> Projectiles = new();
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += RenderTrails;
        PrepareRenderTargetDrawsSystem.OnRenderTargetDrawsReady += ImReady;
    }

    public override void Unload()
    {
        base.Unload();
        PrepareRenderTargetDrawsSystem.OnRenderTargetDrawsReady -= ImReady;
    }
    private void ImReady()
    {
        if (Projectiles.Count <= 0)
            return;
        PixelationManager.QueuePrimitivesDrawAction(DrawTrails, DrawLayer.OverNPCs);
        PixelationManager.QueuePrimitivesDrawAction(DrawPixelTrails, DrawLayer.OverNPCsAdditive);
    }

    private void RenderTrails(On_Main.orig_CheckMonoliths orig)
    {

        orig();
  
        //throw new NotImplementedException();
    }
    public float WidthFunction(float completionRatio)
    {
        float baseWidth = 36;
        return MathHelper.SmoothStep(baseWidth, 24, completionRatio);
    }

    public Color ColorFunction(float completionRatio)
    {
        var c = Color.Lerp(Color.Lerp(Color.Transparent, Color.Orange, EasingFunction.OutExpo(completionRatio)), Color.Transparent, completionRatio);
        return c;
    }


    private Color DashTrailColorFunction(float completionRatio)
    {
        return Color.Lerp(Color.White, Color.Transparent, completionRatio);// * MathHelper.Lerp(0f, 1f, EasingFunction.OutQuad(completionRatio));
    }

    private float DashTrailWidthFunction(float completionRatio)
    {
        return MathHelper.SmoothStep(20, 8, completionRatio);
    }


    void DrawTrails(GraphicsDevice gDevice)
    {
        //Draw all branches
        List<VertexPositionColorTexture> batch = new();
        List<VertexPositionColorTexture> batch2 = new();
        for (var i = 0; i < Projectiles.Count; i++)
        {
            var proj = Main.projectile[Projectiles[i]];
           // batch.AddRange(DrawUtilities.PrepareSimpleTrailingNoSmoothing(proj.oldPos, ColorFunction, WidthFunction, proj.Size * 0.5F));
            batch2.AddRange(DrawUtilities.PrepareSimpleTrailingNoSmoothing(proj.oldPos, DashTrailColorFunction, DashTrailWidthFunction, proj.Size * 0.5F));
        }

        int primCount = batch.Count / 2;

        var shader = BasicLaserAlphaShader.Instance;
        //float alpha = MathHelper.Lerp(0.15F, 0f, EasingFunction.InOutSine((float)Projectile.timeLeft / 60f));
        float alpha = 0f;
        shader.InnerColor = Color.LightGray;
        shader.OuterColor = Color.DarkGray;
        shader.LaserTexture = AssetReferences.Assets.LaserTextures.Aura.Asset;
      //  DrawUtilities.DrawUserIndexedPrimitivesWithEffect(batch.ToArray(), DrawUtilities.Indices, primCount, shader);


        BasicLaserShader laserShader = BasicLaserShader.Instance;
        laserShader.LaserTexture = AssetManager.LaserTextures.SplittingTrail;
        laserShader.InnerColor = Color.White;
        laserShader.OuterColor = Color.DarkGray;
        DrawUtilities.DrawUserIndexedPrimitivesWithEffect(batch2.ToArray(), DrawUtilities.Indices, primCount, laserShader);
      //  Projectiles.Clear();
    }
    void DrawPixelTrails(GraphicsDevice gDevice)
    {
        //Draw all branches
        List<VertexPositionColorTexture> batch = new();
        for (var i = 0; i < Projectiles.Count; i++)
        {
            var proj = Main.projectile[Projectiles[i]];
            batch.AddRange(DrawUtilities.PrepareSimpleTrailingNoSmoothing(proj.oldPos, ColorFunction, WidthFunction, proj.Size * 0.5F));
     //       batch2.AddRange(DrawUtilities.PrepareSimpleTrailingNoSmoothing(proj.oldPos, DashTrailColorFunction, DashTrailWidthFunction, proj.Size * 0.5F));
        }

        int primCount = batch.Count / 2;

        var shader = BasicLaserAlphaShader.Instance;
        //float alpha = MathHelper.Lerp(0.15F, 0f, EasingFunction.InOutSine((float)Projectile.timeLeft / 60f));
        float alpha = 0f;
        shader.InnerColor = Color.LightGray;
        shader.OuterColor = Color.DarkGray;
        shader.LaserTexture = AssetReferences.Assets.LaserTextures.Aura.Asset;
         DrawUtilities.DrawUserIndexedPrimitivesWithEffect(batch.ToArray(), DrawUtilities.Indices, primCount, shader);


        BasicLaserShader laserShader = BasicLaserShader.Instance;
        laserShader.LaserTexture = AssetManager.LaserTextures.SplittingTrail;
        laserShader.InnerColor = Color.White;
        laserShader.OuterColor = Color.DarkGray;
   //     DrawUtilities.DrawUserIndexedPrimitivesWithEffect(batch2.ToArray(), DrawUtilities.Indices, primCount, laserShader);
        Projectiles.Clear();
    }

}
public class InstantLightningStrike : ModProjectile
{
    private Vector2 _lightningHitPos;
    private bool _calculatedStrikePoints;
    public float BeamLength;
    public Vector2[] BeamPoints;
    public float[] BeamRot;
    private float _lightningPower;
    private float _lightningTime;
    public override string Texture => TextureRegistry.EmptyTexture;
    private ref float Timer => ref Projectile.ai[0];
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 6;
        Projectile.height = 6;
        Projectile.penetrate = -1;
        Projectile.friendly = false;
        Projectile.hostile = true;
        Projectile.timeLeft = 60;
        Projectile.tileCollide = false;
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if (Timer == 1)
        {
            SoundStyle zap = SoundID.DD2_LightningBugZap;
            zap.PitchVariance = 0.3f;
            SoundEngine.PlaySound(zap, Projectile.position);
            _lightningPower = 10;
            Projectile.position = Projectile.position - Projectile.velocity;
        }

        if (Timer == 15)
        {
            _lightningPower = 5;
        }

        if (Timer == 15)
        {
            _lightningPower = 30;
        }
  
        BeamLength = Projectile.velocity.Y;
        if (Timer == 2)
        {
            _lightningPower = 0.9f;
            _lightningTime = 0;
            //Sound Effect Goooo
          //  SoundStyle lightningSoundStyle = new SoundStyle("Stellamod/Assets/Sounds/StormDragon_LightingZap");
        //    lightningSoundStyle.PitchVariance = 0.1f;
      //      SoundEngine.PlaySound(lightningSoundStyle, Projectile.position);


            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.Zero);
            for (int i = 0; i < 16; i++)
            {
                Vector2 dustSpawnPoint = Projectile.Center + direction * BeamLength;
                Vector2 dustVelocity = Main.rand.NextVector2Circular(8, 8);
                Dust d = Dust.NewDustPerfect(dustSpawnPoint, DustID.GoldCoin, dustVelocity, Scale: 0.5f);
                d.noGravity = true;
            }


            _lightningHitPos = Projectile.position + new Vector2(0, BeamLength);
            Main.LocalPlayer.GetModPlayer<MyPlayer>().ShakeAtPosition(_lightningHitPos, 1024, 32);


            var part = FXUtil.GlowCircleBoom(_lightningHitPos,
                innerColor: Color.White,
                glowColor: Color.Yellow,
                outerGlowColor: Color.Blue, duration: 12, baseSize: 0.14f);
            part.Scale *= 2;
            for (float f = 0; f < 32; f++)
            {
                Dust.NewDustPerfect(_lightningHitPos, DustID.Torch,
                    (Vector2.One * Main.rand.NextFloat(0.2f, 5f)).RotatedByRandom(19.0), 0, Color.White, Main.rand.NextFloat(1f, 3f)).noGravity = true;
            }


            for (float i = 0; i < 15; i++)
            {
                float rot = rot = -Vector2.UnitY.ToRotation();
                rot += Main.rand.NextFloat(-0.5f, 0.5f);

                Vector2 offset = rot.ToRotationVector2() * Main.rand.NextFloat(32, 64);
                Vector2 velocity = rot.ToRotationVector2() * Main.rand.NextFloat(2, 15);
                var particle = FXUtil.GlowCircleDetailedBoom1(_lightningHitPos + offset,
                    innerColor: Color.White,
                    glowColor: Color.Yellow,
                    outerGlowColor: Color.Blue,
                    baseSize: Main.rand.NextFloat(0.03f, 0.1f),
                    duration: Main.rand.NextFloat(5, 25));
                particle.Velocity = velocity;
                particle.Scale *= 0.35f;
                particle.Rotation = rot;
            }


            Vector2 position = _lightningHitPos;
            Vector2 lvelocity = -Vector2.UnitY * 8;
            for (float f = 0; f < 8; f++)
            {
                Vector2 pVelocity = lvelocity.RotatedByRandom(MathHelper.PiOver4 / 3f);
                pVelocity *= Main.rand.NextFloat(0.5f, 2f);
                var frag = LegacyParticle.NewParticle<GlowFragmentParticle>(position, pVelocity);
                FXUtil.GlowFragmentParticle(position, pVelocity,
                    innerColor: Color.White,
                    outerColor: Color.Yellow,
                    fadeToColor: Color.Purple,
                    distortOut: true);

                if (Main.rand.NextBool(4))
                {
                    Dust.NewDustPerfect(position, ModContent.DustType<TSmokeDust>(),
                                     lvelocity.RotatedByRandom(MathHelper.PiOver4 / 2f) * 2);
                }
                if (Main.rand.NextBool(4))
                {
                    Dust.NewDustPerfect(position, ModContent.DustType<GlowDust>(),
                                     lvelocity.RotatedByRandom(MathHelper.PiOver4 / 2f) * 3 * Main.rand.NextFloat(0.4f, 1f), newColor: Color.White, Scale: 0.2f);
                }
            }
            for (float f = 0; f < 8; f++)
            {
                Vector2 pVelocity = lvelocity.RotatedByRandom(MathHelper.PiOver4 / 3f);
                pVelocity *= Main.rand.NextFloat(0.5f, 1f);
                var spark = LegacyParticle.NewParticle<SparkParticle>(position + Main.rand.NextVector2Circular(64, 64), pVelocity);
            }

            var sear = LegacyParticle.NewParticle<SearParticle>(_lightningHitPos, Vector2.Zero);

            for (int i = 0; i < BeamPoints.Length; i++)
            {
                if (Main.rand.NextBool(16))
                {
                    Vector2 pos = BeamPoints[i];
                    pos += Main.rand.NextVector2Circular(32, 32);
                    var zap = LegacyParticle.NewParticle<ZapParticle>(pos, Vector2.UnitY.RotatedByRandom(MathHelper.PiOver4) * Main.rand.NextFloat(2, 4));

                }
            }
        }

        if (Timer > 5)
        {
            _lightningPower = MathHelper.Lerp(_lightningPower, 10, 0.1f);



        }

        if (Timer == 12)
        {
            _lightningPower = 1.5f;
        }
        if (Timer == 12)
        {
            var part = FXUtil.GlowCircleBoom(_lightningHitPos,
                              innerColor: Color.White,
                              glowColor: Color.Yellow,
                              outerGlowColor: Color.Blue, duration: 6, baseSize: 0.12f);
        }
        if (Timer == 18)
        {
            _lightningPower = 2.3f;
        }
        if (Timer == 18)
        {
            var part = FXUtil.GlowCircleBoom(_lightningHitPos,
                              innerColor: Color.White,
                              glowColor: Color.Yellow,
                              outerGlowColor: Color.Blue, duration: 6, baseSize: 0.07f);
        }


        if (Timer == 27)
        {
            SoundStyle zap = SoundID.DD2_LightningBugZap;
            zap.PitchVariance = 0.3f;
            SoundEngine.PlaySound(zap, Projectile.position);

            for (float f = 0; f < 2; f++)
            {
                Vector2 pVelocity = -Vector2.UnitY.RotatedByRandom(MathHelper.PiOver4);
                pVelocity *= Main.rand.NextFloat(0.5f, 1f);
                var spark = LegacyParticle.NewParticle<ZapParticle>(_lightningHitPos + Main.rand.NextVector2Circular(64, 64), pVelocity);
                spark.Scale *= 0.5f;
                spark.Rotation = Main.rand.NextFloat(0f, 3.14f);
            }
        }
        _lightningTime -= 0.1f;
        if (!_calculatedStrikePoints)
        {
            List<Vector2> beamPoints = new List<Vector2>();
            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.Zero);
            float numPoints = 80;
            float randOffset = Main.rand.NextFloat(-1f, 1f);
            Vector2 start = Projectile.Center;
            Vector2 end = Projectile.Center + direction * BeamLength;
            end.X += Main.rand.Next(-16, -16);
            for (float i = 0; i <= numPoints; i++)
            {


                float interp = i / numPoints;
                Vector2 point = Vector2.Lerp(start, end, interp);
                point.X += EasingFunction.QuadraticBump(interp) * 64 * randOffset;
                //if(i % 4 == 0)
                //point.X += Main.rand.Next(-16, 16);
                beamPoints.Add(point);
            }

            BeamPoints = beamPoints.ToArray();
            BeamRot = new float[BeamPoints.Length];

            _calculatedStrikePoints = true;
        }
    }

    public override bool? CanDamage()
    {
        return Timer > 30;
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        return false;
    }

    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
    {
        float _ = 0f;
        float width = Projectile.width * 0.8f;
        Vector2 start = Projectile.Center;

        Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.Zero);
        Vector2 end = start + direction * BeamLength;
        return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, width, ref _);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        SpriteBatch spriteBatch = Main.spriteBatch;
        LightningShader lightningShader = LightningShader.Instance;
        lightningShader.Time = _lightningTime;
        lightningShader.Power = _lightningPower;
        TrailDrawer.Draw(spriteBatch, BeamPoints, BeamRot, LightningColorFunction, LightningWidthFunction, lightningShader);
        if (Timer >= 30)
            TrailDrawer.Draw(spriteBatch, BeamPoints, BeamRot, LightningColorFunction, LightningWidthFunction, lightningShader);

        return false;
    }

    private float LightningWidthFunction(float completionRatio)
    {
        return MathHelper.Lerp(180, 0, completionRatio);
    }

    private Color LightningColorFunction(float completionRatio)
    {
        Color lerpColor = Color.Lerp(Color.White, Color.Blue, (Timer - 30f) / 30f);
        return Color.Lerp(Color.Transparent, lerpColor, EasingFunction.QuadraticBump(completionRatio)); ;
    }

}
public class HarpisEggBoom : ModProjectile
{
    public override string Texture => ModType.NoTexture;
    ref float Timer => ref Projectile.ai[0];
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 164;
        Projectile.height = 164;
        Projectile.timeLeft = 36;
        Projectile.ignoreWater = true;
        Projectile.light = 0.4F;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if (Timer == 1)
        {
            var boom = AssetReferences.Assets.Sounds.Explosions.ExplosionGeneric1.Asset with { PitchVariance = 0.6f };
            SoundEngine.PlaySound(boom, Projectile.position);

            var fx = FXUtil.GlowCircleBoom(Projectile.Center, Color.White, Color.SkyBlue, Color.DarkBlue, 20, 0.2f);

            var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, TriColorPalette.Moonly, new Vector2(4, 15));
            ParticleUtils.CreateSwirlingDustCircle(fac);
            for (var i = 0; i < 16; i++)
            {
                var pos = Projectile.Center + MRand.NextVector2Circular(64, 64);
                var vel = (pos - Projectile.Center).SafeNormalize(Vector2.Zero) * 6;
                HarpisCommon.MakeFeatherParticle(pos, vel);
            }
            for (var x = 0; x < 6; x++)
            {
                var pos = Projectile.Center + MoonUtils.Rand.NextVector2CircularEdge(128, 128);
                var vel = (pos - Projectile.Center) * 0.04f;
                var fx2 = FXUtil.GlowStretch(pos, vel);
                fx2.VectorScale.Y *= 0.3F;
            }
            FXUtil.ShakeCamera(Projectile.Center, 1024, 16);
            {
                var pos = Projectile.Center;
                var vel = (pos - Projectile.Center) * 0.05f;
                PS.SmokeBoom.Spawn(new()
                {
                    position = pos,
                    velocity = vel,
                    rot = MoonUtils.Rand.NextFloat(0, 6),
                    color = Color.White
                });
            }

            for (var x = 0; x < 8; x++)
            {
                var vel = MoonUtils.Rand.NextVector2CircularEdge(8, 8);
                PS.SmokeImpact.Spawn(new()
                {
                    position = Projectile.Center + vel * 2,
                    velocity = vel,
                    rot = vel.ToRotation(),
                    color = Color.White
                });
            }
            HarpisCommon.PlayFeatherBoomSound(Projectile.Center);
        }
    }
}
public class HarpisEggBird : ModProjectile,
    IDrawToRenderTarget
{
    float AccelSpeed => 0.4F;
    float ChaseSpeed => 16;
    float SqrExplodeDistance => 100 * 100;
    Player Target => Main.player[(int)Projectile.ai[0]];
    ref float Timer => ref Projectile.ai[1];
    ref float Explode => ref Projectile.ai[2];
    float ExplosionTime => 60;
    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisEggBird.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(8);
        Main.projFrames[Type] = 5;
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 24;
        Projectile.height = 24;
        Projectile.penetrate = -1;
        Projectile.light = 0.5F;
        Projectile.tileCollide = false;
        Projectile.hostile = true;
        Projectile.timeLeft = 360;
        Projectile.ignoreWater = true;
    }
    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer % 15 == 0)
        {
            HarpisCommon.MakeFeatherParticle(Projectile.Center, MRand.NextVector2Circular(2, 2));
        }
 
        if (Timer < 60)
        {
            Projectile.velocity *= 0.96F;
            Projectile.rotation = Utils.AngleLerp(Projectile.rotation, Projectile.velocity.X * 0.4f, 0.1F);
        }
        else if (Explode == 0)
        {
            var velToTarget = (Target.Center - Projectile.Center);
            velToTarget = velToTarget.SafeNormalize(Vector2.Zero) * ChaseSpeed;
            Projectile.velocity = Projectile.velocity.MoveTowards(velToTarget, AccelSpeed);
            Projectile.rotation = Utils.AngleLerp(Projectile.rotation, Projectile.velocity.X * 0.04f, 0.1F);


            var sqrDistToTarget = Vector2.DistanceSquared(Projectile.Center, Target.Center);
            if (sqrDistToTarget < SqrExplodeDistance || Projectile.timeLeft - 1 < ExplosionTime)
            {
                HarpisCommon.PlaySmallFlapSound(Projectile.Center);
                Explode = 1;
            }
        }
        else
        {
            var velToTarget = (Target.Center - Projectile.Center);
            velToTarget = velToTarget.SafeNormalize(Vector2.Zero) * ChaseSpeed;
            Projectile.velocity = Projectile.velocity.MoveTowards(velToTarget, AccelSpeed);
            Explode++;
            if (Explode >= ExplosionTime)
            {
                if (this.OwnedByLocalClient())
                {
                    var proj = ProjFirer.From<HarpisEggBoom>(Projectile);
                    proj.New();
                }
                Projectile.Kill();
            }
        }

        if (Projectile.velocity.X < 0)
            Projectile.spriteDirection = -1;
        else
            Projectile.spriteDirection = 1;
        DrawHelper.AnimateTopToBottom(Projectile, 5);
    }

    void DrawGlint(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        float _glintAlpha = EasingFunction.InSine(Explode / ExplosionTime);
        var glint = AssetReferences.Assets.GlowMasks.MagicCastSparkle.Asset;
        var drawer = SpritebatchDrawer.FromTextureWhite(glint);
        drawer.worldPosition = Projectile.Center;
        drawer.color = Color.Lerp(Color.Orange, Color.SkyBlue, _glintAlpha) * ExtraMath.Osc(0.5f, 1f, speed: 16) * _glintAlpha;
        drawer.color.A = 0;
        drawer.scale = Vector2.Lerp(new Vector2(2.4F), Vector2.Zero, _glintAlpha);
        drawer.rotation = MathHelper.TwoPi * _glintAlpha;
        spriteBatch.Draw(drawer);
    }

    public override bool PreDraw(ref Color lightColor)
    {

        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.White, Color.Transparent, 0.2f);
        var drawer = Projectile.Drawer;
        drawer.scale *= Vector2.Lerp(Vector2.One, new Vector2(1.2f), EasingFunction.InSine(Explode / ExplosionTime));
        Main.spriteBatch.Draw(drawer);
        DrawGlint(Main.spriteBatch, Main.screenPosition, lightColor);
        return false;
    }
    public void DrawToRenderTargets()
    {
        void DrawOutline(SpriteBatch sb)
        {
            var drawer = Projectile.Drawer;
            drawer.color = Color.Red;
            Main.spriteBatch.Draw(drawer);
        }
        OutlineRenderer.Queue(DrawOutline);
    }
}

public class HarpisEgg : ModProjectile,
    IDrawToRenderTarget
{
    bool _freeFall;
    Vector2 _fallVelocity;
    float ArcTime => IsFake ? 180 : 130;
    float _arcDown;
    Vector2 _startThrow;
    Vector2 _endThrow;
    float SpinSpeed => 0.12F;
    float Gravity => 0.25F;
    float ArcHeight => 832;
    ref float Timer => ref Projectile.ai[0];
    bool IsFake
    {
        get => Projectile.ai[1] == 1;
        set => Projectile.ai[1] = value ? 1 : 0;
    }
    int Frame
    {
        get => (int)Projectile.ai[2];
        set => Projectile.ai[2] = value;
    }

    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisEgg.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 2;
        Projectile.SetTrailCacheLength(8);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = Projectile.height = 14;

        Projectile.penetrate = -1;
        Projectile.light = 0.5F;
        Projectile.tileCollide = false;
        Projectile.hostile = false;
        Projectile.timeLeft = 180;
        Projectile.ignoreWater = true;
    }

    bool IsCollidingWithAnyFriendlyProjectile()
    {
        var myRect = Projectile.getRect();
        foreach (var proj in Main.ActiveProjectiles)
        {
            if (!proj.friendly)
                continue;
            if (proj.type == Type)
                continue;
            if (proj.Colliding(proj.getRect(), myRect))
                return true;
        }
        return false;
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_startThrow);
        writer.WriteVector2(_endThrow);
        writer.Write(_arcDown);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _startThrow = reader.ReadVector2();
        _endThrow = reader.ReadVector2();
        _arcDown = reader.ReadSingle();
    }
    public override bool ShouldUpdatePosition()
    {
        return Projectile.ai[1] == 2 || _freeFall;
    }
    public override void AI()
    {
        base.AI();
        if (Projectile.ai[1] != 2 && !_freeFall)
        {
            AI_Arcing();
        }
        else
        {
            AI_NormalVelocity();
        }
    }

    void AI_Arcing()
    {
        Timer++;
        if (Timer == 1)
        {
            _startThrow = Projectile.Center;
            _endThrow = Projectile.Center + Projectile.velocity;
            Projectile.velocity = Vector2.Zero;
            Projectile.netUpdate = true;
        }

        if (Timer == 1 && this.OwnedByLocalClient())
        {
            Frame = IsFake ? 1 : 0;
            Projectile.netUpdate = true;
        }

        Projectile.frame = Frame;
        if (MRand.NextBool(32))
        {
            HarpisCommon.MakeEggParticle(Projectile.Center + MRand.NextVector2Circular(32, 32), -Projectile.velocity.SafeNormalize(Vector2.Zero));
        }

        var dir = MathF.Sign(_endThrow.X - _startThrow.X);
        Projectile.rotation += dir * SpinSpeed;


        var ratio = Timer / ArcTime;
        if(ratio > 0.25f)
        {
            Projectile.hostile = true;
        }
        if(ratio >= 0.5f)
        {
            Projectile.tileCollide = true;
        }
        var leftRight = Vector2.Lerp(_startThrow, _endThrow, EasingFunction.OutQuint(ratio));
        var arcUp = MathHelper.Lerp(0, -ArcHeight, EasingFunction.OutExpo(ratio));
        arcUp = MathHelper.Lerp(arcUp, _arcDown, EasingFunction.InExpo(ratio));
        var pos = leftRight;
        pos.Y += arcUp;
        Projectile.Center = pos;
        var t = pos.ToTileCoordinates();
        
    
        if(Timer >= ArcTime)
        {
            Projectile.velocity = (Projectile.position - Projectile.oldPosition);
            _freeFall = true;
        }
        if ((Timer >= ArcTime && IsFake) || MoonUtils.QuickSolid(t.X, t.Y))
            Projectile.Kill();
    }
    
    void AI_NormalVelocity()
    {
        Timer++;
        if (MRand.NextBool(32))
        {
            HarpisCommon.MakeEggParticle(Projectile.Center + MRand.NextVector2Circular(32, 32), -Projectile.velocity.SafeNormalize(Vector2.Zero));
        }
        Projectile.hostile = true;
        Projectile.frame = Frame;
        Projectile.velocity.Y += Gravity;
        Projectile.tileCollide = true;
        Projectile.rotation += MathF.Sign(Projectile.velocity.X) * 0.05f;
    }

    void BurstIntoBirds()
    {
        SoundEngine.PlaySound(SoundID.DD2_WyvernHurt, Projectile.Center);
        for(var i= 0; i < 16; i++)
        {
            var pos = Projectile.Center + MRand.NextVector2Circular(64, 64);
            var vel = (pos - Projectile.Center) * 0.04f;
            HarpisCommon.MakeFeatherParticle(pos, vel);
        }

        HarpisCommon.PlayBirdSummonSound(Projectile.Center);

        if (this.OwnedByLocalClient())
        {
            var firer = ProjFirer.From<HarpisEggBird>(Projectile);
            firer.velocity = -Vector2.UnitY * 12;
            firer.velocity = firer.velocity.RotatedByRandom(1.5F);
            firer.New();
        }
    }

    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        if (IsFake)
        {
            BurstIntoBirds();
        }
        HarpisCommon.PlayEggBreakSound(Projectile.Center);
        var num = 4;
        if (IsFake)
            num += 4;
        for (var i = 0; i < num; i++)
        {
            var pos = Projectile.Center + MRand.NextVector2Circular(16, 16);
            var vel = (pos - Projectile.Center);
            vel = vel.SafeNormalize(Vector2.Zero) * MRand.NextFloat(2, 6);
            vel.Y -= 7;
            HarpisCommon.MakeEggShellParticle(pos, vel, IsFake);
        }
        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, Projectile.Center + Projectile.velocity, TriColorPalette.Moonly, new Vector2(3, 6));
        fac.particleCount /= 3;
        if (IsFake)
        {
            fac.particleCount *= 6;
            fac.scaleRange *= 2;
            fac.speedRange *= 2;
            FXUtil.ShakeCamera(Projectile.Center, 1024, 8);
        }
 
        fac.scaleRange *= 0.4F;
        ParticleUtils.CreateSwirlingDustCircle(fac);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        if (IsFake)
        {
            DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.DarkOrange with { A = 0 }, Color.Transparent, 0.14f);
            DrawUtilities.DrawBasicGlow(Main.spriteBatch, Projectile.Center, 0.25f, Color.DarkOrange * ExtraMath.Osc(0.5f, 1f, speed: 6));
        }
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.White, Color.Transparent, 0.4f);
        var drawer = Projectile.Drawer;
        if (Projectile.ai[1] == 2)
            drawer.scale *= ExtraMath.Osc(0.5f, 1f, 0, Projectile.identity);
        Main.spriteBatch.Draw(drawer);
        return false;
    }

    public void DrawToRenderTargets()
    {
        HarpisEggTrailRenderer.Projectiles.Add(Projectile.whoAmI);
        void DrawOutline(SpriteBatch sb)
        {
            var drawer = Projectile.Drawer;
            drawer.color = Projectile.hostile ? Color.Red : Color.Yellow;
            if (Projectile.ai[1] == 2)
                drawer.scale *= ExtraMath.Osc(0.5f, 1f, 0, Projectile.identity);
            Main.spriteBatch.Draw(drawer);
        }
        OutlineRenderer.Queue(DrawOutline);
    }
}
