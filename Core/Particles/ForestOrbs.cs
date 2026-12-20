using Stellamod.Core.Pixelation;
using System;
using Terraria;

namespace Stellamod.Core.Particles;

public class ForestOrbs : ParticleUpdater<DarkspaceOrbs.Data>
{
    public struct Data : IParticleData
    {
        public Color color;
        public Vector2 position;
        public float parallax;
        public float timer;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }
    public float scale;
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 1, Texture = AssetReferences.Assets.Textures.Particle.DarkspaceOrb.KEY };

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
        scale = 1f;
        PixelationManager.QueueSpritebatchDrawAction(Draw, DrawLayer.BehindTiles);
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            var xSin = MathF.Sin((float)particle.timeLeft * 0.02f + particle.position.X * 0.001f);
            var velocity = new Vector2(xSin + 0.3f, -0.5f);
            particle.position += velocity;
         //   particle.position += diff * particle.parallax;
            //   particle.position = new Vector2(particle.position.X % Main.screenWidth, particle.position.Y % Main.screenHeight);
            particle.timer++;
            particle.timeLeft--;
        }
    }

    public override int GetPoolSize()
    {
        return 256;
    }
    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {

        (Texture2D texture, Rectangle frame) = GetParticleFrame(0);
        var drawer = SpritebatchDrawer.FromTextureWhite(texture);
        drawer.CenterOrigin();
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            drawer.worldPosition = particle.position;

            var outScale = EasingFunction.InOutSine(particle.timeLeft / 60F);
            var inScale = EasingFunction.InOutSine(particle.timer / 60F);
            drawer.color = particle.color * inScale * outScale;
            drawer.scale = new Vector2(particle.parallax * scale);
            spriteBatch.Draw(drawer);
        }            //base.Draw(spriteBatch, screenPos);


        //base.Draw(spriteBatch, screenPos);
    }
}