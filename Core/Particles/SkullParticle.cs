using Stellamod.Core.Pixelation;
using System.Runtime.CompilerServices;

namespace Stellamod.Core.Particles;

/*
public class SkullParticle : LegacyParticle
{
    public int FrameWidth = 128;
    public int FrameHeight = 128;
    public int MaxFrameCount = 1;
    public override void OnSpawn()
    {
        Frame = new Rectangle(0, 0, FrameWidth, FrameHeight);
        Scale = 1;
    }

    public override void Update()
    {
        Velocity *= 0.98f;
        Scale *= 0.97f;
        color *= 0.99f;

        fadeIn++;
        if (fadeIn > 60)
            active = false;
    }
}*/
public class SkullParticle : ParticleUpdater<SkullParticle.Data>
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

    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCsAdditive;
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 1, Texture = AssetReferences.Assets.Textures.Particle.SkullParticle.KEY };

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for(var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity *= 0.98f;
            particle.scale *= 0.97f;
            particle.color *= 0.99f;
            particle.timeLeft--;
            
        }
    }

    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {
        base.Draw(spriteBatch, ref particle);
        var framing = GetParticleFrame(0);
        var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
        drawer.worldPosition = particle.position;
        drawer.color = particle.color;
        drawer.scale = new Vector2(particle.scale);
        spriteBatch.Draw(drawer);
    }
    public override int GetPoolSize()
    {
        return 32;
    }
}

public static partial class ParticleUtils
{
    public static partial class Generic
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void CreateSkull(Vector2 position, Vector2 velocity, Color color)
        {
            PS.SkullParticle.Spawn(new()
            {
                position = position,
                velocity = velocity,
                color = color,
                timeLeft = 60,
                scale = 1f
            });
        }
    }
}