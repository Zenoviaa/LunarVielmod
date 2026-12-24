using Stellamod.Core.Pixelation;
using System.Runtime.CompilerServices;
using Terraria;

namespace Stellamod.Core.Particles;

/*
public class LetterParticle : Particle<LetterParticle>
{
    private float _ratio;
    public int FrameWidth = 18;
    public int FrameHeight = 18;
    public int MaxFrameCount = 3;
    public Color innerColor;
    public Color bloomColor;
    public float time;
    public float gravity;
    public override void OnSpawn()
    {
        gravity = 0.06f;
        time = Main.rand.Next(30, 60);
        Frame = new Rectangle(0, FrameHeight * Main.rand.Next(MaxFrameCount), FrameWidth, FrameHeight);
        Rotation = Main.rand.NextFloat(0f, MathHelper.TwoPi);
    }

    public override void Update()
    {
        fadeIn++;
        _ratio = fadeIn / time;
        if (fadeIn >= time)
            active = false;
        Velocity.Y += gravity;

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
        float scale = Scale;
        scale *= MathHelper.SmoothStep(1f, 0f, _ratio);
        Color drawColor = color;
        drawColor = drawColor.MultiplyRGB(Lighting.GetColor(Center.ToTileCoordinates()));
        spriteBatch.Draw(GetTexture().Value, centerPos, Frame, drawColor, Rotation, Frame.Size() / 2f, scale, SpriteEffects.None, 0);
    }
}
*/

public class LetterParticle : ParticleUpdater<LetterParticle.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 velocity;
        public float gravity;
        public float scale;
        public float timeLeft;
        public byte frame;
        public bool IsActive => timeLeft > 0;
    }
    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCs;
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 4, Texture = AssetReferences.Assets.Textures.Particle.LetterParticle.KEY };
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)Rnd.Next(4);
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for(var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity.Y += particle.gravity;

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
        var frame = GetParticleFrame(particle.frame);
        var drawer = SpritebatchDrawer.FromTextureGetLightingColor(frame.texture, particle.position);
        drawer.sourceRect = frame.frame;
        drawer.CenterOrigin();

        float scale = particle.scale;
        scale *= MathHelper.SmoothStep(0f, 1f, (float)particle.timeLeft / 60F);
        drawer.scale = new Vector2(scale);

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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void CreateLetterParticle(Vector2 position, Vector2 velocity, float scale)
        {
            PS.LetterParticle.Spawn(new()
            {
                position = position,
                velocity = velocity,
                gravity = 0.06f,
                scale = scale,
                timeLeft = Rnd.Next(30, 60)
            });
        }
    }
}