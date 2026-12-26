using Stellamod.Core.Metaballs;
using Stellamod.Core.Palettes;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Core.Shaders;
using System;
using System.Collections.Generic;
using Terraria;

namespace Stellamod.Core.Particles;

public class SpiralSmoke : ParticleUpdater<SpiralSmoke.Data>
{
    public struct Data : IParticleData
    {
        public Color color;
        public Vector2 position;
        public Vector2 velocity;
        public float radius;
        public float scale;
        public float rotation;
        public float frameTimer;
        public float timeLeft;
        public byte frame;
        public bool IsActive => timeLeft > 0;
    }
    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCs;
    public override ParticleFrameData FrameData => base.FrameData with
    {
        FrameCount = 11,
        Texture = AssetReferences.Assets.Textures.Particle.SpiralSmoke.KEY
    };
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = 0;
    }
    public void AddMetaballData(ref List<Vector3> metaballs)
    {
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            var ratio = EasingFunction.InOutSine(particle.timeLeft / 24f);
            metaballs.Add(new Vector3(DrawUtilities.WorldToScreenCoordinates(particle.position), particle.radius * ratio));
        }
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            if (particle.velocity.Length() > 1)
                particle.velocity *= 0.96f;
            particle.velocity = particle.velocity.RotatedBy(MathF.Sign(particle.velocity.X) * 0.12f);

            // particle.rotation += MathF.Sign(particle.velocity.X) * 0.08f;
            particle.frameTimer++;
            var denom = 0;
            if (particle.frame > 3)
                denom = 3;
            else
                denom = 2;
            if (particle.radius < 0.5f)
                denom *= 2;
            if (particle.frameTimer >= denom)
            {
                particle.frameTimer = 0;
                particle.frame++;
                if (particle.frame >= 11)
                {
                    particle.timeLeft = 0;
                }
            }
            particle.timeLeft--;
        }
    }
    void OldDraw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        /*
        var simpleGlowCircleDrawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset);
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];

            simpleGlowCircleDrawer.worldPosition = particle.position;

            simpleGlowCircleDrawer.CenterOrigin();
            simpleGlowCircleDrawer.scale = new Vector2(particle.scale) * 0.2f;
            simpleGlowCircleDrawer.rotation = particle.rotation;
            simpleGlowCircleDrawer.color = particle.color * 0.2f * EasingFunction.InOutSine((float)particle.timeLeft / 24F);
            simpleGlowCircleDrawer.color.A = 0;
            spriteBatch.Draw(simpleGlowCircleDrawer);
        }
        */
        /*
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            var framing = GetParticleFrame(particle.frame + 7);
            var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
            drawer.worldPosition = particle.position;
            drawer.sourceRect = framing.frame;
            drawer.CenterOrigin();
            drawer.scale = new Vector2(particle.scale);
            drawer.rotation = particle.rotation;
            drawer.color = particle.color.Towards(Color.Black, 0.6f);
            drawer.color.A = 255;
            spriteBatch.Draw(drawer);
        }*/

        spriteBatch.EndOut(out var oldParameters);
        using var backTarget = RT.Context(RenderTargets.ScreenTarget);
        using var frontTarget = RT.Context(RenderTargets.ScreenTarget);
        using var outlineRT = RT.Context(RenderTargets.ScreenTarget);
        using (RT.Clear(backTarget, Color.Transparent))
        {
            using (spriteBatch.Ctx(spriteBatch.Parameters with { blendState = CustomBlendStates.Max }))
            {
                for (var i = 0; i < _length; i++)
                {
                    ref var particle = ref _particles[i];
                    if (particle.radius > 0.5f)
                        continue;

                    var framing = GetParticleFrame(particle.frame);
                    var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
                    drawer.worldPosition = particle.position;
                    drawer.sourceRect = framing.frame;
                    drawer.CenterOrigin();
                    drawer.scale = new Vector2(particle.scale) * 1.3f * EasingFunction.OutExpo(particle.timeLeft / 32f);
                    drawer.rotation = particle.rotation;
                    drawer.color = Color.Lerp(particle.color, Color.White, EasingFunction.InOutSine(particle.timeLeft / 32f)).Towards(Color.Black, 0.15f);
                    spriteBatch.Draw(drawer);
                }
            }

        }
        using (RT.Clear(frontTarget, Color.Transparent))
        {
            using (spriteBatch.Ctx(spriteBatch.Parameters with { blendState = CustomBlendStates.Max }))
            {
                for (var i = 0; i < _length; i++)
                {

                    ref var particle = ref _particles[i];
                    if (particle.radius < 0.5f)
                        continue;
                    var framing = GetParticleFrame(particle.frame);
                    var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
                    drawer.worldPosition = particle.position;
                    drawer.sourceRect = framing.frame;
                    drawer.CenterOrigin();
                    drawer.scale = new Vector2(particle.scale);
                    drawer.rotation = particle.rotation;
                    drawer.color = Color.Lerp(particle.color, Color.White, EasingFunction.InOutSine(particle.timeLeft / 32f));
                    spriteBatch.Draw(drawer);
                }
            }

        }


        var outliner = AssetReferences.Assets.Effects.Generic.Outliner.CreatePixelPass();
        outliner.Parameters.texelSize = backTarget.Target.GetTexelSize() * 2;
        outliner.Apply();
        using (spriteBatch.Ctx(spriteBatch.Parameters with { effect = outliner.Shader, blendState = BlendState.AlphaBlend }))
        {
            spriteBatch.Draw(backTarget, Vector2.Zero, Color.DarkTurquoise.Towards(Color.Black, 0.3f));
        }
        using (spriteBatch.Ctx(spriteBatch.Parameters with { effect = outliner.Shader, blendState = BlendState.AlphaBlend }))
        {
            spriteBatch.Draw(frontTarget, Vector2.Zero, Color.Teal.Towards(Color.White, 0.3f));
        }
        spriteBatch.Begin(oldParameters);
    }
    void MetaballFailure(SpriteBatch spriteBatch, Vector2 sp)
    {
        var metaballList = new List<Vector3>();
        AddMetaballData(ref metaballList);
        spriteBatch.EndOut(out var oldParameters);

        using var rt = RT.Context(RenderTargets.ScreenTarget);
        using (RT.Clear(rt, Color.Transparent))
        {
            MetaballRenderer.PrepareMetaballContent(rt, metaballList);
        }


        var pass = AssetReferences.Assets.Effects.ElementalEnchanter.PhantasmalSmoke.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.noiseTex = new HlslSampler2D()
        {
            Texture = AssetReferences.Assets.NoiseTextures.Clouds6.Asset.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Parameters.ColorSpectrumTexture = PaletteAssets.FromPaletteFile(PaletteAssets.MIST).Value.ColorAtlas;
        pass.Apply();
        using (spriteBatch.Ctx(oldParameters with { effect = pass.Shader }))
        {
            spriteBatch.Draw(rt, Vector2.Zero, Color.White);

        }
        spriteBatch.Begin(oldParameters);
    }
    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {

        OldDraw(spriteBatch, screenPos);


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
        public static void CreateSpiralSmokeStars(Vector2 position, Vector2 velocity, Color color, float rotation, float scale, float timeLeft)
        {
            PS.SpiralSmokeStars.Spawn(new()
            {
                color = color,
                position = position,
                velocity = velocity,
                rotation = rotation,
                radius = 0.006f,
                scale = scale,
                timeLeft = timeLeft
            });
        }
        public static void CreateSpiralSmokeBack(Vector2 position, Vector2 velocity, Color color, float rotation, float scale, float timeLeft)
        {
            PS.SpiralSmoke.Spawn(new()
            {
                color = color,
                position = position,
                velocity = velocity,
                rotation = rotation,
                radius = 0.006f,
                scale = scale,
                timeLeft = timeLeft
            });
        }
        public static void CreateSpiralSmoke(Vector2 position, Vector2 velocity, Color color, float rotation, float scale, float timeLeft)
        {
            PS.SpiralSmoke.Spawn(new()
            {
                color = color,
                position = position,
                velocity = velocity,
                rotation = rotation,
                radius = 1f,
                scale = scale,
                timeLeft = timeLeft
            });
        }
    }
}