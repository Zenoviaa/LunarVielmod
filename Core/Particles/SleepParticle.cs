using Stellamod.Core.Pixelation;
using System;
using System.Runtime.CompilerServices;

namespace Stellamod.Core.Particles;

/*
 *     public class SleepParticle : LegacyParticle
    {
        public int FrameWidth = 14;
        public int FrameHeight = 18;
        private float _timer;
        public override void OnSpawn()
        {
            Frame = new Rectangle(0, 0, FrameWidth, FrameHeight);

        }
        public override void Update()
        {
            _timer++;
            Velocity.X = MathF.Sin(_timer * 0.02f);
            Scale *= 0.995f;

            fadeIn++;
            if (fadeIn > 60)
                active = false;
        }
    }
 */
public class SleepParticle : ParticleUpdater<SleepParticle.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 velocity;
        public float scale;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }
    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCs;
    public override ParticleFrameData FrameData => base.FrameData with
    {
        FrameCount = 1,
        Texture = AssetReferences.Assets.Textures.Particle.SleepParticle.KEY
    };
    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity.X = MathF.Sin(particle.timeLeft * 0.02f);
            particle.scale *= 0.995f;
            particle.timeLeft--;

        }
    }
    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {
        base.Draw(spriteBatch, ref particle);
        var framing = GetParticleFrame(0);
        var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
        drawer.sourceRect = framing.frame;
        drawer.CenterOrigin();
        drawer.color = Color.White;
        drawer.worldPosition = particle.position;
        spriteBatch.Draw(drawer);
    }

    public override int GetPoolSize()
    {
        return 64;
    }
}

public static partial class ParticleUtils
{
    public static partial class Generic
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void CreateOldSleepParticle(Vector2 position, Vector2 velocity)
        {
            PS.SleepParticleOld.Spawn(new()
            {
                position = position,
                velocity = velocity,
                scale = 1F,
                timeLeft = 60
            });
        }
    }
}