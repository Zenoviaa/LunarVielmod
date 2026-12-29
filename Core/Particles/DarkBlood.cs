using Stellamod.Core.Pixelation;
using Terraria;

namespace Stellamod.Core.Particles;

public class DarkBlood : ParticleUpdater<DarkBlood.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 velocity;
        public float rotation;
        public float scale;
        public int frame;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }
    public override ParticleFrameData FrameData => base.FrameData with { 
        FrameCount = 4, 
        Texture = AssetReferences.Assets.Textures.Patreon.DarkBloodParticle.KEY };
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
            particle.velocity *= 0.96F;
            particle.timeLeft--;
        }
    }

    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = Rnd.Next(4);
    }

    private void DrawParticles(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        if (Main.gameMenu)
            return;
        if (_length <= 0)
            return;
        PixelationManager.QueueSpritebatchDrawAction(Draw, DrawLayer.OverPlayers);
    }

    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {
        (Texture2D texture, Rectangle frame) = GetParticleFrame(particle.frame);
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(texture, particle.position);
        drawer.sourceRect = frame;
        drawer.CenterOrigin();
        drawer.scale *= particle.scale * EasingFunction.InOutSine((float)particle.timeLeft / 60F);
        drawer.rotation = particle.rotation;
        spriteBatch.Draw(drawer);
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
        public static void CreateDarkBloodParticle(Vector2 position, Vector2 velocity, float scale, float timeLeft)
        {
            PS.DarkBlood.Spawn(new()
            {
                position = position,
                velocity = velocity,
                scale = scale,
                rotation = velocity.ToRotation() + MathHelper.PiOver2,
                timeLeft = timeLeft
            });
        }
        public static void CreateDarkBloodParticle(Vector2 position, Vector2 velocity, float scale)
        {
            PS.DarkBlood.Spawn(new()
            {
                position = position,
                velocity = velocity,
                scale = scale,
                rotation = velocity.ToRotation() + MathHelper.PiOver2,
                timeLeft = 60
            });
        }
    }
}
