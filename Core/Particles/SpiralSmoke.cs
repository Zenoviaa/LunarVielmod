using Stellamod.Core.Pixelation;

namespace Stellamod.Core.Particles;

public class SpiralSmoke : ParticleUpdater<SpiralSmoke.Data>
{
    public struct Data : IParticleData
    {
        public Color color;
        public Vector2 position;
        public Vector2 velocity;
        public float scale;
        public float rotation;
        public float frameTimer;
        public float timeLeft;
        public byte frame;
        public bool IsActive => timeLeft > 0;
    }
    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCs;
    public override ParticleFrameData FrameData => base.FrameData with
    {
        FrameCount = 7,
        Texture = AssetReferences.Assets.Textures.Particle.SpiralSmoke.KEY
    };
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = 0;
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity *= 0.92f;
            particle.frameTimer++;
            if (particle.frameTimer >= 4)
            {
                particle.frameTimer = 0;
                particle.frame++;
                if (particle.frame >= 7)
                {
                    particle.timeLeft = 0;
                }
            }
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
            drawer.scale = new Vector2(particle.scale);
            drawer.rotation = particle.rotation;
            drawer.color = Color.Lerp(Color.Transparent, particle.color, EasingFunction.InOutSine(particle.timeLeft / 60F));
            spriteBatch.Draw(drawer);
        }
        //base.Draw(spriteBatch, screenPos);
    }
    public override int GetPoolSize()
    {
        return 256;
    }
}
public static partial class ParticleUtils
{
    public static partial class ElementalMagic
    {
        public static void CreateSpiralSmoke(Vector2 position, Vector2 velocity, Color color, float rotation, float scale, float timeLeft)
        {
            PS.SpiralSmoke.Spawn(new()
            {
                color = color,
                position = position,
                velocity = velocity,
                rotation = rotation,
                scale = scale,
                timeLeft = timeLeft
            });
        }
    }
}