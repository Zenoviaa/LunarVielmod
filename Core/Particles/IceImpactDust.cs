using Stellamod.Core.Pixelation;
using Terraria;

namespace Stellamod.Core.Particles;

public class IceImpactDust : ParticleUpdater<IceImpactDust.Data>
{
    public struct Data : IParticleData
    {
        public Color color;
        public Vector2 position;
        public Vector2 velocity;
        public Vector2 scale;
        public byte frame;
        public float rotation;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }
    public override void LoadSafe()
    {
        base.LoadSafe();
        On_Main.DrawDust += DrawParticles;
    }
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)(MRand.Next(0, 3));
    }

    private void DrawParticles(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        if (Main.gameMenu)
            return;
        if (_length <= 0)
            return;
        PixelationManager.QueueSpritebatchDrawAction(DrawPixelated, DrawLayer.OverNPCs);
    }

    void DrawPixelated(SpriteBatch spriteBatch, Vector2 sp)
    {
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            var framing = GetParticleFrame(particle.frame);
            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(framing.texture, particle.position);
            drawer.sourceRect = framing.frame;
            drawer.CenterOrigin();
            drawer.color = particle.color;
            drawer.rotation = particle.velocity.ToRotation() + particle.rotation;
            drawer.scale = particle.scale * EasingFunction.InOutSine(particle.timeLeft / 25F);
            spriteBatch.Draw(drawer);
        }
    }

    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {

    }

    public override int GetPoolSize()
    {
        return 256;
    }
    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (int i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity *= 0.96f;
            particle.rotation += 0.025f;
            //particle.velocity = particle.velocity.RotatedBy(0.03f * MathF.Sign*par);
            particle.timeLeft--;
        }
    }
}
