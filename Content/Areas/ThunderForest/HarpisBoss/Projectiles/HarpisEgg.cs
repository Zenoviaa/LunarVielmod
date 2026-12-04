using Stellamod.Assets;
using Stellamod.Common;
using Stellamod.Common.Particles;
using Stellamod.Common.Shaders;
using Stellamod.Core.Pixelation;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static ReLogic.Peripherals.RGB.Corsair.CorsairDeviceGroup;
using static Stellamod.Core.AssetReferences.Assets.NoiseTextures;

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
        Projectile.hostile = true;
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
        return Projectile.ai[1] == 2;
    }
    public override void AI()
    {
        base.AI();
        if (Projectile.ai[1] != 2)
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
        
        if (Timer >= ArcTime || MoonUtils.QuickSolid(t.X, t.Y))
            Projectile.Kill();
    }
    
    void AI_NormalVelocity()
    {
        Timer++;
        if (MRand.NextBool(32))
        {
            HarpisCommon.MakeEggParticle(Projectile.Center + MRand.NextVector2Circular(32, 32), -Projectile.velocity.SafeNormalize(Vector2.Zero));
        }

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
            drawer.color = Color.Red;
            if (Projectile.ai[1] == 2)
                drawer.scale *= ExtraMath.Osc(0.5f, 1f, 0, Projectile.identity);
            Main.spriteBatch.Draw(drawer);
        }
        OutlineRenderer.Queue(DrawOutline);
    }
}
