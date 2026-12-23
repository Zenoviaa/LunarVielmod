using Stellamod.Core.Pixelation;
using Terraria;

namespace Stellamod.Core.Particles;

public class BloodMist : ParticleUpdater<BloodMist.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 velocity;
        public float scale;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 1, Texture = AssetReferences.Assets.Textures.Particle.BloodMist.KEY };

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (int i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity *= 0.92F;
            particle.scale *= 0.98F;
            particle.timeLeft--;
        }
    }
    public override void LoadSafe()
    {
        base.LoadSafe();
        On_Main.DrawDust += DrawParticles;
    }
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.scale = 1F;
    }

    private void DrawParticles(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        if (Main.gameMenu || _length <= 0)
            return;
        PixelationManager.QueueSpritebatchDrawAction(Draw);
    }

    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        for (var k = 0; k < _length; k++)
        {
            ref var particle = ref _particles[k];
            var framing = GetParticleFrame(0);
            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(framing.texture, particle.position);
            drawer.color = Color.Lerp(Color.DarkRed, Color.Black, 0.3f) * EasingFunction.InOutSine(particle.timeLeft / 60F) * 0.15f;
            drawer.sourceRect = framing.frame;
            drawer.CenterOrigin();
            drawer.scale = new Vector2(particle.scale) * MathHelper.Lerp(2f, 0.3f, EasingFunction.InOutSine(particle.timeLeft / 120F));
            spriteBatch.Draw(drawer);
        }
    }

    public override int GetPoolSize()
    {
        return 64;
    }
}
