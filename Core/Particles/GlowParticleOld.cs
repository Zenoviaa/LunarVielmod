using Stellamod.Core.Pixelation;
using Stellamod.Core.ZTileSystem;
using System;
using System.Collections.Generic;

namespace Stellamod.Core.Particles;


/*
 * 
 *     public class GlowParticle : LegacyParticle
    {
        public int FrameWidth = 64;
        public int FrameHeight = 64;
        public int MaxFrameCount = 1;
        public override void OnSpawn()
        {
            Frame = new Rectangle(0, 0, FrameWidth, FrameHeight);
            Scale = Main.rand.NextFloat(0.3f, 0.6f);
        }

        public override void Update()
        {
            Velocity *= 0.98f;
            Rotation += 0.01f;
            Scale *= 0.97f;
            color *= 0.99f;

            fadeIn++;
            if (fadeIn > 60)
                active = false;
        }
    }
 */

/// <summary>
/// A basic glow particle, it hard sets the scale to randomize between 30% and 60% and only lasts a second.
/// </summary>
public class GlowParticleOld : ParticleUpdater<GlowParticleOld.Data>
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

    public override ParticleFrameData FrameData => base.FrameData with { 
        FrameCount = 1,
        Texture = AssetReferences.Assets.Textures.Particle.GlowParticle.KEY };
    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCsAdditive;

    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.scale = Rnd.NextFloat(0.3f, 0.6f);
        particle.timeLeft = 60;
    }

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
        drawer.scale = new Vector2(particle.scale);
        drawer.color = particle.color;
        drawer.sourceRect = framing.frame;
        drawer.CenterOrigin();
        spriteBatch.Draw(drawer);
    }

    public override int GetPoolSize()
    {
        return 256;
    }
}
