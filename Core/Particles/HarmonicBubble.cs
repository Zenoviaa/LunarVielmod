using Stellamod.Core.Pixelation;
using System;
using Terraria;

namespace Stellamod.Core.Particles;

public class HarmonicBubble : ParticleUpdater<HarmonicBubble.Data>
{
    public struct Data : IParticleData
    {
        public Color color;
        public Vector2 position;
        public Vector2 velocity;
        public float scale;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }
    public override void LoadSafe()
    {
        base.LoadSafe();
        On_Main.DrawDust += DrawParticles;
    }
    private void DrawParticles(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        if (Main.gameMenu)
            return;
        if (_length <= 0)
            return;
        PixelationManager.QueueSpritebatchDrawAction(DrawPixelated, DrawLayer.BehindTiles);
    }
    void DrawPixelated(SpriteBatch spriteBatch, Vector2 sp)
    {
        var framing = GetParticleFrame(0);
        var pass = AssetReferences.Assets.Effects.Coralways.BubbleWiggle.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        var noiseTex = AssetReferences.Assets.Textures.Noise.PerlinNoise.Asset;
        pass.Parameters.noiseSampler = new HlslSampler()
        {
            Texture = noiseTex.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Parameters.spriteSize = new Vector2(128, 128);
        pass.Parameters.noiseTexelSize = noiseTex.GetTexelSize();
        pass.Apply();
        using (spriteBatch.Ctx(spriteBatch.Parameters with { blendState = BlendState.Additive, effect = pass.Shader }))
        {
            for (var i = 0; i < _length; i++)
            {
                ref var particle = ref _particles[i];
               // Lighting.AddLight(particle.position, new Vector3(0.6f));
                var drawer = SpritebatchDrawer.FromTextureGetLightingColor(framing.texture, particle.position);

                drawer.sourceRect = framing.frame;
                drawer.CenterOrigin();
                drawer.color = drawer.color.MultiplyRGBA(particle.color);
                var outEase = EasingFunction.InOutSine((float)particle.timeLeft / 60f);
                var inEase = EasingFunction.InOutSine((360F - (float)particle.timeLeft) / 60F);
                drawer.scale = new Vector2(particle.scale * outEase * inEase);
                spriteBatch.Draw(drawer);
            }
        }
    }
    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {

    }

    public override int GetPoolSize()
    {
        return 256;
    }
    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (int i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity.X = MathHelper.Lerp(particle.velocity.X, MathF.Sin(particle.timeLeft * 0.12f) * 0.2f, 0.1f);
            particle.velocity.Y = MathHelper.Lerp(particle.velocity.Y, -0.75f, 0.07f);


            //particle.velocity *= 0.96f;
            // particle.velocity = particle.velocity.RotatedBy(MathF.Sin(particle.timeLeft * 0.15f) * 0.03f);
            // particle.scale *= 0.96f;
            particle.timeLeft--;
        }
    }
}
