using Stellamod.Core.Pixelation;
using Terraria;

namespace Stellamod.Core.Particles;

/*
 *  public class RosePetalParticle : Particle<RosePetalParticle>
    {
        public int FrameWidth = 18;
        public int FrameHeight = 16;
        public int MaxFrameCount = 3;
        public float gravity;
        public Vector2 stretchScale;
        public float dampening;
        public bool fast;
        public override void OnSpawn()
        {
            gravity = 0.2f;
            Frame = new Rectangle(0, FrameHeight * Main.rand.Next(MaxFrameCount), FrameWidth, FrameHeight);
        }

        public override void Update()
        {
            Velocity.Y += gravity;
            Velocity *= 1.0f - dampening;
            Rotation = Velocity.ToRotation() + fadeIn * 0.001f;
            Scale *= 0.97f;
            if (fast)
                Scale *= 0.98f;

            fadeIn++;
            if (fadeIn > 180 || Scale < 0.1f)
                active = false;

            //Bouncing
            Vector2 collisionVelocity = Collision.TileCollision(Center, Velocity, 2, 2);
            if (Velocity.X != collisionVelocity.X)
                Velocity.X = -collisionVelocity.X;
            if (Velocity.Y != collisionVelocity.Y)
                Velocity.Y = -collisionVelocity.Y;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            Vector2 centerPos = Center - Main.screenPosition;
            var textureAsset = GetTexture();

            Color drawColor = color;
            spriteBatch.Draw(textureAsset.Value, centerPos, Frame, drawColor, Rotation + MathHelper.PiOver2, Frame.Size() / 2f, Scale, SpriteEffects.None, 0);
        }
    }
 */
public class RosePetalParticle : ParticleUpdater<RosePetalParticle.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 velocity;
        public float rotation;
        public float gravity;
        public float scale;
        public float dampening;
        public bool fast;
        public byte frame;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }
    public override ParticleFrameData FrameData => base.FrameData with
    {
        FrameCount = 3,
        Texture = AssetReferences.Assets.Textures.Particle.RosePetalParticle.KEY
    };

    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCs;
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.gravity = 0.2f;
        particle.frame = (byte)Rnd.Next(3);
    }
    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;

            particle.velocity.Y += particle.gravity;
            particle.velocity *= 1.0f - particle.dampening;
            particle.rotation = particle.velocity.ToRotation() + particle.timeLeft * 0.001f;
            particle.scale *= 0.97f;
            if (particle.fast)
                particle.scale *= 0.98f;

            //Bouncing
            Vector2 collisionVelocity = Collision.TileCollision(particle.position, particle.velocity, 2, 2);
            if (particle.velocity.X != collisionVelocity.X)
                particle.velocity.X = -collisionVelocity.X;
            if (particle.velocity.Y != collisionVelocity.Y)
                particle.velocity.Y = -collisionVelocity.Y;

            particle.timeLeft--;
        }
    }
    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {
        base.Draw(spriteBatch, ref particle);
        var framing = GetParticleFrame(particle.frame);
        var drawer = SpritebatchDrawer.FromTextureGetLightingColor(framing.texture, particle.position);
        drawer.sourceRect = framing.frame;
        drawer.CenterOrigin();
        drawer.rotation = particle.rotation;
        drawer.scale = new Vector2(particle.scale);

        spriteBatch.Draw(drawer);
    }
    public override int GetPoolSize()
    {
        return 128;
    }
}

public static partial class ParticleUtils
{
    public static partial class Generic
    {
        public static void CreateRosePetal(Vector2 position, Vector2 velocity, float scale)
        {
            PS.RosePetalParticle.Spawn(new()
            {
                scale = scale,
                position = position,
                velocity = velocity,
                timeLeft = 180,
                dampening = 0.04f
            });
        }
    }
}