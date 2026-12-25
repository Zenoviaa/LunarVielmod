using Stellamod.Core.Palettes;
using Stellamod.Core.Pixelation;
using System;
using Terraria;

namespace Stellamod.Core.Particles;
public class FireSmoke : ParticleUpdater<FireSmoke.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 velocity;
        public float scale;
        public float rotation;
        public float timeLeft;
        public byte frame;
        public bool IsActive => timeLeft > 0;
    }

    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCs;
    public override ParticleFrameData FrameData => base.FrameData with { 
        FrameCount = 4, 
        Texture = AssetReferences.Assets.Textures.Particle.FireSmoke.KEY };
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)Rnd.Next(4);
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.scale *= 1.01f;
            particle.rotation += 0.05f * MathF.Sign(particle.velocity.X);
            particle.velocity.Y = MathHelper.Lerp(particle.velocity.Y, -0.5f, 0.1f);
            particle.velocity *= 0.98f;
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
            drawer.color = Color.Lerp(Color.Transparent, Color.White, EasingFunction.OutSine((float)particle.timeLeft / 25f)) ;
            spriteBatch.Draw(drawer);
        }
        //base.Draw(spriteBatch, screenPos);
    }
}
public static partial class ParticleUtils
{
    public static partial class ElementalMagic
    {
        public static void CreateFireSmoke(Vector2 position, Vector2 velocity, float rotation, float scale, float timeLeft)
        {
            PS.FireSmokeParticle.Spawn(new()
            {
                position = position,
                velocity = velocity,
                rotation = rotation,
                scale = scale,
                timeLeft = timeLeft
            });
        }
    }
}