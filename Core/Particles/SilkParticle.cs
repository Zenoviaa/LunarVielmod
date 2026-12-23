using Stellamod.Core.Pixelation;
using System.Runtime.CompilerServices;
using Terraria;

namespace Stellamod.Core.Particles;

/*
 * 
 *     public class SilkParticle : LegacyParticle
    {
        public int FrameWidth = 64;
        public int FrameHeight = 64;
        public override void OnSpawn()
        {
            Scale = Main.rand.NextFloat(0.2f, 0.6f);
            Rotation += Main.rand.NextFloat(-MathHelper.TwoPi, MathHelper.TwoPi);
            Frame = new Rectangle(0, 0, FrameWidth, FrameHeight);
        }

        public override void Update()
        {
            Velocity *= 0.98f;
            Velocity.Y += 0.025f;
            Velocity = Velocity.RotatedByRandom(0.09f);
            Rotation += 0.01f;
            //   Scale *= 0.997f;c
            color = Color.Lerp(Color.Transparent, Color.White * 0.5f, EasingFunction.QuadraticBump(fadeIn / 180f));

            fadeIn++;
            if (fadeIn > 180)
                active = false;

        }
    }
 */
public class SilkParticle : ParticleUpdater<SilkParticle.Data>
{

    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 velocity;
        public float scale;
        public float rotation;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }
    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCsAdditive;
    public override ParticleFrameData FrameData => base.FrameData with
    {
        FrameCount = 1,
        Texture = AssetReferences.Assets.Textures.Particle.SilkParticle.KEY
    };

    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.scale = Rnd.NextFloat(0.2f, 0.6f);
        particle.rotation += Rnd.NextFloat(-MathHelper.TwoPi, MathHelper.TwoPi);
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity *= 0.98f;
            particle.velocity.Y += 0.025f;
            particle.velocity = particle.velocity.RotatedByRandom(0.09f);
            particle.rotation += 0.01f;
            particle.scale *= 0.997f;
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
        drawer.color = Color.Lerp(Color.White * 0.5f, Color.Transparent, EasingFunction.QuadraticBump(particle.timeLeft / 180f));
        drawer.scale = new Vector2(particle.scale);
        drawer.rotation = particle.rotation;
        spriteBatch.Draw(drawer);
    }

    public override int GetPoolSize()
    {
        return 128;
    }
}

public static partial class ParticleUtils
{
    public static partial class Darkspace
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void CreateSilk(Vector2 position, Vector2 velocity, float scale, float rotation, float timeLeft)
        {
            PS.SilkParticle.Spawn(new()
            {
                position = position,
                velocity = velocity,
                scale = scale,
                rotation = rotation,
                timeLeft = timeLeft
            });
        }
    }
}