using Stellamod.Core.Palettes;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering.RTs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace Stellamod.Core.Particles;
public class FireParticle : ParticleUpdater<FireParticle.Data>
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
    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCsAdditive;
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 4, Texture = AssetReferences.Assets.Textures.Particle.FireParticle.KEY };
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)Rnd.Next(4);
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for(var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.scale *= 0.96F;
            particle.rotation += 0.05f * MathF.Sign(particle.velocity.X);

            particle.velocity.Y = MathHelper.Lerp(particle.velocity.Y, -0.5f, 0.1f);
            particle.velocity *= 0.92f;
            particle.timeLeft--;
        }
    }
    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        var pass = AssetReferences.Assets.Effects.ElementalEnchanter.FlameParticle.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.ColorSpectrumTexture = PaletteAssets.FromPaletteFile(PaletteAssets.FIREBREATH).Value.ColorAtlas;
        pass.Apply();
        using var rt = RT.Context(RenderTargets.ScreenTarget);
        spriteBatch.EndOut(out var oldParameters);
        using(RT.Clear(rt, Color.Transparent))
        {
            using (spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader, matrix = Matrix.Identity, blendState = CustomBlendStates.Max }))
            {
                for (var i = 0; i < _length; i++)
                {

                    ref var particle = ref _particles[i];
                    var framing = GetParticleFrame(particle.frame);
                    var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
                    drawer.worldPosition = particle.position;
                    drawer.sourceRect = framing.frame;
                    drawer.CenterOrigin();
                    drawer.scale = new Vector2(particle.scale) * 0.9f;
                    drawer.rotation = particle.rotation;
                    drawer.color = Color.Lerp(Color.Black, Color.White, EasingFunction.InOutSine((float)particle.timeLeft / 60F)) ;
                    spriteBatch.Draw(drawer);
                }
            }
        }
        spriteBatch.Begin(oldParameters);
        spriteBatch.Draw(rt, Vector2.Zero, Color.White);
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
        public static void CreateFlameParticle(Vector2 position, Vector2 velocity, float rotation, float scale, float timeLeft)
        {
            PS.FireParticle.Spawn(new()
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