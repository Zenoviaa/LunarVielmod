using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using Stellamod.Core.SwingSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public static partial class ElementalEnchanterHelper
{

    public static void PhantasmalParticles(ElementTrailParameters parameters)
    {
        float interpolant = parameters.Interpolant;
        var trailCache = parameters.TrailCache;
        var projectile = parameters.Projectile;

        int index = (int)(interpolant * trailCache.Length) % trailCache.Length;
        var pos3 = trailCache[index];
        if (Rnd.NextBool(1))
        {
            var pos = pos3;
            pos += Rnd.NextVector2Circular(16, 16);
            var vel = MoonUtils.GetSpawnVelocity(interpolant, trailCache);
            vel *= 6;
            var col = DrawUtilities.InterpolateColorArray(Rnd.NextFloat(0f, 1f), Color.White, Color.Turquoise, Color.DarkBlue);
            ParticleUtils.ElementalMagic.CreateSpiralSmoke(pos, vel, col,
                Rnd.NextFloat(0, 6.28f),
                Rnd.NextFloat(0.3f, 0.6f),
                Rnd.Next(15, 35));


        }
    }

    public static void DrawPhantasmalTrail(ElementTrailParameters parameters)
    {
        void DrawPixelatedTrail(GraphicsDevice gDevice)
        {
            Color GetTrailColor(float ratio)
            {
                var alpha = 1F;
                if (parameters.Projectile.ModProjectile is BaseSwingProjectileV2 sp && sp.isAfterImageProjectile)
                    alpha *= 0.4f;
                return Color.Lerp(Color.Transparent, Color.White, ratio) * alpha;
            }

            float GetTrailWidth(float ratio)
            {
                return MathHelper.SmoothStep(7, 56, ratio);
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
