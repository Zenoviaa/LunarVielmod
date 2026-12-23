using Stellamod.Core.Pixelation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace Stellamod.Core.Particles;

public class CircleStep : ParticleUpdater<CircleStep.Data>
{
    public struct Data : IParticleData
    {
        public Color color;
        public Vector2 position;
        public Vector2 velocity;
        public float scale;
        public float rotation;
        public float timeLeft;
        public float timer;
        public byte frame;
        public bool IsActive => timeLeft > 0;
    }

    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 5, Texture = AssetReferences.Assets.Textures.Particle.CircleStepParticle.KEY };
    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCsAdditive;
    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (int i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.velocity *= 0.98f;
            particle.rotation += 0.01f;
            particle.scale *= 0.997f;
            particle.color *= 0.99f;

            particle.timer++;
            if (particle.timer >= 3)
            {
                particle.frame++;
                if(particle.frame >= 5)
                {
                    particle.timeLeft = 0;
                }
                particle.timer = 0;
            }
            particle.timeLeft--;
        }
    }

    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {
        var framing = GetParticleFrame(particle.frame);
        var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
        drawer.sourceRect = framing.frame;
        drawer.CenterOrigin();
        drawer.rotation = particle.rotation;
        drawer.scale = new Vector2(particle.scale);
        drawer.color = particle.color;
        drawer.worldPosition = particle.position;
        spriteBatch.Draw(drawer);
    }

    public override int GetPoolSize()
    {
        return 64;
    }
}
