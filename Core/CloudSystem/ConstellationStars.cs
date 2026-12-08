using Stellamod.Core.Particles;
using System;
using Terraria;

namespace Stellamod.Core;

public class ConstellationStars : ParticleUpdater<ConstellationStars.Data>
{

    public struct Data : IParticleData
    {
        public Vector2 position;
        public Vector2 nextPosition;
        public bool noLine;
        public byte frame;
        public float rotationOffset;
        public float offset;
        public float timeLeft;
        public float timer;
        public bool IsActive => timeLeft > 0;
    }

    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 5, Texture = AssetReferences.Assets.Textures.Ambient.Stars.KEY };
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)MRand.Next(0, 5);
        particle.rotationOffset = MRand.NextFloat(0, 65);
    }
    public override int GetPoolSize()
    {
        return 256;
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        Vector2 parallaxDiff = Main.screenPosition - Main.screenLastPosition;
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            float px = -parallaxDiff.X;
            px *= 0.01f;
            particle.position.X += px;
            particle.nextPosition.X += px;
            particle.timer++;
            if (Main.dayTime)
                particle.timeLeft--;
        }
    }

    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        using (spriteBatch.Ctx(spriteBatch.Parameters with { blendState = BlendState.Additive }))
        {
            for (var i = 0; i < _length; i++)
            {
                ref var particle = ref _particles[i];
                var framing = GetParticleFrame(particle.frame);
                var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
                drawer.worldPosition = particle.position + Main.screenPosition;
                drawer.sourceRect = framing.frame;
                drawer.CenterOrigin();
                drawer.rotation = particle.rotationOffset + ExtraMath.Osc(-0.2f, 0.2f, speed: 1, particle.rotationOffset);
                drawer.color *= ExtraMath.Osc(0.5f, 1f, speed: 1, offset: particle.rotationOffset);
                float inEase = EasingFunction.InOutSine((float)particle.timeLeft / 60F);
                float outEase = EasingFunction.InOutSine(particle.timer / 60F);
                drawer.color *= inEase * outEase;
                drawer.scale = new Vector2(0.2F + ExtraMath.Osc(-0.05f, 0.05f, speed: 1, particle.rotationOffset));
                spriteBatch.Draw(drawer);
            }


            var glowDrawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset);
            glowDrawer.CenterOrigin();
            for (var i = 0; i < _length; i++)
            {
                ref var particle = ref _particles[i];

                glowDrawer.worldPosition = particle.position + Main.screenPosition;


                float inEase = EasingFunction.InOutSine((float)particle.timeLeft / 60F);
                float outEase = EasingFunction.InOutSine(particle.timer / 60F);
                glowDrawer.color = Color.White * 0.11f;
                glowDrawer.color *= ExtraMath.Osc(0.5f, 1f, speed: 1, offset: particle.rotationOffset);
                glowDrawer.color *= inEase * outEase;
                glowDrawer.scale = new Vector2(0.06F + ExtraMath.Osc(-0.05f, 0.05f, speed: 1, particle.rotationOffset));
                spriteBatch.Draw(glowDrawer);
            }



            //darw lines

            var lineDrawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.Ambient.ConstellationLine.Asset);
            lineDrawer.LeftCenterOrigin();
            float size = (float)lineDrawer.Width;
            
            for (var i = 0; i < _length; i++)
            {
                ref var particle = ref _particles[i];
                if (particle.noLine)
                    continue;

                lineDrawer.worldPosition = particle.position + Main.screenPosition;

                float inEase = EasingFunction.InOutSine((float)particle.timeLeft / 60F);
                float outEase = EasingFunction.InOutSine(particle.timer / 60F);
                glowDrawer.color = Color.White * 0.11f;
                glowDrawer.color *= ExtraMath.Osc(0.5f, 1f, speed: 1, offset: particle.rotationOffset);
                glowDrawer.color *= inEase * outEase;


                var rot = (particle.nextPosition - particle.position).ToRotation();
                lineDrawer.rotation = rot;
                lineDrawer.scale.Y = 0.8F;
                lineDrawer.scale.X = Vector2.Distance(particle.position, particle.nextPosition) / size;
                spriteBatch.Draw(lineDrawer);
            }

        }
        //base.Draw(spriteBatch, screenPos);
    }
}
