using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.ElementalEnchantmentSystem;


public static partial class ElementalEnchanterHelper
{

    public static void UvilisParticles(ElementTrailParameters parameters)
    {
        float interpolant = parameters.Interpolant;
        var trailCache = parameters.TrailCache;
        var projectile = parameters.Projectile;

        int index = (int)(interpolant * trailCache.Length) % trailCache.Length;
        var pos3 = trailCache[index];
        if (Rnd.NextBool(1))
        {
            for(var i = 0; i < 2; i++)
            {
                var pos = pos3;
                pos += Rnd.NextVector2Circular(16, 16);
                var vel = MoonUtils.GetSpawnVelocity(interpolant, trailCache);
                vel *= 6;
                ParticleUtils.ElementalMagic.CreateUvilisSplash(pos, vel,
                    Rnd.NextFloat(0, 6.28f),
                    Rnd.NextFloat(1f, 1.3f),
                    Rnd.Next(25, 45));
            }
 
        }

        if (Rnd.NextBool(1))
        {

            var pos = pos3;
            pos += Rnd.NextVector2Circular(16, 16);
            var vel = MoonUtils.GetSpawnVelocity(interpolant, trailCache);
            vel *= 6;
            ParticleUtils.ElementalMagic.CreateUvilisDrip(pos, vel,
                Rnd.NextFloat(0, 6.28f),
                Rnd.NextFloat(0.2f, 0.5f),
                Rnd.Next(45, 65));
        }



        if (Rnd.NextBool(8))
        {

            var pos = pos3;
            pos += Rnd.NextVector2Circular(16, 16);
            var vel = MoonUtils.GetSpawnVelocity(interpolant, trailCache);
            vel *= 6;
            PS.TreasureSparkle.Spawn(new()
            {
                position = pos,
                velocity = vel,
                timeLeft = 90,
                scale = 1f
            });
        }



        if (Rnd.NextBool(8))
        {

            var pos = pos3;
            pos += Rnd.NextVector2Circular(16, 16);
            var vel = MoonUtils.GetSpawnVelocity(interpolant, trailCache);
            vel *= 6;
            vel += projectile.velocity * 0.3f;
            PS.HarmonicBubble.Spawn(new()
            {
                position = pos,
                velocity = vel,
                timeLeft = 30,
                color = Color.White,
                scale = 0.7f
            });
        }


        if (Rnd.NextBool(8))
        {

            var pos = pos3;
            pos += Rnd.NextVector2Circular(16, 16);
            var vel = MoonUtils.GetSpawnVelocity(interpolant, trailCache);
            vel *= 6;
            PS.HarmonicBubble.Spawn(new()
            {
                position = pos,
                velocity = vel,
                timeLeft = 60,
                color = Color.White,
                scale = 0.3f
            });
        }


        if (Rnd.NextBool(3))
        {
            var pos2 = pos3;
            pos2 += Rnd.NextVector2Circular(16, 16);
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos2,
                velocity = MoonUtils.GetSpawnVelocity(interpolant, trailCache),
                timeLeft = 30,
                color = Color.LightCyan.ToVector4(),
                innerColor = Color.SkyBlue.ToVector4(),
                outerColor = Color.DarkBlue.ToVector4(),
                scale = new Vector2(0.6F),
            });
        }


    }

    public static void DrawUvilisTrail(ElementTrailParameters parameters)
    {
        void DrawPixelatedUvilisTrail(GraphicsDevice gDevice)
        {
            Color GetTrailColor(float ratio)
            {
                return Color.Lerp(Color.LightSkyBlue, Color.DarkBlue, ratio);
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
            TrailDrawer.Draw(parameters.TrailCache, GetTrailColor, getTraildWidth, pass.Shader);
        }
 

        PixelationManager.QueuePrimitivesDrawAction(DrawPixelatedUvilisTrail, DrawLayer.OverNPCsAdditive);
    }
}
