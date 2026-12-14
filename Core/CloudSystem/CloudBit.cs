using Stellamod.Core.Particles;

namespace Stellamod.Core;

public class CloudBit : ParticleUpdater<CloudBit.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 velocity;
        public Vector2 scale;
        public byte frame;
        public float alpha;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }

    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 3, Texture = AssetReferences.Assets.Textures.Ambient.CloudBit.KEY };
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)MRand.Next(0, 3);
    }
    public override int GetPoolSize()
    {
        return 256;
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity *= 0.96f;
            particle.velocity.Y = MathHelper.Lerp(particle.velocity.Y, -1, 0.1f);
            particle.timeLeft--;
            particle.alpha++;

        }
    }
    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        for(var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            var framing = GetParticleFrame(particle.frame);
            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(framing.texture, particle.position);
            drawer.sourceRect = framing.frame;
            drawer.CenterOrigin();

            var inScale = particle.alpha / 60F;
            var outScale = EasingFunction.InOutSine((float)particle.timeLeft / 60f);
            drawer.scale = new Vector2(inScale * outScale) * particle.scale;
            drawer.color = Color.White * 0.5f;
            
            spriteBatch.Draw(drawer);
        }
      
    }
}
