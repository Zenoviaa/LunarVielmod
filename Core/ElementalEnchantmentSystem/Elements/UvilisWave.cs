using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public class UvilisWave : ModProjectile, IDrawToRenderTarget
{
    ref float Timer => ref Projectile.ai[0];
    public override string Texture => AssetReferences.Assets.GlowMasks.UvilisWave.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(32);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.LocalHitOnce = true;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.light = 0.5f;
        Projectile.width = Projectile.height = 64;
        Projectile.friendly = true;
        Projectile.timeLeft = 90;
        Projectile.extraUpdates = 2;
    }

    public override void AI()
    {
        base.AI();

        Timer++;
        if(Timer == 1)
        {
            var wet = AssetReferences.Assets.Sounds.UvilisCast.Asset with { PitchVariance = 0.6f, Volume = 0.3f };
            SoundEngine.PlaySound(wet, Projectile.position);
        }
        if(Timer % 4 == 0)
        {
            ParticleUtils.ElementalMagic.CreateUvilisDrip(Projectile.Center + Rnd.NextVector2Circular(32, 32), -Projectile.velocity.RotatedByRandom(0.5f).Resize(4),
                Rnd.NextFloat(0.5f, 6.28f), 
                Rnd.NextFloat(0.4f, 0.6f),
                Rnd.NextFloat(15, 30));
        }
        if (Timer % 8 == 0)
        {
            var pos = Projectile.Center;
            pos += Rnd.NextVector2Circular(16, 16);
            var vel = Rnd.NextVector2Circular(2, 2);
            PS.HarmonicBubble.Spawn(new()
            {
                position = pos,
                velocity = vel,
                timeLeft = 30,
                color = Color.White,
                scale = 0.7f
            });
        }
        ParticleUtils.ElementalMagic.CreateUvilisSplash(Projectile.Center + Rnd.NextVector2Circular(32, 32), -Projectile.velocity.RotatedByRandom(0.5f).Resize(4),
             Rnd.NextFloat(0.5f, 6.28f),
             Rnd.NextFloat(0.4f, 0.6f),
             Rnd.NextFloat(25, 65));

        Projectile.scale = MathHelper.Lerp(1f, 0.8f, EasingFunction.InSine(Timer / 90F)) * 0.5f;
        Projectile.velocity *= 0.96f;
        Projectile.rotation = Projectile.velocity.ToRotation();
    }
    
    void DrawWaterTrail(GraphicsDevice gDevice)
    {
        Color GetTrailColor(float ratio)
        {
            return Color.Lerp(Color.LightSkyBlue, Color.DarkBlue, ratio) * EasingFunction.QuadraticBump(ratio);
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
        using(sb.Ctx(sb.Parameters with { effect = pass.Shader }))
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

    public void DrawToRenderTargets()
    {
 
    }
}
