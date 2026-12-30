using Stellamod.Assets;
using Stellamod.Content.Biomes;
using Stellamod.Core.Particles;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Visual.Particles;
using System;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace Stellamod.Core.Shaders;

[Autoload(Side = ModSide.Client)]
public class AuroraEffectRenderer : ModSystem
{
    private float _activeTimer;
    public static float effectTimer;
    public override void Load()
    {
        base.Load();
        On_OverlayManager.Draw += DrawAurora;
    }

    private void DrawAurora(On_OverlayManager.orig_Draw orig, OverlayManager self, SpriteBatch spriteBatch, RenderLayers layer, bool beginSpriteBatch)
    {
        if (Main.gameMenu)
        {
            orig(self, spriteBatch, layer, beginSpriteBatch);
            return;
        }

        RenderLayers targetLayer = Main.LocalPlayer.ZoneMoonspiralTower ? RenderLayers.ForegroundWater : RenderLayers.Background;
        if (layer == RenderLayers.Background)
        {
            if (!Main.gameMenu && _activeTimer > 0)
            {
                spriteBatch.EndOut(out var oldParameters);
                using var auroraRT = RT.Context(RenderTargets.QuarterScreenTarget);
                using (RT.Clear(auroraRT, Color.Transparent))
                {
                    PrepareAuroraContent(auroraRT);
                }

                float opacity = _activeTimer / 120f;
                var starsTexture = TextureRegistry.StarNoise2;
                var noiseTexture = TextureRegistry.BlurryPerlinNoise2;
                MiscShaderData eff = GameShaders.Misc["LunarVeil:RoyalCapitalStars"];

                eff.Shader.Parameters["primaryTexture"].SetValue(starsTexture.Value);
                eff.Shader.Parameters["primaryTextureSize"].SetValue(starsTexture.Value.Size());
                eff.Shader.Parameters["resolution"].SetValue(new Vector2(Main.screenWidth, Main.screenHeight));
                eff.UseImage2(noiseTexture);
                eff.Shader.Parameters["uDirection"].SetValue(Main.screenPosition * 0.0001f);
                Vector2 parallax = Vector2.One / new Vector2(Main.screenWidth, Main.screenHeight);
                eff.Shader.Parameters["uImageOffset"].SetValue(parallax);
                eff.UseOpacity(opacity);
                eff.Apply();

                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, Main.Rasterizer, eff.Shader, Main.BackgroundViewMatrix.TransformationMatrix);
                spriteBatch.Draw(starsTexture.Value,
                   new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                    null, Color.White * 0.3f);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred,
                      BlendState.AlphaBlend,
                      SamplerState.AnisotropicClamp,
                      DepthStencilState.None,
                      RasterizerState.CullCounterClockwise,
                      null);
                Color rayColor = Color.White;
                spriteBatch.Draw(auroraRT, new Vector2(0, -256), null, rayColor, 0, Vector2.Zero, 4, SpriteEffects.None, 0);


                rayColor *= 0.5f;
                rayColor.A = 0;
                spriteBatch.Draw(auroraRT, new Vector2(0, -256), null, rayColor, 0, Vector2.Zero, 4, SpriteEffects.None, 0);
                spriteBatch.End();
                spriteBatch.Begin(oldParameters);
            }
        }

        orig(self, spriteBatch, layer, beginSpriteBatch);
    }

    public override void PostUpdateEverything()
    {
        base.PostUpdateEverything();

        bool isActive = Main.LocalPlayer.ZoneSnow && !Main.dayTime && Main.LocalPlayer.ZoneOverworldHeight;
        isActive |= Main.LocalPlayer.ZoneHarmonicCoralways;
        isActive |= Main.LocalPlayer.ZoneMoonspiralTower;
        isActive |= Main.LocalPlayer.ZoneAbyss;
        isActive |= effectTimer > 0;

        if (effectTimer > 0)
            effectTimer--;
        //isActive |= Main.LocalPlayer.GetModPlayer<BiomePlayer>().ZoneEdgeoftheMoon;
        if (isActive)
        {
            _activeTimer++;
            if (!Main.LocalPlayer.ZoneAbyss)
            {
                if(!Main.LocalPlayer.ZoneHarmonicCoralways && !Main.LocalPlayer.ZoneDeepBelowCoralways)
                {
                    if (MoonUtils.Rand.NextBool(12))
                    {
                        float xRand = MoonUtils.Rand.NextFloat(-1000, 1000);
                        float yRand = MoonUtils.Rand.NextFloat(-1000, 1000);
                        PS.FallingDarkspaceStar.Spawn(new()
                        {
                            position = Main.LocalPlayer.Center + new Vector2(xRand, yRand),
                            color = Color.White,
                            timeLeft = 180
                        });
                    }
                }
   

                if (MoonUtils.Rand.NextBool(9))
                {
                    Vector2 startPosition = Main.LocalPlayer.Top;
                    startPosition.Y -= 1000;
                    startPosition.X += MoonUtils.Rand.NextFloat(-1000, 1000);
                    Point tilePosition = startPosition.ToTileCoordinates();
                    for (int i = 0; i < 200; i++)
                    {
                        if (!WorldGen.InWorld(tilePosition.X, tilePosition.Y) || !WorldGen.SolidTile(tilePosition))
                        {
                            tilePosition.Y += 1;
                        }

                        else
                        {
                            break;
                        }
                    }

                    Vector2 spawnPoint = tilePosition.ToWorldCoordinates();
                    float scale = MoonUtils.Rand.NextFloat(0.2f, 0.3f);
                    Vector2 spawnVelocity = -Vector2.UnitY * 1;
                    SparkleParticle sp = SparkleParticle.Spawn(spawnPoint, spawnVelocity, Color.White, Scale: scale);
                    sp.innerColor = Color.White;
                    sp.outerColor = Color.Blue;
                    sp.gravity = 0;
                }
            }


        }
        else
        {
            _activeTimer--;
        }

        _activeTimer = Math.Clamp(_activeTimer, 0f, 60f);

    }




    private void PrepareAuroraContent(RenderTargetHandle auroraRT)
    {
        SpriteBatch spriteBatch = Main.spriteBatch;
        float ease = EasingFunction.InOutSine(_activeTimer / 60f);
        SkyGradientShader skyGradientShader = SkyGradientShader.Instance;
        skyGradientShader.H = 0;
        skyGradientShader.Bend = -0.24f;
        skyGradientShader.StartColor = Color.Transparent;
        skyGradientShader.MidColor = Color.Lerp(Color.Transparent, Color.Blue * 0.5f, ease);
        skyGradientShader.EndColor = Color.Transparent;
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicWrap, DepthStencilState.None, RasterizerState.CullNone,
            skyGradientShader.Effect);


        Rectangle targetRectangle = new Rectangle(0, 0, auroraRT.Width, auroraRT.Height);
        spriteBatch.Draw(AssetManager.GlowMask.EmptyGradient.Value, targetRectangle, Color.Blue * ease * 0.72f);
        spriteBatch.End();

        AuroraShader auroraShader = AuroraShader.Instance;
        auroraShader.Parallax = new Vector2(Main.screenPosition.X, 0) * (Vector2.One / new Vector2(Main.screenWidth, Main.screenHeight)) * 0.25f;
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicWrap, DepthStencilState.None, RasterizerState.CullNone,
            auroraShader.Effect);


        //TODO: we probably don't need this many draws
        //And could do more in the shader itself
        Rectangle dstRect = new Rectangle(-8, 32, (int)(auroraRT.Width * 1.5f), (int)(auroraRT.Height * 0.5f));

        Texture2D texture = AssetManager.Noise.AuroraRays.Value;
        Rectangle srcRect = new Rectangle(256, 0, texture.Width, texture.Height);
        Rectangle srcRect2 = new Rectangle(127, 0, texture.Width, texture.Height);
        Color rayColor = Color.White;
        rayColor.A = 0;

        ease *= ExtraMath.Osc(0.75f, 1f, speed: 0.4f);
        Vector2 origin = new Vector2(texture.Width, texture.Height) * 0.5f;
        float rotation = MathHelper.ToRadians(5);
        float backRotation = MathHelper.ToRadians(-2);
        spriteBatch.Draw(texture, dstRect, srcRect, rayColor * 0.8f * ease, rotation, Vector2.Zero, SpriteEffects.None, 0);
        //    spriteBatch.Draw(texture, dstRect, srcRect2, rayColor * 0.3f, rotation, Vector2.Zero, SpriteEffects.None, 0);

        Rectangle dstRect2 = new Rectangle(-8, 0, (int)(auroraRT.Width * 1.5f), (int)(auroraRT.Height * 0.25f));
        spriteBatch.Draw(texture, dstRect2, srcRect, rayColor * 0.125f * ease * 0.5f, backRotation, Vector2.Zero, SpriteEffects.FlipHorizontally, 0);
        spriteBatch.Draw(texture, dstRect2, srcRect, rayColor * 0.125f * ease * 0.5f, -backRotation, Vector2.Zero, SpriteEffects.FlipVertically, 0);

        Color rayColorGlow = Color.White;
        rayColorGlow.A = 0;
        Rectangle dstRect3 = new Rectangle(-8, 0, (int)(auroraRT.Width * 2f), (int)(auroraRT.Height * 0.4f));
        spriteBatch.Draw(texture, dstRect3, srcRect, rayColorGlow * 0.125f * ease * 0.5f, rotation, Vector2.Zero, SpriteEffects.None, 0);

        //    spriteBatch.Draw(texture, dstRect2, srcRect2, rayColor * 0.3f, backRotation, Vector2.Zero, SpriteEffects.FlipHorizontally, 0);

        Color rayColorGlow2 = Color.White;
        rayColorGlow2.A = 0;
        Rectangle dstRect4 = new Rectangle(-8, 0, (int)(auroraRT.Width * 2f), (int)(auroraRT.Height * 0.4f));
        spriteBatch.Draw(texture, dstRect4, srcRect, rayColorGlow2 * 0.35f * ease * 0.75f, rotation, Vector2.Zero, SpriteEffects.None, 0);

        Color rayColorGlow3 = Color.White;
        rayColorGlow3.A = 0;
        spriteBatch.Draw(texture, dstRect4, srcRect, rayColorGlow3 * 0.4f * ease * 0.75f, rotation, Vector2.Zero, SpriteEffects.None, 0);
        spriteBatch.End();

    }
}
