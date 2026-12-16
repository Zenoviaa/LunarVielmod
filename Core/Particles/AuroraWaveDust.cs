using Stellamod.Core.Pixelation;
using Terraria;

namespace Stellamod.Core.Particles;

public class AuroraWaveDust : ParticleUpdater<AuroraWaveDust.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 velocity;
        public Vector2 scale;
        public float timeLeft;
        public float alpha;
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
        PixelationManager.QueueSpritebatchDrawAction(DrawPixelated, DrawLayer.OverNPCs);
    }
    void DrawPixelated(SpriteBatch spriteBatch, Vector2 sp)
    {
        var framing = GetParticleFrame(0);
        var pass = AssetReferences.Assets.Effects.Niivi.AuroraDust.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.screenSize = new Vector2(Main.screenWidth, Main.screenHeight);
        pass.Apply();

        using (spriteBatch.Ctx(spriteBatch.Parameters with { blendState = BlendState.Additive, effect = pass.Shader }))
        {
            for (var i = 0; i < _length; i++)
            {
                ref var particle = ref _particles[i];
                var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
                drawer.worldPosition = particle.position + Main.screenPosition;
                drawer.sourceRect = framing.frame;
                drawer.CenterOrigin();
                drawer.color = Color.White;
                drawer.color *= EasingFunction.InOutSine((float)particle.timeLeft / 30F);
                drawer.color *= EasingFunction.InOutSine(particle.alpha / 30f);
                drawer.scale = particle.scale;
                drawer.scale.X *= 0.25f;
                drawer.scale.Y *= ExtraMath.Osc(0.9f, 2, speed: 0.5f);
                drawer.scale.Y *= EasingFunction.InOutSine((float)particle.timeLeft / 60F);
                spriteBatch.Draw(drawer);
            }
        }
    }
    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {

    }

    public override int GetPoolSize()
    {
        return 128;
    }
    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (int i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.timeLeft--;
            particle.alpha++;
        }
    }

}
