using Stellamod.Core.LunarLightingSystem;
using Stellamod.Core.Particles;
using System;
using Terraria;

namespace Stellamod.Core;

public class CoolerClouds : ParticleUpdater<CoolerClouds.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public float xSpeed;
        public byte frame;
        public float depth;
        public float alpha;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }

    float _sunStrength;
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 4, Texture = AssetReferences.Assets.Textures.Ambient.Clouds.KEY };
    Data[] _drawBuffer;
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)MRand.Next(0, 4);
    }
    public override int GetPoolSize()
    {
        return 256;
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        float windSpeed = Main.windSpeedCurrent;
        Vector2 parallaxDiff = Main.screenPosition - Main.screenLastPosition;

        _sunStrength = MathHelper.Lerp(_sunStrength, Main.dayTime ? 1f : 0.2f, 0.03f);
        for(var i = 0; i <  _length; i++)
        {
            ref var particle = ref _particles[i];
            float targetXSpeed = MathHelper.Lerp(0.1f, 2f, particle.depth) * windSpeed;
            particle.xSpeed = MathHelper.Lerp(particle.xSpeed, targetXSpeed, 0.1f);
            particle.position.X += particle.xSpeed;
            float px = -parallaxDiff.X * ( particle.depth);
            px *= 0.1f;
            particle.position.X += px;
            particle.timeLeft--;
            particle.alpha++;

        }
    }
    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        _drawBuffer ??= new Data[GetPoolSize()];
        for(var i = 0; i < _drawBuffer.Length; i++)
        {
            _drawBuffer[i] = _particles[i];
        }

        Array.Sort(_drawBuffer, (x, y) => x.depth.CompareTo(y.depth));


        var pass = AssetReferences.Assets.Effects.Generic.CloudyDistortion.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly * 0.01f;
        pass.Parameters.texelSize = GetParticleFrame(0).texture.GetTexelSize();
        pass.Parameters.cloudNoiseSampler = new HlslSampler2D()
        {
            Texture = AssetReferences.Assets.NoiseTextures.PerlinNoise.Asset.Value,
            Sampler = SamplerState.LinearWrap
        };
        pass.Parameters.sunScreenPosition = LightingHelper.GetSunPosition();
        pass.Parameters.lightDir = new Vector3(LightingGlobals.ShadowDirection, 0);
        pass.Parameters.cloudNormalSampler = new HlslSampler2D()
        {
            Texture = AssetReferences.Assets.Textures.Ambient.Clouds_Normal.Asset.Value,
            Sampler = SamplerState.PointClamp
        };
        pass.Parameters.sunStrength = _sunStrength;
        pass.Apply();
        using(spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader, matrix = Main.GameViewMatrix.TransformationMatrix }))
        {
            var framing2 = GetParticleFrame(0);
            var drawer = SpritebatchDrawer.FromTextureWhite(framing2.texture);
            for (var i = 0; i < _drawBuffer.Length; i++)
            {
                ref var particle = ref _drawBuffer[i];
                if (particle.timeLeft <= 0)
                    continue;

                var framing = GetParticleFrame(particle.frame);
                drawer.sourceRect = framing.frame;
                drawer.CenterOrigin();
                drawer.worldPosition = particle.position + Main.screenPosition;
                drawer.color = AtmosphereOverhaul.ColorOfTheClouds;
                float d = particle.depth;
                d += MathHelper.Lerp(0f, 0.3f, d);
                drawer.color *= d;
                drawer.color *= 0.47F;
                float easeOut = EasingFunction.InOutSine((float)particle.timeLeft / 120F);
                float easeIn = EasingFunction.InOutSine((float)particle.alpha / 120F);
                drawer.color *= easeOut * easeIn;
                spriteBatch.Draw(drawer);
            }
        }
     
        //base.Draw(spriteBatch, screenPos);
    }
}
