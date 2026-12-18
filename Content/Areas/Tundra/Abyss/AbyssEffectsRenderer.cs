using Stellamod.Core.Particles;
using Stellamod.Content.Areas.Tundra.Abyss.EnemiesAB;
using Stellamod.Content.Biomes;
using Stellamod.Core;
using Stellamod.Core.Backgrounds;
using Stellamod.Core.LunarLightingSystem;
using Stellamod.Core.Palettes;
using Stellamod.Core.Rendering.RTs;
using Stellamod.WorldG;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Stellamod.Content.Areas.Tundra.Abyss;

public struct WaterfallDraw
{
    public Rectangle waterfallRect;
    public Color waterfallColor;
}



[Autoload(Side = ModSide.Client)]
public class AbyssEffectsRenderer : ModSystem
{
    private float _thickFogAlpha;
    private Vector2 _abyssWaterFall;
    public Vector2 sceneWaterfallPos;

    /// <summary>
    /// When set to true, finds all waterfalls in the abyss and puts them in a list, then sets it to false
    /// </summary>
    public static bool rebuildWaterfalls;
    public static Color TileGlowColor;

    /// <summary>
    /// All waterfalls that should be rendered to the screen
    /// </summary>
    public static readonly List<WaterfallDraw> AbyssWaterfallPoints = new();
    public static readonly List<Action> OverWater = new();
    public override void Load()
    {
        base.Load();
        On_Main.Ambience += WaterfallAmbience;
        On_Main.RenderTiles += ResetSpecialPoints;
        On_Main.RenderWalls += ResetSpecialPoints;

        On_Main.DoDraw_WallsAndBlacks += RenderAroundWalls;
        On_Main.DoDraw_DrawNPCsBehindTiles += RenderFogInFrontOfWalls;
        On_Main.DrawInfernoRings += DrawOverWater;
        On_OverlayManager.Draw += DrawPostProcessingPasses;
        CustomBGManager.OnPostDrawCustomBG += DrawFogOverBackground;
    }

    private void RenderFogInFrontOfWalls(On_Main.orig_DoDraw_DrawNPCsBehindTiles orig, Main self)
    {
        orig(self);
        if (Main.LocalPlayer.ZoneAbyss)
        {
            {
                var spriteBatch = Main.spriteBatch;
                //Render fog in front of walls
                var noiseSprite = AssetReferences.Assets.NoiseTextures.Clouds.Asset.Value;
                var ditherSprite = AssetReferences.Assets.Dithering.Dither8x8DoubleScaled.Asset.Value;
                var pass = AssetReferences.Assets.Effects.Abyss.AbyssFog.CreateBlackPass();
                HlslSampler sampler = new HlslSampler();
                sampler.Sampler = SamplerState.PointWrap;
                sampler.Texture = noiseSprite;
                pass.Parameters.spriteSampler = sampler;

                HlslSampler ditherSampler = new HlslSampler();
                ditherSampler.Sampler = SamplerState.PointWrap;
                ditherSampler.Texture = ditherSprite;
                pass.Parameters.ditherSampler = ditherSampler;

                pass.Parameters.time = Main.GlobalTimeWrappedHourly * 0.4f;
                pass.Parameters.ditherTexelSize = ditherSprite.GetTexelSize();
                pass.Parameters.spriteSize = noiseSprite.Size();

                Vector2 texelSize = Vector2.One / new Vector2(Main.screenWidth, Main.screenHeight);
                Vector2 screenoffset = Main.screenPosition * texelSize;
                screenoffset *= (1f / 2f);
                screenoffset.Y *= 2f;


                pass.Parameters.screenOffset = screenoffset + new Vector2(Main.GlobalTimeWrappedHourly * -0.01f, 0);
                pass.Apply();


                spriteBatch.Begin(
                    SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    SamplerState.PointWrap,
                    DepthStencilState.Default,
                    Main.Rasterizer,
                    pass.Shader,
                    Main.GameViewMatrix.TransformationMatrix);


                Color fogColor = Color.Lerp(Color.White, Color.Blue, 0.36f);

                float alpha = 0.35f;


                spriteBatch.Draw(noiseSprite, Vector2.Zero, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), fogColor * alpha);

                spriteBatch.End();
            }
        }
    }

    public override void Unload()
    {
        base.Unload();
        CustomBGManager.OnPostDrawCustomBG -= DrawFogOverBackground;
    }
    private void DrawFogOverBackground(OverlayManager manager, SpriteBatch batch, RenderLayers layers, bool arg4)
    {
        if (!BiomeWaterfallsAvailable())
            return;
        var noiseSprite = AssetReferences.Assets.NoiseTextures.Clouds.Asset.Value;
        var ditherSprite = AssetReferences.Assets.Dithering.Dither8x8DoubleScaled.Asset.Value;
        var pass = AssetReferences.Assets.Effects.Abyss.AbyssFog.CreateBlackPass();
        HlslSampler sampler = new HlslSampler();
        sampler.Sampler = SamplerState.PointWrap;
        sampler.Texture = noiseSprite;
        pass.Parameters.spriteSampler = sampler;

        HlslSampler ditherSampler = new HlslSampler();
        ditherSampler.Sampler = SamplerState.PointWrap;
        ditherSampler.Texture = ditherSprite;
        pass.Parameters.ditherSampler = ditherSampler;

        pass.Parameters.time = Main.GlobalTimeWrappedHourly * 0.4f;
        pass.Parameters.ditherTexelSize = ditherSprite.GetTexelSize();
        pass.Parameters.spriteSize = noiseSprite.Size();
        pass.Parameters.screenOffset = DrawUtilities.CalculateScreenOffset(new Rectangle(0, 0, Main.screenWidth, Main.screenHeight)) * 0.3f;
        pass.Apply();
        using(batch.Ctx(batch.Parameters with { effect = pass.Shader }))
        {
            Color fogColor = Color.Lerp(Color.White, Color.Blue, 0.3f);
            batch.Draw(noiseSprite, Vector2.Zero, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), fogColor * 0.36f);
        }

    //    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
    }


    private void WaterfallAmbience(On_Main.orig_Ambience orig)
    {
        if (Main.LocalPlayer.ZoneAbyss)
        {
            if (Main.GameUpdateCount % 15 == 0)
            {
                float lowestDistance = 9999999;
                Vector2 worldPos = Vector2.Zero;
                foreach (var rect in AbyssWaterfallPoints)
                {
                    float d = Vector2.DistanceSquared(rect.waterfallRect.Bottom(), Main.LocalPlayer.Center);
                    if (d < lowestDistance)
                    {
                        worldPos = rect.waterfallRect.Bottom();
                        lowestDistance = d;
                    }
                }
                _abyssWaterFall = worldPos;
            }

            Main.ambientWaterfallX = _abyssWaterFall.X;
            Main.ambientWaterfallY = _abyssWaterFall.Y;
            Main.ambientWaterfallStrength = 600;
        }

        orig();
    }


    private void PrepareWaterfallTargetContent()
    {
        //Waterfall shading
        var pass = AssetReferences.Assets.Effects.Abyss.Waterfall.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly * 0.75f;

        var noiseSampler = new HlslSampler();
        noiseSampler.Sampler = SamplerState.LinearWrap;
        noiseSampler.Texture = AssetReferences.Assets.NoiseTextures.PerlinNoise.Asset.Value;
        pass.Parameters.noiseSampler = noiseSampler;

        var whrilySampler = new HlslSampler();
        whrilySampler.Sampler = SamplerState.LinearWrap;
        whrilySampler.Texture = AssetReferences.Assets.NoiseTextures.WaterCaustics.Asset.Value;

        pass.Parameters.whirlyNoiseSampler = whrilySampler;
        pass.Parameters.waveStrength = 0.5f;
        pass.Parameters.ColorSpectrumTexture = PaletteAssets.FromPaletteFile(PaletteAssets.ABYSSWATERFALL).Value.ColorAtlas;
        pass.Apply();

        SpriteBatch spriteBatch = Main.spriteBatch;
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset, Vector2.Zero);
        drawer.drawOrigin = Vector2.Zero;

        using (new SpritebatchContext(spriteBatch, SpritebatchParams.InWorldAndZoomed() with
        {
            effect = pass.Shader,
            blendState = CustomBlendStates.Max,
            samplerState = SamplerState.AnisotropicWrap
        }))
        {
            //int i = 0;
            int spX = (int)Main.screenPosition.X;
            int spY = (int)Main.screenPosition.Y;
            foreach (var wf in AbyssWaterfallPoints)
            {
                Rectangle screenREct = wf.waterfallRect;
                screenREct.X -= spX;
                screenREct.Y -= spY;
                drawer.dstRect = screenREct;
                drawer.color = wf.waterfallColor;
                spriteBatch.Draw(drawer);
            }

        }
        sceneWaterfallPos = Main.screenPosition;
    }

    private void DrawOverWater(On_Main.orig_DrawInfernoRings orig, Main self)
    {
        orig(self);
        if (OverWater.Count <= 0)
            return;
        using (new SpritebatchContext(Main.spriteBatch, SpritebatchParams.InWorldAndZoomed()))
        {
            foreach (var action in OverWater)
            {
                action();
            }
        }

    }
    public override void ClearWorld()
    {
        base.ClearWorld();
        rebuildWaterfalls = true;
    }

    public override void PreUpdateNPCs()
    {
        base.PreUpdateNPCs();
        OverWater.Clear();
        Color glowColor = Color.Lerp(Color.LightGray, Color.SkyBlue, ExtraMath.Osc(0f, 1f, speed: 1)) * BellFlowerSystem.WhisperingAlpha;
        glowColor *= ExtraMath.Osc(0.6f, 1f);
        glowColor.A = 0;
        TileGlowColor = glowColor;
    }
    private bool BiomeWaterfallsAvailable()
    {
        return Main.LocalPlayer.ZoneAbyss || Main.LocalPlayer.GetModPlayer<MyPlayer>().ZoneAurelus;
    }
    private void ResetSpecialPoints(On_Main.orig_RenderWalls orig, Main self)
    {

        orig(self);
    }

    private void ResetSpecialPoints(On_Main.orig_RenderTiles orig, Main self)
    {
        orig(self);

        if (BellFlowerSystem.WhisperingAlpha < 0.01f)
            return;

        var pass = AssetReferences.Assets.Effects.Generic.Outliner.CreatePixelPass();
        pass.Parameters.texelSize = Main.instance.tileTarget.GetTexelSize() * 2;
        pass.Apply();
        SpriteBatch spriteBatch = Main.spriteBatch;
        using var tileTargetSwap = RT.Context(RenderTargets.TileTarget);
        using(RT.Clear(tileTargetSwap, Color.Transparent))
        {
            spriteBatch.Begin(
                SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                pass.Shader);
            spriteBatch.Draw(Main.instance.tileTarget, Vector2.Zero, AbyssEffectsRenderer.TileGlowColor);
            spriteBatch.End();
        }

        spriteBatch.GraphicsDevice.SetRenderTarget(Main.instance.tileTarget);
        spriteBatch.GraphicsDevice.Clear(Color.Transparent);
        spriteBatch.Begin();
        spriteBatch.Draw(tileTargetSwap, Vector2.Zero, Color.White);
        spriteBatch.End();
        spriteBatch.GraphicsDevice.SetRenderTarget(null);
    }


    private void FindWaterfallsToRender()
    {

        Rectangle screnRect = new Rectangle(
            (int)Main.screenPosition.X,
            (int)Main.screenPosition.Y,
            Main.screenWidth,
            Main.screenHeight);
        screnRect = screnRect.CenterPad(1900);


        AbyssWaterfallPoints.Clear();


        Point location = new Vector2(screnRect.Location.X, screnRect.Location.Y).ToTileCoordinates();
        Point size = new Point(screnRect.Width / 16, screnRect.Height / 16);
        Rectangle tileRect = new Rectangle(location.X, location.Y, size.X, size.Y);

        foreach (var waterfall in FancyWaterfalls.FancyWaterfallPoints)
        {
            if (!tileRect.Contains(waterfall.TilePoint))
                continue;

            int bottomPoint = TileUtilities.FallForWaterfallTile(waterfall.TilePoint.X, waterfall.TilePoint.Y + 2);
            int fallHeight = bottomPoint - waterfall.TilePoint.Y;

            Point bottom = waterfall.TilePoint + new Point(0, fallHeight + 1);
            Vector2 topWorld = waterfall.TilePoint.ToWorldCoordinates();
            Vector2 bottomWorld = bottom.ToWorldCoordinates();
            Rectangle rect = new Rectangle((int)topWorld.X, (int)topWorld.Y, 16, (int)(bottomWorld.Y - topWorld.Y));
            rect.Height -= 8;
            rect = rect.CenterPad(32);
            WaterfallDraw waterfallDraw = new WaterfallDraw
            {
                waterfallRect = rect,
                waterfallColor = LunarColor.AbyssWaterfall * 0.35f * ExtraMath.Osc(0.7f, 1f, speed: 0, offset: rect.X)
            };
            AbyssWaterfallPoints.Add(waterfallDraw);
        }
    }

    public override void PostUpdateEverything()
    {
        base.PostUpdateEverything();
        float targetAlpha = BellFlowerSystem.RungBellFlowerCount / 2f;
        if (BellFlowerSystem.WhisperingCountdown > 0)
            targetAlpha = 0;
        _thickFogAlpha = MathHelper.Lerp(_thickFogAlpha, targetAlpha, 0.05f);


        float gameUpdateCount = Main.GameUpdateCount;
        var rand = Main.rand;
        if(Main.GameUpdateCount % 15 == 0)
        {
            FindWaterfallsToRender();
        }

        if (AbyssWaterfallPoints.Count <= 0)
            return;

        foreach (WaterfallDraw wf in AbyssWaterfallPoints)
        {
            Rectangle crashRect = wf.waterfallRect;
            if (rand.Next(0, 16) != 0)
                continue;

            Vector2 crashPoint = crashRect.Bottom();
            Vector2 crashParticlePoint = crashPoint;
            float updateCount = gameUpdateCount + wf.waterfallRect.X;
            crashParticlePoint.X += rand.Next(-128, 128);
            PS.WaterfallCrashDust.Spawn(WaterfallCrashDustData.Default with
            {
                position = crashParticlePoint,
                velocity = Main.rand.NextVector2Circular(8, 4),
                timeLeft = 50,
                rotation = updateCount % 3.14f,
                scale = ((updateCount % 0.5f) + 1) * 0.9f
            });
        }

    }


    private void DrawPostProcessingPasses(On_OverlayManager.orig_Draw orig, OverlayManager self, SpriteBatch spriteBatch, RenderLayers layer, bool beginSpriteBatch)
    {
        if (layer == RenderLayers.All && beginSpriteBatch && !Main.gameMenu && LightingHelper.CanRenderPostProcessingEffects)
        {
            if (BiomeWaterfallsAvailable())
            {
                var noiseSprite = AssetReferences.Assets.NoiseTextures.Clouds.Asset.Value;
                var ditherSprite = AssetReferences.Assets.Dithering.Dither8x8DoubleScaled.Asset.Value;
                var pass = AssetReferences.Assets.Effects.Abyss.AbyssFog.CreateBlackPass();
                HlslSampler sampler = new HlslSampler();
                sampler.Sampler = SamplerState.PointWrap;
                sampler.Texture = noiseSprite;
                pass.Parameters.spriteSampler = sampler;

                HlslSampler ditherSampler = new HlslSampler();
                ditherSampler.Sampler = SamplerState.PointWrap;
                ditherSampler.Texture = ditherSprite;
                pass.Parameters.ditherSampler = ditherSampler;

                pass.Parameters.time = Main.GlobalTimeWrappedHourly * 0.4f;
                pass.Parameters.ditherTexelSize = ditherSprite.GetTexelSize();
                pass.Parameters.spriteSize = noiseSprite.Size();
      
                pass.Parameters.screenOffset = DrawUtilities.CalculateScreenOffset(new Rectangle(0, 0, Main.screenWidth, Main.screenHeight)) * 0.9f + new Vector2(Main.GlobalTimeWrappedHourly * -0.02f, 0);
                pass.Apply();


                spriteBatch.Begin(
                    SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    SamplerState.PointWrap,
                    DepthStencilState.Default,
                    Main.Rasterizer,
                    pass.Shader,
                    Main.GameViewMatrix.TransformationMatrix);


                Color fogColor = Color.Lerp(Color.White, Color.Blue, 0.7f);

                float alpha = 0.23f;
                alpha += _thickFogAlpha * 0.3f;

                spriteBatch.Draw(noiseSprite, Vector2.Zero, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), fogColor * alpha);
                spriteBatch.Draw(noiseSprite, Vector2.Zero, new Rectangle(512, 512, Main.screenWidth, Main.screenHeight), fogColor * BellFlowerSystem.WhisperingDistanceAlpha * 0.4f);

                spriteBatch.End();
            }
            if (BellFlowerSystem.WhisperingAlpha > 0)
            {

                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);
                spriteBatch.Draw(
                    AssetReferences.Assets.GlowMasks.WhiteSquare.Asset.Value,
                    new Rectangle(0, 0, Main.screenWidth * 2, Main.screenHeight * 2),
                    Color.DarkGray * 0.35f * BellFlowerSystem.WhisperingAlpha);
                spriteBatch.End();
            }
        }
        orig(self, spriteBatch, layer, beginSpriteBatch);
    }

    void RenderFog()
    {

    }
    private void RenderAroundWalls(On_Main.orig_DoDraw_WallsAndBlacks orig, Main self)
    {

        orig(self);

        //     Main.NewText(AbyssWaterfallPoints.Count);
        if (AbyssWaterfallPoints.Count > 0)
        {

            SpriteBatch spriteBatch = Main.spriteBatch;
            spriteBatch.EndOut(out var oldParameters);
            
            //Render to waterfall render target
            using var handle = RT.Context(RenderTargets.ScreenTarget);
            //A target is needed to properly blend the waterfalls together
            using(RT.Clear(handle, Color.Transparent))
            {
                PrepareWaterfallTargetContent();
            }



            {
                //Render waterfall render target to screen
                var pass = AssetReferences.Assets.Effects.Abyss.WaterfallOutline.CreatePixelPass();
                pass.Parameters.texelSize = Vector2.One / new Vector2(Main.screenWidth, Main.screenHeight);
                pass.Apply();
                using (new SpritebatchContext(spriteBatch, oldParameters with
                {
                    effect = pass.Shader,
                    matrix = Matrix.identity
                }))
                {
                    spriteBatch.Draw(handle, sceneWaterfallPos - Main.screenPosition, Color.White);
                }
            }

            //resume sprite batch
            spriteBatch.Begin(oldParameters);
        }
    }
}
