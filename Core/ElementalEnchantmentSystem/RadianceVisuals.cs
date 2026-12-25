using Stellamod.Core.Palettes;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public static partial class ElementalEnchanterHelper
{

    public static void RadianceParticles(ElementTrailParameters parameters)
    {
        float interpolant = parameters.Interpolant;
        var trailCache = parameters.TrailCache;
        var projectile = parameters.Projectile;

        int index = (int)(interpolant * trailCache.Length) % trailCache.Length;
        var pos3 = trailCache[index];

        if (Rnd.NextBool(5) && projectile.owner == Main.myPlayer)
        {
            Projectile.NewProjectile(projectile.GetSource_FromAI(), projectile.Center, projectile.rotation.ToRotationVector2() * 2,
                ModContent.ProjectileType<RadianceProj>(), 1, projectile.knockBack, projectile.owner);
        }

        if (Rnd.NextBool(1))
        {

            var pos = pos3;
            ParticleUtils.ElementalMagic.CreateFireSmoke(pos,
                Rnd.NextVector2Circular(1, 1),
                Rnd.NextFloat(0, 6.28f),
                Rnd.NextFloat(0.2f, 0.5f),
                Rnd.Next(5, 15));
        }
        if (Rnd.NextBool(7))
        {

            var pos = pos3;
            ParticleUtils.ElementalMagic.CreateFireGlow(pos,
                Rnd.NextVector2Circular(1, 1),
                Rnd.NextFloat(0, 6.28f),
                Rnd.NextFloat(1f, 1f),
                Rnd.Next(20, 36));
        }
        if (Rnd.NextBool(3))
        {



            var vel = MoonUtils.GetSpawnVelocity(interpolant, trailCache);
            vel *= 6;
            ParticleUtils.ElementalMagic.CreateFlameParticle(pos3, vel,
                Rnd.NextFloat(0, 6.28f),
                Rnd.NextFloat(0.8f, 1f),
                Rnd.Next(45, 65));
        }
        if (Rnd.NextBool(2))
        {

            var pos = pos3;
            pos += Rnd.NextVector2Circular(16, 16);
            var vel = MoonUtils.GetSpawnVelocity(interpolant, trailCache);
            vel *= 6;
            ParticleUtils.ElementalMagic.CreateFlameParticle(pos, vel,
                Rnd.NextFloat(0, 6.28f),
                Rnd.NextFloat(0.2f, 0.5f),
                Rnd.Next(45, 65));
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
                color = Color.OrangeRed.ToVector4(),
                innerColor = Color.Gold.ToVector4(),
                outerColor = Color.DarkRed.ToVector4(),
                scale = new Vector2(0.6F),
            });
        }
        if (Rnd.NextBool(6))
        {
            var pos2 = projectile.Center;
            pos2 += Rnd.NextVector2Circular(16, 16);
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos2,
                velocity = MoonUtils.GetSpawnVelocity(interpolant, trailCache),
                timeLeft = 30,
                color = Color.Yellow.ToVector4(),
                innerColor = Color.Gold.ToVector4(),
                outerColor = Color.DarkRed.ToVector4(),
                scale = new Vector2(0.9F),
            });
        }

    }

    public static void DrawRadianceTrail(ElementTrailParameters parameters)
    {
        void DrawPixelatedRadianceTrail(GraphicsDevice gDevice)
        {
            Color GetTrailColor(float ratio)
            {
                return DrawUtilities.InterpolateColorArray(ratio,
                    Color.White, Color.Goldenrod) * 5.0F;
            }

            float GetTrailWidth(float ratio)
            {
                return MathHelper.SmoothStep(7, 46, ratio);
            }
            Func<float, float> getTraildWidth = GetTrailWidth;
            if (parameters.TrailWidthFunctionOverride != null)
            {
                getTraildWidth = parameters.TrailWidthFunctionOverride;
            }
            var pass = AssetReferences.Assets.Effects.ElementalEnchanter.EnchantedRadianceTrail.CreatePass0();
            pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
            pass.Parameters.time = Main.GlobalTimeWrappedHourly;
            pass.Parameters.distortionStrength = 0.12f;
            pass.Parameters.insideColor = Color.Lerp(Color.Yellow, Color.OrangeRed, 0.13f).ToVector4();
            pass.Parameters.outsideColor = Color.Red.ToVector4();
            pass.Parameters.trailTex = new()
            {
                Texture = AssetReferences.Assets.LaserTextures.EnchantedRadianceTrail.Asset.Value,
                Sampler = SamplerState.PointWrap
            };
            pass.Parameters.noiseTex = new()
            {
                Texture = AssetReferences.Assets.Noise.PerlinBlurred.Asset.Value,
                Sampler = SamplerState.PointWrap
            };
            pass.Parameters.ColorSpectrumTexture =
                PaletteAssets.FromPaletteFile(PaletteAssets.FIREBREATH).Value.ColorAtlas;
            pass.Apply();
            TrailDrawer.Draw(parameters.TrailCache, GetTrailColor, getTraildWidth, pass.Shader);
        }


        PixelationManager.QueuePrimitivesDrawAction(DrawPixelatedRadianceTrail, DrawLayer.OverNPCsAdditive);
    }
}
