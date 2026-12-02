using Stellamod.Core.Pixelation;
using Terraria;

namespace Stellamod.Common.Particles;

public class HarpisEggShell : ParticleUpdater<HarpisEggShell.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 velocity;
        public float offset;
        public float rotation;
        public float scale;
        public int frame;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 8, Texture = AssetReferences.Assets.Textures.Particle.HarpisEggShell.KEY };
    public override void LoadSafe()
    {
        base.LoadSafe();
        On_Main.DrawDust += DrawParticles;
    }
    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (int i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity.Y += 0.5F;
            particle.velocity.X *= 0.99F;
            particle.rotation += particle.velocity.X * 0.03f;
            Vector2 collisionVelocity = Collision.TileCollision(particle.position, particle.velocity, 2, 2);
            particle.velocity = collisionVelocity;
            particle.timeLeft--;
        }
    }

    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.rotation = MRand.NextFloat(0F, 12F);
        particle.scale = MRand.NextFloat(0.7f, 1f);
        particle.offset = MRand.NextFloat(0f, 6.28f);
    }

    private void DrawParticles(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        if (Main.gameMenu)
            return;
        if (_length <= 0)
            return;
        PixelationManager.QueueSpritebatchDrawAction(Draw, DrawLayer.OverNPCs);
    }

    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {
        float outAlpha = EasingFunction.InOutSine(particle.timeLeft / 30f);

        (Texture2D texture, Rectangle frame) = GetParticleFrame(particle.frame);
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(texture, particle.position);
        drawer.sourceRect = frame;
        drawer.CenterOrigin();
        drawer.color *= outAlpha;
        drawer.color *= 3;
        drawer.scale *= particle.scale;
        drawer.rotation = particle.rotation;
        spriteBatch.Draw(drawer);
    }

    public override int GetPoolSize()
    {
        return 64;
    }
}
