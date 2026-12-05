using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Stellamod.Common.Shaders;
using Stellamod.Common.Pixelation;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Common.Particles
{
    public partial class ParticleSystem : ModSystem
    {
        private static bool _sortParticleArray;
        private ParticleComparer _particleComparer;

        public static int MaxParticleCount => 500;
        public static List<LegacyParticle> Particles = new(MaxParticleCount);
        public static List<LegacyParticle> BlackParticles = new(MaxParticleCount);

        public static Asset<Texture2D>[] ParticleAssets;

        public override void Load()
        {
            base.Load();
            _particleComparer = new ParticleComparer();
            On_Main.DrawDust += DrawMainParticles;
        }

     
        public override void PostAddRecipes()
        {
            if (Main.dedServ)
                return;

            ParticleAssets = new Asset<Texture2D>[ParticleLoader.ParticleCount];

            for (int i = 0; i < ParticleLoader.ParticleCount; i++)
            {
                LegacyParticle particle = ParticleLoader.GetParticle(i);
                if (particle != null)
                    ParticleAssets[i] = ModContent.Request<Texture2D>(particle.Texture);
            }
        }

        public override void Unload()
        {
            On_Main.DrawDust -= DrawMainParticles;
            ParticleLoader.Unload();

            ParticleAssets = null;
            Particles?.Clear();
            Particles = null;
            BlackParticles?.Clear();
            BlackParticles = null;
        }
        


        public override void PostUpdateDusts()
        {
            UpdateParticle();
        }

        public static void UpdateParticle()
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            for (int i = 0; i < Particles.Count; i++)
            {
                LegacyParticle particle = Particles[i];

                if (particle == null)
                    continue;

                particle.Update();
                if (particle.ShouldUpdateCenter())
                    particle.Center += particle.Velocity;

                if (particle.shouldKilledOutScreen && !LegacyParticleUtils.OnScreen(particle.Center - Main.screenPosition))
                    particle.active = false;

                if (particle.Scale < 0.001f)
                    particle.active = false;

                if (particle.fadeIn > 1000)
                    particle.active = false;
            }


            for (int i = 0; i < BlackParticles.Count; i++)
            {
                LegacyParticle particle = BlackParticles[i];

                if (particle == null)
                    continue;

                particle.Update();
                if (particle.ShouldUpdateCenter())
                    particle.Center += particle.Velocity;

                if (particle.shouldKilledOutScreen && !LegacyParticleUtils.OnScreen(particle.Center - Main.screenPosition))
                    particle.active = false;

                if (particle.Scale < 0.001f)
                    particle.active = false;

                if (particle.fadeIn > 1000)
                    particle.active = false;
            }

            Particles.RemoveAll(p => p == null || !p.active);
            BlackParticles.RemoveAll(p => p == null || !p.active);
        }

        private void DrawMainParticles(On_Main.orig_DrawDust orig, Main self)
        {
            orig(self);
            PixelationManager.QueueSpritebatchDrawAction(DrawAlphaPixelParticles, DrawLayer.OverNPCsWithOutline);
            PixelationManager.QueueSpritebatchDrawAction(DrawPixelParticles, DrawLayer.OverNPCsAdditive);
        }

        public void DrawBlackParticles(SpriteBatch spriteBatch)
        {
            BaseShader myCustomShader = null;
            for (int i = 0; i < BlackParticles.Count; i++)
            {
                var particle = BlackParticles[i];
                if (particle == null || !particle.active)
                    continue;

                if (!LegacyParticleUtils.OnScreen(particle.Center - Main.screenPosition))
                    continue;

                if (particle.customShader != myCustomShader)
                {
                    spriteBatch.End();
                    myCustomShader = particle.customShader;
                    if (myCustomShader == null)
                        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, default, default, default, Main.GameViewMatrix.TransformationMatrix);
                    else
                    {
                        spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
                            myCustomShader.Effect, Main.GameViewMatrix.TransformationMatrix);
                    }
                }
                particle.Draw(spriteBatch);
            }
        }
        public void DrawAlphaPixelParticles(SpriteBatch spriteBatch, Vector2 screenPos)
        {
  
            DrawBlackParticles(spriteBatch);
        }
        public void DrawPixelParticles(SpriteBatch spriteBatch, Vector2 screenPos)
        {
         
            DrawParticles(spriteBatch);
        }

        public void DrawParticles(SpriteBatch spriteBatch)
        {
            BaseShader myCustomShader = null;
            if (_sortParticleArray)
            {
                Particles.Sort(_particleComparer);
                _sortParticleArray = false;
            }
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.PointWrap, default, default, null, Main.GameViewMatrix.TransformationMatrix);
            for (int i = 0; i < Particles.Count; i++)
            {
                var particle = Particles[i];
                if (particle == null || !particle.active)
                    continue;

                if (!LegacyParticleUtils.OnScreen(particle.Center - Main.screenPosition))
                    continue;

                if (particle.customShader != myCustomShader || spriteBatch.GraphicsDevice.BlendState != BlendState.Additive)
                {
                    spriteBatch.End();
                    myCustomShader = particle.customShader;
                    if (myCustomShader == null)
                        spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.PointWrap, default, default, default, Main.GameViewMatrix.TransformationMatrix);
                    else
                    {
                        spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
                            myCustomShader.Effect, Main.GameViewMatrix.TransformationMatrix);
                    }
                }
                particle.Draw(spriteBatch);
            }
        }

        public static void AddParticle<T>(T p) where T : LegacyParticle
        {
            Particles.Add(p);
            _sortParticleArray = true;
        }

        public static void AddBlackParticle<T>(T p) where T : LegacyParticle
        {
            BlackParticles.Add(p);
            _sortParticleArray = true;
        }
    }
}
