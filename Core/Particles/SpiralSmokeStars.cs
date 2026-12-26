using Stellamod.Core.Pixelation;
using System;
using Terraria;

namespace Stellamod.Core.Particles;

public class SpiralSmokeStars : ParticleUpdater<SpiralSmokeStars.Data>
{
    public struct Data : IParticleData
    {
        public Color color;
        public Vector2 position;
        public Vector2 velocity;
        public float radius;
        public float scale;
        public float rotation;
        public float frameTimer;
        public float timeLeft;
        public byte frame;
        public bool IsActive => timeLeft > 0;
    }

    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCsAdditive;
    public override ParticleFrameData FrameData => base.FrameData with
    {
        FrameCount = 4,
        Texture = AssetReferences.Assets.Textures.Particle.SpiralSmokeStars.KEY
    };
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)Rnd.Next(4);
    }
    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity *= 0.96f;
            particle.timeLeft--;
        }
    }
    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            var framing = GetParticleFrame(particle.frame);
            var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
            drawer.worldPosition = particle.position;
            drawer.sourceRect = framing.frame;
            drawer.CenterOrigin();
            drawer.scale = new Vector2(particle.scale) * 1f * EasingFunction.OutExpo(particle.timeLeft / 32f);
            drawer.rotation = particle.rotation;
            drawer.color = Color.Lerp(particle.color, Color.White, EasingFunction.InOutSine((float)particle.timeLeft / 32f)) * ExtraMath.Osc(0f, 1f, speed: 16, i);
            spriteBatch.Draw(drawer);
        }

        //base.Draw(spriteBatch, screenPos);
    }
    public override int GetPoolSize()
    {
        return 64;
    }
}
