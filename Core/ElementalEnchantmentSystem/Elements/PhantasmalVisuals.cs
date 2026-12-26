using Microsoft.Xna.Framework.Graphics.PackedVector;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using Stellamod.Core.SwingSystem;
using System;
using Terraria;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public static partial class ElementalEnchanterHelper
{

    public static void PhantasmalParticles(ElementTrailParameters parameters)
    {
        float interpolant = parameters.Interpolant;
        if (interpolant <= 0.2f)
            return;
        var trailCache = parameters.TrailCache;
        var projectile = parameters.Projectile;

        int index = (int)(interpolant * trailCache.Length) % trailCache.Length;
        var pos3 = trailCache[index];
        var alpha = 1f;
        if (parameters.Projectile.ModProjectile is BaseSwingProjectileV2 bp && bp.isPhantasmalProjectile)
            alpha *= 0.02f;
        if (Rnd.NextBool(3))
        {
            var pos = pos3;
            pos += Rnd.NextVector2Circular(32, 32);
            var vel = MoonUtils.GetSpawnVelocity(interpolant, trailCache);
            vel *= 2;
            var col = DrawUtilities.InterpolateColorArray(Rnd.NextFloat(0f, 1f), Color.Turquoise, Color.White);
            col *= Rnd.NextFloat(0.82f, 1f);
            col *= alpha;
            var scale = 0.55f;
            ParticleUtils.ElementalMagic.CreateSpiralSmokeBack(pos, vel, col,
               vel.ToRotation() + Rnd.NextFloat(0, 0.05f),
               (0.85f + Rnd.NextFloat(-0.15f, 0.15f)) * scale,
               24);
            ParticleUtils.ElementalMagic.CreateSpiralSmoke(pos, vel, col,
                vel.ToRotation() + Rnd.NextFloat(0, 0.05f),
                (0.85f + Rnd.NextFloat(-0.15f, 0.15f)) * scale,
                24);


        }
        if (Rnd.NextBool(8))
        {
            var pos = pos3;
            pos += Rnd.NextVector2Circular(32, 32);
            var vel = MoonUtils.GetSpawnVelocity(interpolant, trailCache);
            vel *= 2;
            var col = Color.White;
            col *= Rnd.NextFloat(0.82f, 1f);
            col *= alpha;
            var scale = 0.55f;
            ParticleUtils.ElementalMagic.CreateSpiralSmokeStars(pos, vel, col,
               vel.ToRotation() + Rnd.NextFloat(0, 0.05f),
               1f,
               24);



        }


    }

    public static void DrawPhantasmalTrail(ElementTrailParameters parameters)
    {
        void DrawPixelatedTrail(GraphicsDevice gDevice)
        {
            Color GetTrailColor(float ratio)
            {
                var alpha = 1F;
                if (parameters.Projectile.ModProjectile is BaseSwingProjectileV2 sp && sp.isPhantasmalProjectile)
                    alpha *= 1f;
                return Color.Lerp(Color.Transparent, Color.White, ratio) * alpha;
            }

            float GetTrailWidth(float ratio)
            {
                var scale = 1f;
                if (parameters.Projectile.ModProjectile is BaseSwingProjectileV2 sp && sp.isPhantasmalProjectile)
                    scale *= 2f;
                return MathHelper.SmoothStep(7, 56, ratio) * scale;
            }
            Func<float, float> getTraildWidth = GetTrailWidth;
            if (parameters.TrailWidthFunctionOverride != null)
            {
                getTraildWidth = parameters.TrailWidthFunctionOverride;
            }
            var pass = AssetReferences.Assets.Effects.ElementalEnchanter.EnchantedPhantasmalTrail.CreatePixelPass();
            pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
            pass.Parameters.time = Main.GlobalTimeWrappedHourly;
            pass.Parameters.distortionStrength = 0.035f;
            pass.Parameters.trailTex = new()
            {
                Texture = AssetReferences.Assets.GlowMasks.DeeyaTrail.Asset.Value,
                Sampler = SamplerState.PointWrap
            };
            pass.Apply();
            TrailDrawer.Draw(parameters.TrailCache, GetTrailColor, getTraildWidth, pass.Shader);
        }


        PixelationManager.QueuePrimitivesDrawAction(DrawPixelatedTrail, DrawLayer.OverNPCsAdditive);
    }
}
