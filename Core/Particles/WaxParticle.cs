using Stellamod.Core.Pixelation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using static Terraria.GameContent.Animations.IL_Actions.Sprites;

namespace Stellamod.Core.Particles;

/*
 * 
 * 
public class WaxParticle : Particle<WaxParticle>
{
    private float _ratio;
    public int FrameWidth = 30;
    public int FrameHeight = 32;
    public int MaxFrameCount = 3;
    public Color innerColor;
    public Color bloomColor;
    public float time;
    public float gravity;
    public override void OnSpawn()
    {
        gravity = 0.06f;
        time = Main.rand.Next(60, 120);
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
        spriteBatch.Draw(GetTexture().Value, centerPos, Frame, color, Rotation, Frame.Size() / 2f, scale, SpriteEffects.None, 0);
    }
}

 */
public class WaxParticle : ParticleUpdater<WaxParticle.Data>
{
    public struct Data : IParticleData
    {
        public Color color;
        public Vector2 position;
        public Vector2 velocity;
        public float gravity;
        public float scale;
        public float rotation;
        public byte frame;
        public float timer;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }

    public override ParticleFrameData FrameData => base.FrameData with
    {
        FrameCount = 3, 
        Texture = AssetReferences.Assets.Textures.Particle.WaxParticle.KEY
    };

    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCs;
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.color = Color.White;
        particle.gravity = 0.06f;
        particle.frame = (byte)Rnd.Next(3);

    }
    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for(var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity.Y += particle.gravity;

            Vector2 collisionVelocity = Collision.TileCollision(particle.position, particle.velocity, 2, 2);
            if (particle.velocity.X != collisionVelocity.X)
                particle.velocity.X = -collisionVelocity.X;
            if (particle.velocity.Y != collisionVelocity.Y)
                particle.velocity.Y = -collisionVelocity.Y;

            particle.timer++;
            particle.timeLeft--;
        }
    }
    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {
        base.Draw(spriteBatch, ref particle);

        var framing = GetParticleFrame(particle.frame);
        float scale = particle.scale;
        scale *= MathHelper.SmoothStep(1f, 0f, particle.timer / 60F);

        var drawer = SpritebatchDrawer.FromTextureGetLightingColor(framing.texture, particle.position);
        drawer.color = particle.color;
        drawer.sourceRect = framing.frame;
        drawer.CenterOrigin();
        drawer.scale = new Vector2(scale);
        spriteBatch.Draw(drawer);
    }
}
