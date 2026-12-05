using Stellamod.Common.ScreenEffectsSystem;
using Stellamod.Content.Areas.PunkerTown.BossesPT.Steamroller;
using Stellamod.Common.Camera;
using Stellamod.Common.Palettes;
using Stellamod.Common.Particles;
using Stellamod.Effects.ScreenRipples;
using Stellamod.Visual.Particles;
using Terraria;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Helpers;

public static class FXUtil
{
    public static GlowDonutParticle GlowDonut(Vector2 position, Vector2 velocity, Color innerColor, Color outerColor, Color fadeToColor, float scale = 1f)
    {
        var gp = LegacyParticle.NewParticle<GlowDonutParticle>(position, velocity);
        gp.innerColor = innerColor;
        gp.outerColor = outerColor;
        gp.fadeToColor = fadeToColor;
        gp.Scale = scale;
        return gp;
    }
    public static DustParticle GlowDust(Vector2 position, Vector2 velocity, DustParticleSpawnParams? spawnParams = null)
    {
        return DustParticle.Spawn(position, velocity, spawnParams);
    }

    public static void SetZoomTarget(float targetZoomMultiplier)
    {
        CameraZoomSystem.TargetZoomMultiplier = targetZoomMultiplier;
    }
    public static void MakeSoilParticle(in Vector2 position, in Vector2 velocity)
    {
        if (Main.netMode == NetmodeID.Server)
            return;
        Vector2 spawnPosition = position;
        Vector2 spawnVelocity = velocity;
        ModContent.GetInstance<FlyingSoilSystem>().NewSoil(spawnPosition, spawnVelocity);
    }
    public static void ApplyPrismaticPull(Vector2 worldCenter, float strength, float alpha)
    {
        if (Main.netMode == NetmodeID.Server)
            return;
        var eff = ModContent.GetInstance<PrismaticPullScreenEffect>();
        eff.isActive = true;
        eff.strength = strength;
        eff.worldCenter = worldCenter;
        eff.alpha = alpha;
    }

    public static void ApplyContrastBrightness(float contrast, float brightness)
    {
        var config = ModContent.GetInstance<LunarVeilClientConfig>();
        if (!config.DramaticEffects)
            return;
        if (Main.netMode == NetmodeID.Server)
            return;
        var eff = ModContent.GetInstance<ContrastBrightnessScreenEffect>();
        eff.isActive = true;
        eff.contrast = contrast;
        eff.brightness = brightness;
    }

    public static void ApplyContrast(float strength)
    {
        if (Main.netMode == NetmodeID.Server)
            return;
        SpecialEffectsPlayer effectsPlayer = Main.LocalPlayer.GetModPlayer<SpecialEffectsPlayer>();
        effectsPlayer.darknessCurve = strength;
    }

    public static void ApplyVignette(float strength, float opacity = 1, float timer = -1)
    {
        if (Main.netMode == NetmodeID.Server)
            return;
        ScreenShaderSystem shaderSystem = ModContent.GetInstance<ScreenShaderSystem>();
        shaderSystem.VignetteScreen(strength, opacity, timer);
    }
    public static void CreateRipple(Vector2 position)
    {
        if (Main.netMode == NetmodeID.Server)
            return;
        RippleRenderer rippleRenderer = ModContent.GetInstance<RippleRenderer>();
        rippleRenderer.CreateRipple(position);
    }

    public static void SimpleImpactEffect(Vector2 startPosition, Vector2 velocity, int numParticles, Color innerColor, Color glowColor, Color outerGlowColor)
    {
        Vector2 inverseVelocity = velocity.SafeNormalize(Vector2.Zero) * 2;
        float spreadRange = MathHelper.ToRadians(80);
        for (int n = 0; n < numParticles; n++)
        {
            Vector2 particleVelocity = inverseVelocity.RotateRandom(spreadRange);
            Vector2 particlePosition = startPosition;
            particlePosition += inverseVelocity * 8;
            Vector2 centerPosition = particlePosition;

            particlePosition += Main.rand.NextVector2Circular(32, 32);

            Vector2 rotateRefPosition = startPosition + velocity * 64;
            Vector2 impactVelocity = rotateRefPosition - particlePosition;
            impactVelocity = impactVelocity.SafeNormalize(Vector2.Zero);

            var particle = GlowCircleLongBoom(particlePosition, innerColor, glowColor, outerGlowColor, duration: 15, baseSize: Main.rand.NextFloat(0.06f, 0.12f));
            particle.Velocity = impactVelocity;
            particle.Rotation = particle.Velocity.ToRotation();
        }
    }

    public static GlowDonutParticle GlowDonutParticle(Vector2 position, Vector2 velocity, Color innerColor, Color outerColor, Color fadeToColor, bool distortOut = false)
    {
        GlowDonutParticle particle = LegacyParticle.NewParticle<GlowDonutParticle>(position, Vector2.Zero);
        particle.Velocity = velocity;
        particle.innerColor = innerColor;
        particle.outerColor = outerColor;
        particle.fadeToColor = fadeToColor;
        particle.distortOut = distortOut;
        return particle;
    }
    public static GlowFragmentParticle GlowFragmentParticle(Vector2 position, Vector2 velocity, Color innerColor, Color outerColor, Color fadeToColor, bool distortOut = false)
    {
        GlowFragmentParticle particle = LegacyParticle.NewParticle<GlowFragmentParticle>(position, Vector2.Zero);
        particle.Velocity = velocity;
        particle.innerColor = innerColor;
        particle.outerColor = outerColor;
        particle.fadeToColor = fadeToColor;
        particle.distortOut = distortOut;
        return particle;
    }

    public static GlowStretchParticle GlowStretch(Vector2 position, Vector2 velocity)
    {
        GlowStretchParticle particle = LegacyParticle.NewParticle<GlowStretchParticle>(position, Vector2.Zero);
        particle.Velocity = velocity;
        //The inside color of the circle
        particle.InnerColor = Color.White;

        //The main color it fades to
        particle.GlowColor = Color.LightCyan;

        //The final color it fades to
        particle.OuterGlowColor = Color.DarkBlue;

        //How long to last
        particle.Duration = 15;

        //How big the circle is, don't make it too big or it'll go outside the square
        particle.BaseSize = 0.06f;
        particle.Pixelation = 0.0015f;
        return particle;
    }

    public static GlowSpikeParticle GlowSpikeBoom(Vector2 position, Color innerColor, Color glowColor, Color outerGlowColor, float duration = 15f, float baseSize = 0.12f)
    {
        GlowSpikeParticle boomParticle = LegacyParticle.NewParticle<GlowSpikeParticle>(position, Vector2.Zero);
        //The inside color of the circle
        boomParticle.InnerColor = innerColor;

        //The main color it fades to
        boomParticle.GlowColor = glowColor;

        //The final color it fades to
        boomParticle.OuterGlowColor = outerGlowColor;

        //How long to last
        boomParticle.Duration = duration;

        //How big the circle is, don't make it too big or it'll go outside the square
        boomParticle.BaseSize = baseSize;
        boomParticle.Pixelation = 0.0015f;
        return boomParticle;
    }

    public static GlowCircleLongBoomParticle GlowCircleLongBoom(Vector2 position, Color innerColor, Color glowColor, Color outerGlowColor, float duration = 15f, float baseSize = 0.12f)
    {
        GlowCircleLongBoomParticle boomParticle = LegacyParticle.NewParticle<GlowCircleLongBoomParticle>(position, Vector2.Zero);
        //The inside color of the circle
        boomParticle.InnerColor = innerColor;

        //The main color it fades to
        boomParticle.GlowColor = glowColor;

        //The final color it fades to
        boomParticle.OuterGlowColor = outerGlowColor;

        //How long to last
        boomParticle.Duration = duration;

        //How big the circle is, don't make it too big or it'll go outside the square
        boomParticle.BaseSize = baseSize;
        boomParticle.Pixelation = 0.0015f;
        return boomParticle;
    }
    public static GlowCircleDetailedBoomParticle1 GlowCircleDetailedBoom1(Vector2 position, Color innerColor, Color glowColor, Color outerGlowColor, float duration = 15f, float baseSize = 0.12f)
    {
        GlowCircleDetailedBoomParticle1 boomParticle = LegacyParticle.NewParticle<GlowCircleDetailedBoomParticle1>(position, Vector2.Zero);
        //The inside color of the circle
        boomParticle.InnerColor = innerColor;

        //The main color it fades to
        boomParticle.GlowColor = glowColor;

        //The final color it fades to
        boomParticle.OuterGlowColor = outerGlowColor;

        //How long to last
        boomParticle.Duration = duration;

        //How big the circle is, don't make it too big or it'll go outside the square
        boomParticle.BaseSize = baseSize;
        boomParticle.Pixelation = 0.0015f;
        return boomParticle;
    }
    public static GlowCircleBoomParticle GlowCircleBoom(Vector2 position, Color innerColor, Color glowColor, Color outerGlowColor, float duration = 15f, float baseSize = 0.12f)
    {
        GlowCircleBoomParticle boomParticle = LegacyParticle.NewParticle<GlowCircleBoomParticle>(position, Vector2.Zero);
        //The inside color of the circle
        boomParticle.InnerColor = innerColor;

        //The main color it fades to
        boomParticle.GlowColor = glowColor;

        //The final color it fades to
        boomParticle.OuterGlowColor = outerGlowColor;

        //How long to last
        boomParticle.Duration = duration;

        //How big the circle is, don't make it too big or it'll go outside the square
        boomParticle.BaseSize = baseSize;
        boomParticle.Pixelation = 0.0015f;
        return boomParticle;
    }
    public static void FocusCamera(Vector2 position, float duration, string uniqueIdentity = null)
    {
        FocusCameraModifier focusCameraModifier = new FocusCameraModifier(position, duration, uniqueIdentity);
        Main.instance.CameraModifiers.Add(focusCameraModifier);
    }

    public static void FocusCamera(Entity entity, float duration, string uniqueIdentity = null)
    {
        FocusCameraModifier focusCameraModifier = new FocusCameraModifier(entity, duration, uniqueIdentity);
        Main.instance.CameraModifiers.Add(focusCameraModifier);
    }
    public static void ShakeCamera(Vector2 position, float distance, float strength, string uniqueIdentity = null)
    {
        ScreenshakeCameraModifier screenshakeCameraModifier = new ScreenshakeCameraModifier(
            position,
            distance,
            strength,
            uniqueIdentity);
        Main.instance.CameraModifiers.Add(screenshakeCameraModifier);
    }

    public static void PunchCamera(Vector2 startPosition, Vector2 direction, float strength, float vibrationCyclesPerSecond, int frames, float distanceFallOff = -1, string uniqueIdentity = null)
    {
        PunchCameraModifier punchCameraModifier = new PunchCameraModifier(
            startPosition,
            direction,
            strength,
            vibrationCyclesPerSecond,
            frames,
            distanceFallOff,
            uniqueIdentity);
        Main.instance.CameraModifiers.Add(punchCameraModifier);
    }
}
