using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.ElementalEnchantmentSystem;



public static partial class ElementalEnchanterHelper
{

    public static void DeeyaParticles(ElementTrailParameters parameters)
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
            ParticleUtils.ElementalMagic.CreateDeeyaBit(pos, vel,
                Rnd.NextFloat(0, 6.28f),
                Rnd.NextFloat(0.4f, 0.78f),
                Rnd.Next(25, 45));

        }
    }

    public static void DrawDeeyaTrail(ElementTrailParameters parameters)
    {
        void DrawPixelatedTrail(GraphicsDevice gDevice)
        {
            Color GetTrailColor(float ratio)
            {
                return Color.Lerp(Color.Transparent, Color.White, ratio);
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
            var pass = AssetReferences.Assets.Effects.ElementalEnchanter.EnchantedDeeyaTrail.CreatePixelPass();
            pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
            pass.Parameters.time = Main.GlobalTimeWrappedHourly;
            pass.Parameters.distortionStrength = 0.035f;
            pass.Parameters.leftColor = Color.Red.ToVector4();
            pass.Parameters.rightColor = Color.DarkViolet.ToVector4();
            pass.Parameters.trailTex = new()
            {
                Texture = AssetReferences.Assets.GlowMasks.DeeyaTrail.Asset.Value,
                Sampler = SamplerState.PointWrap
            };
            pass.Parameters.noiseTex = new()
            {
                Texture = AssetReferences.Assets.Noise.PerlinBlurred.Asset.Value,
                Sampler = SamplerState.PointWrap
            };

            pass.Apply();
            TrailDrawer.Draw(parameters.TrailCache, GetTrailColor, getTraildWidth, pass.Shader);
        }
 

        PixelationManager.QueuePrimitivesDrawAction(DrawPixelatedTrail, DrawLayer.OverNPCsWithOutline);
    }
}
