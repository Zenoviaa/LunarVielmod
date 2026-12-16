using Stellamod.Core.Pixelation;
using Terraria;

namespace Stellamod.Core.Particles;

public class PrismRingDust : ParticleUpdater<PrismRingDust.Data>
{
    public struct Data : IParticleData
    {
        public Color color;
        public Vector2 position;
        public Vector2 velocity;
        public Vector2 scale;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }
    public override void LoadSafe()
    {
        base.LoadSafe();
        On_Main.DrawDust += DrawParticles;
    }
    private void DrawParticles(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        if (Main.gameMenu)
            return;
        if (_length <= 0)
            return;
        PixelationManager.QueueSpritebatchDrawAction(DrawPixelated, DrawLayer.OverNPCsAdditive);
    }
    void DrawPixelated(SpriteBatch spriteBatch, Vector2 sp)
    {
        var framing = GetParticleFrame(0);
        var pass = AssetReferences.Assets.Effects.Niivi.PrismDust.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Apply();

        using (spriteBatch.Ctx(spriteBatch.Parameters with { blendState = BlendState.Additive, effect = pass.Shader }))
        {
            for (var i = 0; i < _length; i++)
            {
                ref var particle = ref _particles[i];
                var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
                drawer.worldPosition = particle.position;
                drawer.sourceRect = framing.frame;
                drawer.CenterOrigin();
                drawer.color = particle.color;
               drawer.color *= EasingFunction.InOutSine(particle.timeLeft / 60F);
                drawer.color.R = (byte)particle.timeLeft;
                drawer.rotation = particle.velocity.ToRotation();
                drawer.scale = particle.scale * MathHelper.Lerp(1.5f, 0.75f, EasingFunction.InOutSine(particle.timeLeft / 120f));
                spriteBatch.Draw(drawer);
            }
        }
    }
    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {

    }

    public override int GetPoolSize()
    {
        return 64;
    }
    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (int i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.timeLeft--;
        }
    }

}
