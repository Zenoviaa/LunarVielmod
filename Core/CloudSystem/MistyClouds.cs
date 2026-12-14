using Stellamod.Core.Palettes;
using Stellamod.Core.Particles;
using Stellamod.Core.Rendering.RTs;
using System;
using Terraria;

namespace Stellamod.Core;

public class MistyClouds : NoSwapParticleUpdater<MistyClouds.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 scale;
        public float birthDate;
        public float xSpeed;
        public byte frame;
        public float depth;
        public float alpha;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }

    float _sunStrength;
    Color _tintColor;
    Color _colorOfTheClouds;
    public bool isBack;
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 4, Texture = AssetReferences.Assets.Textures.Ambient.CloudsMist.KEY };
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)MRand.Next(0, 4);
        particle.birthDate = (float)Main.GameUpdateCount;
    }
    public override int GetPoolSize()
    {
        return 256;
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        float windSpeed = Main.windSpeedCurrent;
        windSpeed = -0.5f;
        Vector2 parallaxDiff = Main.screenPosition - Main.screenLastPosition;

        _sunStrength = MathHelper.Lerp(_sunStrength, Main.dayTime ? 1f : 0.2f, 0.03f);
        for (var i = 0; i < _particles.Length; i++)
        {
            ref var particle = ref _particles[i];
            if (particle.timeLeft <= 0)
                continue;

            float targetXSpeed = MathHelper.Lerp(0.01f, 2f, particle.depth) * windSpeed;
            particle.xSpeed = MathHelper.Lerp(particle.xSpeed, targetXSpeed, 0.1f);
            particle.position.X += particle.xSpeed;
            float px = -parallaxDiff.X * (particle.depth);
            px *= 0.1f;
            particle.position.X += px;
            particle.timeLeft--;
            particle.alpha++;

        }
        Color darkTintColor = Color.DarkGray.Towards(Color.Black, 0.5f);
        Color targetTintColor = Color.White;
        Color targetCloudColor = AtmosphereOverhaul.ColorOfTheClouds;
        if (!Main.dayTime)
        {
            targetTintColor = darkTintColor;
            targetCloudColor = Color.White;
        }
        else
        {
            var step = Main.dayLength / 4;
            var ratio = (float)Main.time / (float)step;
            targetTintColor = Color.Lerp(darkTintColor, targetTintColor, ratio);
        }
        _colorOfTheClouds = Color.Lerp(_colorOfTheClouds, targetCloudColor, 0.1f);
        _tintColor = Color.Lerp(_tintColor, targetTintColor, 0.1f);
    
    }

    public override float GetActiveDelay()
    {
        return 480;
    }

    public void DrawWithBits(SpriteBatch spriteBatch, Vector2 screenPos, CloudBit bits)
    {
        spriteBatch.EndOut(out var oldParameters);

        using var rt = RT.Context(RenderTargets.ScreenTarget);

        using (RT.Clear(rt, Color.Transparent))
        {
            using (spriteBatch.Ctx(spriteBatch.Parameters with { matrix = Matrix.Identity }))
            {
                var framing2 = GetParticleFrame(0);
                bits.Draw(Main.spriteBatch, Main.screenPosition);
                for (var i = 0; i < _particles.Length; i++)
                {
                    ref var particle = ref _particles[i];
                    if (particle.timeLeft <= 0)
                        continue;

                    var drawer = SpritebatchDrawer.FromTextureWhite(framing2.texture);
                    var framing = GetParticleFrame(particle.frame);
                    drawer.sourceRect = framing.frame;
                    drawer.CenterOrigin();
                    drawer.worldPosition = particle.position;
                    drawer.color = Color.Lerp(_colorOfTheClouds, Color.White, 0.75f);
                    drawer.color *= 0.27f;
                    float easeOut = EasingFunction.InOutSine((float)particle.timeLeft / 120F);
                    float easeIn = EasingFunction.InOutSine((float)particle.alpha / 120F);
                    drawer.color *= easeOut * easeIn;
                    drawer.scale *= new Vector2(1f, 0.75f) * particle.scale;
                    spriteBatch.Draw(drawer);
                }
   
            }
        }

        //Draw to screen with dithering and palette
        var pass = AssetReferences.Assets.Effects.Generic.MistPostProcess.CreateScreenPass();
        var ditherTex = AssetReferences.Assets.Dithering.Dither8x8DoubleScaled.Asset;
        var noiseTex = AssetReferences.Assets.NoiseTextures.PerlinNoise.Asset;
        pass.Parameters.ditherSampler = new()
        {
            Texture = ditherTex.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Parameters.noiseSampler = new()
        {
            Texture = noiseTex.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.ditherTexelSize = ditherTex.GetTexelSize();
        pass.Parameters.noiseTexelSize = noiseTex.GetTexelSize();
        pass.Parameters.screenOffset = Main.screenPosition;
        pass.Parameters.ColorSpectrumTexture = PaletteAssets.FromPaletteFile(PaletteAssets.MIST).Value.ColorAtlas;
        pass.Parameters.spriteSize = rt.Size();
        pass.Apply();

        using (spriteBatch.Ctx(oldParameters with { effect = pass.Shader }))
        {
            spriteBatch.Draw(rt, Vector2.Zero, _tintColor);
        }

        spriteBatch.Begin(oldParameters);

        //base.Draw(spriteBatch, screenPos);

    }
    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        spriteBatch.EndOut(out var oldParameters);

        using var rt = RT.Context(RenderTargets.ScreenTarget);

        using (RT.Clear(rt, Color.Transparent))
        {
            using (spriteBatch.Ctx(spriteBatch.Parameters with { matrix = Matrix.Identity }))
            {
                var framing2 = GetParticleFrame(0);
                for (var i = 0; i < _particles.Length; i++)
                {
                    ref var particle = ref _particles[i];
                    if (particle.timeLeft <= 0)
                        continue;

                    var drawer = SpritebatchDrawer.FromTextureWhite(framing2.texture);
                    var framing = GetParticleFrame(particle.frame);
                    drawer.sourceRect = framing.frame;
                    drawer.CenterOrigin();
                    drawer.worldPosition = particle.position;
                    drawer.color = Color.Lerp(_colorOfTheClouds, Color.White, 0.75f);
                    drawer.color *= 0.27f;
                    float easeOut = EasingFunction.InOutSine((float)particle.timeLeft / 120F);
                    float easeIn = EasingFunction.InOutSine((float)particle.alpha / 120F);
                    drawer.color *= easeOut * easeIn;
                    drawer.scale *= new Vector2(1f, 0.75f) * particle.scale;
                    spriteBatch.Draw(drawer);
                }

            }
        }

        //Draw to screen with dithering and palette
        var pass = AssetReferences.Assets.Effects.Generic.MistPostProcess.CreateScreenPass();
        var ditherTex = AssetReferences.Assets.Dithering.Dither8x8DoubleScaled.Asset;
        var noiseTex = AssetReferences.Assets.NoiseTextures.PerlinNoise.Asset;
        pass.Parameters.ditherSampler = new()
        {
            Texture = ditherTex.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Parameters.noiseSampler = new()
        {
            Texture = noiseTex.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.ditherTexelSize = ditherTex.GetTexelSize();
        pass.Parameters.noiseTexelSize = noiseTex.GetTexelSize();
        pass.Parameters.screenOffset = Main.screenPosition;
        pass.Parameters.ColorSpectrumTexture = PaletteAssets.FromPaletteFile(PaletteAssets.MIST).Value.ColorAtlas;
        pass.Parameters.spriteSize = rt.Size();
        pass.Apply();

        var alpha = 1f;
        if (isBack)
            alpha *= 0.6f;
        using (spriteBatch.Ctx(oldParameters with { effect = pass.Shader }))
        {
            spriteBatch.Draw(rt, Vector2.Zero, _tintColor * alpha);
        }

        spriteBatch.Begin(oldParameters);
    }
}
