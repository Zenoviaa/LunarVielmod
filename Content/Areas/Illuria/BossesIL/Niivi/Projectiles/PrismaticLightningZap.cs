using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Core.Shaders;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi.Projectiles;

public class PrismaticLightningZap : ModProjectile,
    IDrawToRenderTarget
{
    public struct Branch
    {
        public Vector2[] points;
    }
    short[] _indices;
    Branch[] _branches;
    int _seed;
    UnifiedRandom Random => field ??= new();
    enum AIState : byte
    {
        Strike
    }

    float _timer;
    float StrikeTime => 45;
    float StrikeProgress => (_timer / StrikeTime);
    Vector2 StrikeStart => Projectile.Center;
    Vector2 StrikeEndPoint => Projectile.Center + Projectile.velocity;
    public override string Texture => ModType.NoTexture;
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.Write(_timer);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _timer = reader.ReadSingle();
    }

    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
    {
        return false;
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4800;
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.hostile = false;
        Projectile.timeLeft = 360;
        Projectile.light = 0.6F;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override void AI()
    {
        base.AI();
        if (_seed == 0)
            _seed = Main.rand.Next(1, 10000);
        AI_Strike();
        Projectile.rotation = Projectile.velocity.ToRotation();
    }

    void CreateBranches()
    {
        Random.SetSeed(_seed);
        _branches = new Branch[Random.Next(4, 7)];
        for (var i = 0; i < _branches.Length; i++)
        {
            _branches[i].points = new Vector2[32];
            Vector2 start;
            Vector2 end;
            if (i == 0)
            {
                start = StrikeStart;
                end = StrikeEndPoint;
            }
            else
            {
                var ratio = Random.NextFloat(0.2f, 0.7F);
                start = _branches[0].points[Random.Next(0, 7)];
                end = start + Projectile.velocity.Resize(Random.NextFloat(100, 512)).RotatedBy(Random.NextFloat(-0.5F, 0.5F));
            }

            MoonUtils.CreateLightningBoltBranch(ref _branches[i].points, start, end, _branches[i].points.Length, 1.5F, Random);
        }
    }


    Color NextRandomDustColor()
    {
        Color dustColor = Color.DeepSkyBlue;
        dustColor.ScrollHue(Main.rand.NextFloat(-360, 360));
        return dustColor;
    }

    SoundStyle NextRandomZapSound()
    {
        SoundStyle sound;
        switch (Main.rand.Next(3))
        {
            default:
                sound = AssetReferences.Assets.Sounds.Dreadmire_LightingRain1.Asset;
                break;
            case 1:
                sound = AssetReferences.Assets.Sounds.Dreadmire_LightingRain2.Asset;
                break;
            case 2:
                sound = AssetReferences.Assets.Sounds.Dreadmire_LightingRain3.Asset;
                break;
        }
        sound.Volume = 0.4f;
        sound.PitchVariance = 1F;
        return sound;
    }



    void CreateLightningDustParticlesBetweenStartAndEnd()
    {
        //Initial big flash
        FXUtil.ShakeCamera(Projectile.Center, 1024, 16);

        var glowColor = NextRandomDustColor();
        var dimColor = Color.Lerp(glowColor, Color.Black, 0.4f);


        //swirling bit dust
        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(
            Projectile.Center,
            Projectile.Center + Projectile.velocity,
            TriColorPalette.Moonly,
            new Vector2(5, 25));
        fac.particleCount *= 2;
        ParticleUtils.CreateSwirlingDustBurst(fac);


        //I love this little dust
        for (var i = 0; i < 16; i++)
        {
            var ratio = Main.rand.NextFloat();
            var pos = Vector2.Lerp(StrikeStart, StrikeEndPoint, ratio);
            var vel = Projectile.velocity.RotatedByRandom(0.5f).Resize(Main.rand.NextFloat(6F, 25F));
            PS.GlowDust.Spawn(new()
            {
                position = pos,
                velocity = vel,
                color = NextRandomDustColor() with { A = 0 },
                timeLeft = Main.rand.Next(60, 120),
                scale = Main.rand.NextFloat(0.6f, 1f) * 0.2f,
            });
        }

    }

    void AI_Strike()
    {
        _timer++;
        if (_timer == 1)
        {
            var zapSound = NextRandomZapSound();
            SoundEngine.PlaySound(zapSound);
            CreateLightningDustParticlesBetweenStartAndEnd();

        }

        if (_timer <= 30)
            Projectile.hostile = true;
        else
            Projectile.hostile = false;

        if (_timer >= StrikeTime)
        {
            Projectile.Kill();
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }

    float GetTrailWidth(float ratio)
    {
        var w = 36 * MathHelper.SmoothStep(1f, 0.4f, ratio) * MathHelper.SmoothStep(1f, 0f, StrikeProgress) * MathHelper.Lerp(0f, 1f, EasingFunction.OutExpo(ratio));
        return w;
    }
    float GetTrailWidth2(float ratio)
    {
        var w = 36 * MathHelper.SmoothStep(1f, 0.4f, ratio) * MathHelper.SmoothStep(1f, 0f, StrikeProgress) * MathHelper.Lerp(0f, 1f, EasingFunction.OutExpo(ratio));
        w *= 10;
        return w;
    }
    float GetTrailWidth3(float ratio)
    {
        return GetTrailWidth2(ratio) * 1.2f;
    }
    float GetTrailWidth4(float ratio)
    {
        var w = 36 * MathHelper.SmoothStep(1f, 0.4f, ratio) * MathHelper.SmoothStep(1f, 0f, StrikeProgress) * MathHelper.Lerp(0f, 1f, EasingFunction.OutExpo(ratio));
        w *= 7;
        return w;
    }
    Color GetTrailColor(float ratio)
    {

        Color glowColor = Color.DarkBlue;
        // glowColor.ScrollHue(360 * ratio);

        //I wanna make it flicker violenty for a few frames and go back to it's like bloom color
        glowColor = Color.Lerp(glowColor, Color.White, ExtraMath.Osc(0f, 1f, speed: 40) * MathHelper.SmoothStep(1f, 0f, StrikeProgress));
        return glowColor;
    }
    Color GetTrailColorTelegraph(float ratio)
    {

        Color glowColor = Color.DarkBlue;
        // glowColor.ScrollHue(360 * ratio);

        //I wanna make it flicker violenty for a few frames and go back to it's like bloom color
        glowColor = Color.Lerp(glowColor, Color.White, ExtraMath.Osc(0f, 1f, speed: 40) * MathHelper.SmoothStep(1f, 0f, StrikeProgress));
        glowColor *= 0.25F;
        return glowColor;
    }
    void DrawLightningBolt(GraphicsDevice gDevice)
    {
        CreateBranches();
        //Draw all branches
        List<VertexPositionColorTexture> batch = new();
        for (var i = 0; i < _branches.Length; i++)
        {
            ref var branch = ref _branches[i];

            batch.AddRange(DrawUtilities.PrepareSimpleTrailingNoSmoothing(branch.points, GetTrailColor, GetTrailWidth));

        }
        //Main.NewText(_branches.Length);
        _indices ??= DrawUtilities.PrepareIndicesForDrawing(batch.Count / 4);
        var pass = AssetReferences.Assets.Effects.Darkspace.WondrousLightningStrike.CreatePrimitivesPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
        pass.Parameters.distortionStrength = 0.05f;
        pass.Parameters.spriteTexture = AssetReferences.Assets.LaserTextures.TexturedLaser.Asset.Value;
        pass.Parameters.noiseTexture = AssetReferences.Assets.Noise.PainterlyNoise.Asset.Value;
        pass.Apply();
        DrawUtilities.DrawUserIndexedPrimitivesWithEffect(batch.ToArray(), _indices, pass.Shader);
        //  TrailDrawer.Draw(, GetTrailColor, GetTrailWidth, pass.Shader);
    }
    void DrawLightningBoltEndPoint(SpriteBatch sb, Vector2 sp)
    {
        if (_branches == null)
            return;


        for (var i = 0; i < _branches.Length; i++)
        {
            ref var branch = ref _branches[i];
            var pos = branch.points[branch.points.Length - 1];
            var glowDrawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset);
            glowDrawer.worldPosition = pos;
            glowDrawer.scale *= MathHelper.Lerp(0.15F, 0f, StrikeProgress);
            glowDrawer.color = Color.Lerp(Color.BlueViolet, Color.Transparent, StrikeProgress);
            glowDrawer.color.A = 0;
            sb.Draw(glowDrawer);

            glowDrawer.scale *= 0.5F;
            glowDrawer.color = Color.Lerp(Color.White, Color.Transparent, StrikeProgress);
            glowDrawer.color.A = 0;
            sb.Draw(glowDrawer);
        }
        //  TrailDrawer.Draw(, GetTrailColor, GetTrailWidth, pass.Shader);
    }

    void DrawPixelated2(GraphicsDevice gd)
    {
        DrawLightningBolt(gd);
    }
    void DrawPixelated(SpriteBatch sb)
    {
        using var rt = RT.Context(RenderTargets.ScreenTarget);
        using var halfSizeRT = RT.Context(RenderTargets.HalfScreenTarget);
        sb.EndOut(out var oldParameters);
        using (RT.Clear(rt, Color.Transparent))
        {
            sb.Begin(oldParameters with { matrix = Matrix.Identity });
            DrawLightningBoltEndPoint(sb, Main.screenPosition);
            sb.End();
            sb.GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            DrawLightningBolt(sb.GraphicsDevice);
        }

        using (RT.Clear(halfSizeRT, Color.Transparent))
        {
            sb.Begin(oldParameters with { matrix = Matrix.Identity });
            sb.Draw(rt, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 0.5F, SpriteEffects.None, 0);
            sb.End();
        }

        sb.Begin(oldParameters);
        sb.Draw(halfSizeRT, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 2, SpriteEffects.None, 0);
    }
    public void DrawToRenderTargets()
    {
        PixelationManager.QueuePrimitivesDrawAction(DrawPixelated2);
       // DrawLayerHooks.OverWaterDrawActions2.Enqueue(DrawPixelated);
    }
}
