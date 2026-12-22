using MonoMod.Cil;
using Stellamod.Assets;
using Stellamod.Core.Metaballs;
using Stellamod.Core.Particles;
using Stellamod.Core.Shaders;
using Stellamod.Content.Biomes;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering.RTs;
using Stellamod.WorldG;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;
using ReLogic.Content;
using Terraria.Graphics;

namespace Stellamod.Core.Rendering;

[Autoload(Side = ModSide.Client)]
public class MoonWaterSystem : ModSystem
{
    private struct HeightDraw
    {
        public Vector2 tilePoint;
        public float height;
    }
    private static Point GetWaterTargetSize()
    {
        return new Point(Main.waterTarget.Width, Main.waterTarget.Height);
    }
    private Vector3[] _surfaceLiquidPointsBuffer = new Vector3[252];
    VertexPositionColor[] _reflectionGradientVerticesBuffer = new VertexPositionColor[252 * 4];
    private int _surfaceLiquidPointsLength;
    int _reflectionGradientVertexCount;
    private WaterSurfacePointLightMap _waterSurfacePointLightMap;
    private readonly HashSet<Point> _edgeWaterPoints = new();
    private LazyRenderTargetProvider _reflectionRT = new(RenderTargetParameters.DownsizedFunc(GetWaterTargetSize, 2));
    private LazyRenderTargetProvider _waterTextureRT = new(RenderTargetParameters.DownsizedFunc(GetWaterTargetSize, 2));
    private LazyRenderTargetProvider _waterTextureRTSwap = new(RenderTargetParameters.DownsizedFunc(GetWaterTargetSize, 2));

    private LazyRenderTargetProvider _waterTextureRTOutput = new(RenderTargetParameters.DownsizedFunc(GetWaterTargetSize, 1));
    private LazyRenderTargetProvider _waterLightMapRT = new(RenderTargetParameters.DownsizedFunc(GetWaterTargetSize, 1));

    private LazyRenderTargetProvider _waterHeightMapRT = new(RenderTargetParameters.DownsizedFunc(GetWaterTargetSize, 1));

    private LazyRenderTargetProvider _waterReflectionHeightMapRT = new(RenderTargetParameters.DownsizedFunc(GetWaterTargetSize, 1));

    private LazyRenderTargetProvider _waterEdgeShadingRT = new(() =>
    {
        RenderTargetParameters p = RenderTargetParameters.DefaultScreenTarget;
        p.Width = Main.instance.tileTarget.Width;
        p.Height = Main.instance.tileTarget.Height;
        p.SurfaceFormat = SurfaceFormat.Alpha8;
        return p;
    });

    private PixelWaterStyle[] _pixelWaterStyles;
    private PixelWaterStyle _activePixelWaterStyle;
    private PixelWater _pixelWater;
    private PixelWaterStyleComparer _pixelWaterComparer;

    private List<HeightDraw> _heightsToDraw = new();
    private List<Rectangle> _gradientRects = new();

    private float _time;
    Effect _waterEffect => AssetReferences.Assets.Effects.MoonWaters.Asset.Value;
    private Rectangle _drawLocation;
    private Texture2D _perlinNoise => AssetReferences.Assets.NoiseTextures.PerlinNoise.Asset.Value;
    private Texture2D _waterNoise1 => AssetReferences.Assets.NoiseTextures.WaterNoise1.Asset.Value;
    //This will give us a cool pixelation effect
    public int DownSamples => 2;
    public Vector2 Tiling => new Vector2(1.5f, 1.5f) * 0.75f;
    public float waterAlpha;
    public override void Load()
    {
        IL_Main.DoDraw += DrawOverWaterTarget;
        On_Main.DrawDust += CopyScreenTarget;
        On_Main.RenderWater += RenderCoolWaters;
    }
    void DrawPixelated(SpriteBatch sb, Vector2 sp)
    {
        sb.EndOut(out var oldParameters);
        var output = _waterLightMapRT;//DrawWaterSurfaceBlur();

        sb.Begin(oldParameters);
        sb.Draw(output, Main.sceneWaterPos - Main.screenPosition, Color.White);
    }

    public RenderTarget2D DrawWaterSurfaceBlur()
    {
        using var rt1 = RT.Context(RenderTargets.WaterTarget);
        using var rt2 = RT.Context(RenderTargets.WaterTarget);
        using var maskRT = RT.Context(RenderTargets.WaterTarget);

        var spriteBatch = Main.spriteBatch;
        using(RT.Clear(maskRT, Color.Transparent))
        {
            spriteBatch.Begin();
            spriteBatch.Draw(Main.instance.tileTarget, Main.sceneTilePos - Main.screenPosition + new Vector2(Main.offScreenRange), Color.White);
            spriteBatch.End();
        }

        DrawWaterSurfaceLines(rt1.Target);
        ApplyGradientBlur(rt1.Target, rt2.Target, maskRT.Target);
        return rt1.Target;
    }


    public void DrawWaterSurfaceLines(RenderTarget2D target1)
    {
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WaterSurfaceLine.Asset);
        var spriteBatch = Main.spriteBatch;
        //Main.NewText(_surfaceLiquidPointsLength);
        using (RT.Clear(target1, Color.Transparent))
        {
            spriteBatch.Begin();
            for(var i = 0; i < _surfaceLiquidPointsLength; i++)
            {
                ref var pos = ref _surfaceLiquidPointsBuffer[i];
                var pos2 = new Vector2(pos.X, pos.Y);
                pos2.X += 8;
                pos2.Y += 8;
                pos2 += new Vector2(Main.offScreenRange);
                var size = pos.Z;
                drawer.worldPosition = pos2;
                drawer.color = Color.White * pos.Z;
                spriteBatch.Draw(drawer);
            }
            spriteBatch.End();
        }
    }

    public void ApplyGradientBlur(RenderTarget2D target, RenderTarget2D maskTarget)
    {


    }

    public void ApplyGradientBlur(RenderTarget2D target1, RenderTarget2D target2, RenderTarget2D maskTarget)
    {
        //TODO:
        //The issue is this is not batched, it's doing 64 texture swaps for this effect every time the water renders
        //The optimize this there's a few ideas I have
        //A: Batch the texture swapping by swapping between two source rectangles on the same render target, the blur shader just outputs the next line since it's overlapping itself
        //B: Split the work across multiple frames, so we store 1 extra render target for the active water gradient, it then schedules how many blurs it wants, and it does a few each frame. After it reaches 0, it outputs to another render target and it renders that until it gets the next frame.
      
        var pass = AssetReferences.Assets.Effects.Generic.WaterGradientBlur.CreatePixelPass();
        pass.Parameters.tileSampler = new HlslSampler2D()
        {
            Texture = maskTarget,
            Sampler = SamplerState.PointClamp
        };
        pass.Parameters.texelSize = target1.GetTexelSize() * 4;
        pass.Apply();
        var loops = 64;
        var src = target1;
        var dst = target2;
        var spriteBatch = Main.spriteBatch;
        var alpha = 0.97F;
        for(var n = 0; n < loops; n++)
        {
            using(RT.Clear(dst, Color.Transparent))
            {
                var parameters = SpritebatchParams.InWorldAndZoomed() with { matrix = Matrix.Identity, effect = pass.Shader };
                spriteBatch.Begin(parameters);
                spriteBatch.Draw(src, Vector2.Zero, Color.White * alpha);
                spriteBatch.End();
            }

            var temp = src;
            src = dst;
            dst = temp;
        }
    }

    private void DrawOverWaterTarget(ILContext il)
    {
        try
        {

            ILCursor c = new ILCursor(il);

            if (c.TryGotoNext(
                MoveType.After,
                i => i.MatchCall<Main>($"{nameof(Main.DrawWires)}")
            ))
            {
                if (c.TryGotoNext(
                    MoveType.After,
                    i => i.MatchCallvirt<SpriteBatch>($"{nameof(SpriteBatch.Draw)}")
                ))
                {
                    c.EmitDelegate(NewDraw);
                }
            }


        }
        catch (Exception)
        {
            MonoModHooks.DumpIL(ModContent.GetInstance<Stellamod>(), il);
        }
    }

    Color YellowOutline => new Color(255, 169, 23).Darken(0.1f);
    void DrawLavaParticles(SpriteBatch sb, Vector2 sp)
    {
        sb.EndOut(out var oldParameters);

        using var particleTarget = RT.Context(RenderTargets.ScreenTarget);
        RenderWaterParticles(sb, particleTarget.Target, LavaMetaballRenderer.metaballs);


        sb.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
            null, Main.Transform);
        sb.Draw(particleTarget, Vector2.Zero, Color.White);
        sb.Draw(particleTarget, Vector2.Zero, Color.White);
        sb.End();

        var outliner = AssetReferences.Assets.Effects.Generic.OutlineOnly.CreatePixelPass();
        outliner.Parameters.texelSize = particleTarget.Target.GetTexelSize();
        outliner.Apply();

        sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
        outliner.Shader, Main.Transform);
        sb.Draw(particleTarget, Vector2.Zero, YellowOutline);
        sb.End();

        sb.Begin(oldParameters);
    }

    void DrawLavaParticlesFront(SpriteBatch sb, Vector2 sp)
    {
        sb.EndOut(out var oldParameters);

        using var particleTarget = RT.Context(RenderTargets.ScreenTarget);
        RenderWaterParticles(sb, particleTarget.Target, LavaMetaballRenderer.metaballsFront);


        sb.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
null, Main.Transform);
        sb.Draw(particleTarget, Vector2.Zero, Color.White);
        sb.Draw(particleTarget, Vector2.Zero, Color.White);
        sb.End();

        var outliner = AssetReferences.Assets.Effects.Generic.OutlineOnly.CreatePixelPass();
        outliner.Parameters.texelSize = particleTarget.Target.GetTexelSize();
        outliner.Apply();

        sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
outliner.Shader, Main.Transform);
        sb.Draw(particleTarget, Vector2.Zero, YellowOutline);
        sb.End();

        sb.Begin(oldParameters);
    }

    void DrawTest(SpriteBatch sb, Vector2 sp)
    {
        sb.Draw(_waterReflectionHeightMapRT, Vector2.Zero, Color.White);
    }

    void NewDraw()
    {
        if (!LunarVeilClientConfig.Instance.LiquidsToggle)
            return;
        if (_waterEffect == null)
            return;
        //PixelationManager.QueueSpritebatchDrawAction(DrawPixelated, DrawLayer.OverWater);
       
        var sb = Main.spriteBatch;
        Vector2 pos = Main.sceneWaterPos - Main.screenPosition;
        sb.EndOut(out var oldParameters);


        //TODO: reduce render target switching where possible.
        //TODO: render out a linear gradient for reflections, using the other gradient is bleh. Since we're gonna have to do this, we should make a super optimized way to do it
        //The best way to render out that gradient is to draw a single quad for each pillar. Currently we're drawing multiple lol

        using var screenTargetOne = RT.Context(RenderTargets.ScreenTarget);
        using var reflectionHeightTarget = RT.Context(RenderTargets.ScreenTarget);
        using var screenTargetTwo = RT.Context(RenderTargets.ScreenTarget);
        using var coolAssWaterTarget = RT.Context(RenderTargets.WaterTarget);
        if (LavaMetaballRenderer.metaballs.Count > 0)
        {
            PixelationManager.QueueSpritebatchDrawAction(DrawLavaParticles, DrawLayer.BehindTiles);
        }
        if (LavaMetaballRenderer.metaballsFront.Count > 0)
        {
            PixelationManager.QueueSpritebatchDrawAction(DrawLavaParticlesFront, DrawLayer.OverNPCs);
        }

        //    using var o = RT.Context(RenderTargets.ScreenTarget);
        using (RT.Clear(screenTargetOne, Color.Transparent))
        {
            sb.Begin();
            sb.Draw(_reflectionRT, -new Vector2(Main.offScreenRange), null, Color.White * _pixelWater.reflectionAlpha, 0, Vector2.Zero, new Vector2(2f, 2f), SpriteEffects.None, 0);
            sb.End();
        }


        using (RT.Clear(reflectionHeightTarget, Color.Transparent))
        {
            var pass = AssetReferences.Assets.Effects.MaskA.CreatePixelPass();
            pass.Parameters.maskTexture = Main.waterTarget;
            pass.Apply();
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, pass.Shader);
            sb.Draw(_waterReflectionHeightMapRT, Main.sceneWaterPos - Main.screenPosition, Color.White);
            sb.End();
        }

        using (RT.Clear(screenTargetTwo, Color.Transparent))
        {
            DrawReflection(sb, screenTargetOne.Target, reflectionHeightTarget.Target);

        }

        _waterEffect.Parameters["HeightMapTexture"].SetValue(_waterHeightMapRT);

        //Posterization needs to happen after the reflection gets drawn.
        //It should be the last thing that happens

        using (RT.Clear(coolAssWaterTarget, Color.Transparent))
        {
            UpscaleCoolAssTarget(_waterTextureRTSwap, sb);
    
        }

        using (RT.Clear(screenTargetOne, Color.Transparent))
        {
            if (_pixelWater.starryShimmer)
            {
                //      Main.NewText("yuh");

                var pass = AssetReferences.Assets.Effects.StarryShimmerCombine.CreateP0();
                pass.Parameters.NormalNoiseSampler = new HlslSampler2D()
                {
                    Texture = coolAssWaterTarget,
                    Sampler = SamplerState.LinearWrap
                };
                pass.Parameters.HeightMapSampler = new HlslSampler2D()
                {
                    Texture = _waterHeightMapRT,
                    Sampler = SamplerState.LinearWrap
                };
                pass.Parameters.Time = Main.GlobalTimeWrappedHourly;
                pass.Parameters.outlineColor = new Color(255, 0, 0).ToVector4();
                pass.Parameters.outlineTexelSize = Main.waterTarget.GetTexelSize() * 2;
                pass.Apply();
                sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
                    pass.Shader);

                var drawColor = Color.White;
                sb.Draw(Main.waterTarget, pos, drawColor * waterAlpha);

                sb.End();
            }
            else if (_pixelWater.affectsLava)
            {
                //      Main.NewText("yuh");

                SuperLavaShader lavaShader = ShaderContent.GetInstance<SuperLavaShader>();
                lavaShader.NormalNoiseTexture = coolAssWaterTarget;
                lavaShader.HeightMap = _waterHeightMapRT;
                lavaShader.OutlineColor = new Color(255, 169, 23);
                lavaShader.OutlineTexelSize = Main.waterTarget;
                lavaShader.Effect.CurrentTechnique = lavaShader.Effect.Techniques["Combine"];
                sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
                    lavaShader.Effect);

                var drawColor = Color.White;
                sb.Draw(Main.waterTarget, pos, drawColor * waterAlpha);
                sb.End();
            }
            else
            {
                if (_pixelWater.Palette != null)
                {
                    if (_pixelWater.glossy)
                    {
                        _waterEffect.CurrentTechnique = _waterEffect.Techniques["CombinePaletteRTGlossyDrawing"];
                    }
                    else
                    {
                        _waterEffect.CurrentTechnique = _waterEffect.Techniques["CombinePaletteRTDrawing"];
                    }
                 
                    _waterEffect.Parameters["ColorSpectrumTexture"].SetValue(_pixelWater.Palette.ColorAtlas);
                    _waterEffect.Parameters["EdgeTexture"].SetValue(_waterEdgeShadingRT);
                }
                else
                {
                    _waterEffect.CurrentTechnique = _waterEffect.Techniques["CombineRTDrawing"];
                }

                _waterEffect.Parameters["WaterTexture"].SetValue(coolAssWaterTarget);

                sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
                    _waterEffect);
                sb.Draw(Main.waterTarget, pos, Color.White * waterAlpha);

                Color c = Color.White * 0.43f;
                c.A = 0;
                sb.Draw(Main.waterTarget, pos, c * waterAlpha);
                sb.End();

            }


            if (!_pixelWater.noReflection)
            {

                sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null);
                sb.Draw(screenTargetTwo, Vector2.Zero, Color.White);
                sb.End();
            }

        }

        using (RT.Clear(screenTargetTwo, Color.Transparent))
        {
            //Finally draw to the screen posterized
            _drawLocation = new Rectangle(0, 0, _waterHeightMapRT.Width, _waterHeightMapRT.Height);

            _waterEffect.CurrentTechnique = _waterEffect.Techniques["PosterizeDrawing"];
            _waterEffect.Parameters["levels"].SetValue(_pixelWater.levels);
            sb.Begin(oldParameters with { effect = _waterEffect, matrix = Matrix.Identity });
            sb.Draw(screenTargetOne, Vector2.Zero, null, Color.White * 1f);
            sb.End();

            if (!_pixelWater.noLighting)
            {
                _waterEffect.CurrentTechnique = _waterEffect.Techniques["BlurDrawing"];
                sb.Begin(SpriteSortMode.Deferred, CustomBlendStates.Multiply, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, _waterEffect);
                sb.Draw(_waterLightMapRT, Main.sceneWaterPos - Main.screenPosition, null, Color.White * 1);
                sb.End();
            }

        }



        sb.Begin(oldParameters);
        sb.Draw(screenTargetTwo, Vector2.Zero, null, Color.White * 1f);
    }

    private void RenderCoolWaters(On_Main.orig_RenderWater orig, Main self)
    {
        orig(self);
        RenderFancyWaters();
        if (!Main.LocalPlayer.ZoneAbyss && !Main.LocalPlayer.ZoneNormalUnderground)
            return;
        RenderIntoEdgeShadeMap();
    }

    public override void Unload()
    {
        base.Unload();
        _pixelWaterStyles = null;
        _heightsToDraw.Clear();
        _gradientRects.Clear();
    }
    public override void ClearWorld()
    {
        base.ClearWorld();
        _waterSurfacePointLightMap = new(252, 8, Main.maxTilesX, Main.maxTilesY);
    }


    public void RenderWaterParticles(SpriteBatch sb, RenderTarget2D waterParticleTarget, IList<Vector3> metaballList)
    {
        /*
        void DrawBlueWaterParticles()
        {
            var pass = AssetReferences.Assets.Effects.MoonWaterParticles.CreateP0();
            Vector2 texelSize = waterParticleTarget.GetTexelSize();
            Vector2 screenoffset = Main.screenPosition * texelSize;
            screenoffset *= (1f / 1f);
            pass.Parameters.screenOffset = screenoffset;
            pass.Parameters.tiling = Vector2.One * 2 * Tiling * _pixelWater.TilingMultiplier;
            pass.Parameters.time = _time;
            pass.Parameters.levels = 18;
            pass.Parameters.distortion = 0.025f;
            pass.Parameters.startGradient = _pixelWater.StartGradientColor.ToVector3();
            pass.Parameters.endGradient = _pixelWater.EndGradientColor.ToVector3();
            pass.Parameters.causticsColor = _pixelWater.CausticsColor.ToVector4();
            pass.Parameters.HeightMapTexture = _waterHeightMapRT;
            pass.Parameters.brightenNoiseTexture = _pixelWater.NoiseTexture.Value;
            pass.Parameters.causticsNoiseTexture = _pixelWater.CausticsTexture.Value;
            pass.Parameters.foamNoiseTexture = _perlinNoise;
            pass.Parameters.foamLava = _pixelWater.affectsLava ? 0 : 1;
            pass.Apply();

            using var backWaterTarget = RT.Context(RenderTargets.ScreenTarget);
            using var metaballs = RT.Context(RenderTargets.ScreenTarget);
            MetaballRenderer.PrepareMetaballContent(metaballs, LavaMetaballRenderer.metaballs);

            using (RT.Clear(backWaterTarget, Color.LightSeaGreen))
            {
                //Draw the base texture
                sb.Begin(SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    SamplerState.AnisotropicClamp,
                    DepthStencilState.None,
                    RasterizerState.CullNone,
                    pass.Shader);

                Color baseColor = _pixelWater.BackgroundColor * 0.75f;
                if (!_pixelWater.ignoreSkyColor)
                {
                    baseColor = baseColor.MultiplyRGB(Main.ColorOfTheSkies);
                }
                sb.Draw(_waterNoise1, new Rectangle(0, 0, waterParticleTarget.Width, waterParticleTarget.Height), null, baseColor);
                sb.End();
            }
            using (RT.Clear(waterParticleTarget, Color.Transparent))
            {
                var maskCombine = AssetReferences.Assets.Effects.MaskA.CreatePixelPass();
                maskCombine.Parameters.maskTexture = metaballs;
                maskCombine.Apply();
                sb.Begin(SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    SamplerState.AnisotropicClamp,
                    DepthStencilState.None,
                    RasterizerState.CullNone,
                    maskCombine.Shader);

                sb.Draw(backWaterTarget, Vector2.Zero, Color.Aqua * 0.75F);
                sb.End();
            }
        }
        */
        void DrawLavaParticles()
        {
            var pass = AssetReferences.Assets.Effects.SuperLavaParticles.CreateP0();
            Vector2 texelSize = waterParticleTarget.GetTexelSize();
            Vector2 screenoffset = Main.screenPosition * texelSize;
            screenoffset *= (1f / 1f);
            pass.Parameters.ScreenOffset = screenoffset;
            pass.Parameters.Tiling = Vector2.One;
            pass.Parameters.Time = Main.GlobalTimeWrappedHourly * 3.5f;
            pass.Parameters.Distortion = 0.0125f;
            pass.Parameters.StartGradient = _pixelWater.StartGradientColor.ToVector3();
            pass.Parameters.EndGradient = _pixelWater.EndGradientColor.ToVector3();
            pass.Parameters.HeightMapTexture = _waterHeightMapRT;
            pass.Parameters.Quantize = 9;
            pass.Parameters.RockTexture = AssetManager.LoadBackground("LavaRocks").Value;
           // pass.Parameters.GlowMap = ModContent.Request<Texture2D>("Stellamod/Assets/NoiseTextures/Clouds6").Value;

            pass.Parameters.NormalDistortionStrength = 0.25f;
            pass.Parameters.NormalNoiseTexture = _pixelWater.NoiseTexture.Value;
            pass.Parameters.InnerColor = Color.Lerp(Color.Yellow, Color.Red, 0.5f).ToVector3();
            pass.Parameters.BloomColor = Color.Red.ToVector3();
            pass.Apply();

            using var backWaterTarget = RT.Context(RenderTargets.ScreenTarget);
            using var metaballs = RT.Context(RenderTargets.ScreenTarget);
            MetaballRenderer.PrepareMetaballContent(metaballs, metaballList);

            using (RT.Clear(backWaterTarget, Color.DarkGoldenrod))
            {
                //Draw the base texture
                sb.Begin(SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    SamplerState.AnisotropicClamp,
                    DepthStencilState.None,
                    RasterizerState.CullNone,
                    pass.Shader);

                Color drawColor = _pixelWater.BackgroundColor * 1f;
                if (!_pixelWater.ignoreSkyColor)
                {
                    drawColor = drawColor.MultiplyRGB(Main.ColorOfTheSkies);
                }
                sb.Draw(_pixelWater.CausticsTexture.Value, new Rectangle(0, 0, waterParticleTarget.Width, waterParticleTarget.Height), null, drawColor);
                sb.End();
            }
            using (RT.Clear(waterParticleTarget, Color.Transparent))
            {
                var maskCombine = AssetReferences.Assets.Effects.LavaParticleMerge.CreateP0();
                maskCombine.Parameters.maskTexture = metaballs;
                maskCombine.Parameters.width = backWaterTarget.Width / 2;
                maskCombine.Parameters.height = backWaterTarget.Height / 2;
                maskCombine.Apply();
                sb.Begin(SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    SamplerState.AnisotropicClamp,
                    DepthStencilState.None,
                    RasterizerState.CullNone,
                    maskCombine.Shader);

                sb.Draw(backWaterTarget, Vector2.Zero, Color.White );
                sb.End();
            }


        }
        DrawLavaParticles();
    //    DrawBlueWaterParticles();
    }

    public override void OnModLoad()
    {
        base.OnModLoad();
        //Get all of our available pixel water styles and sort them
        _pixelWater = new PixelWater();
        _pixelWaterStyles = ModContent.GetContent<PixelWaterStyle>().ToArray();
    }


    public RenderTarget2D GetReflectionRenderTarget()
    {
        return _reflectionRT;
    }

    private PixelWaterStyle GetActivePixelWaterStyle()
    {
        for (int i = 0; i < _pixelWaterStyles.Length; i++)
        {
            PixelWaterStyle pixelWaterStyle = _pixelWaterStyles[i];
            if (pixelWaterStyle.IsActive(Main.LocalPlayer))
                return pixelWaterStyle;
        }

        //This will never happen since the default water is always true, lol.
        return _pixelWaterStyles[0];
    }

    private void CopyScreenTarget(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        if (_reflectionRT == null)
            return;
        if (Main.gameMenu)
            return;




        SpriteBatch spriteBatch = Main.spriteBatch;

        //Copy the current screen target for reflections
        //If we do this after the water renders we get an infinite reflection loops lmao that's bad.
        GraphicsDevice graphicsDevice = Main.graphics.GraphicsDevice;
        graphicsDevice.SetRenderTarget(Main.screenTargetSwap);
        graphicsDevice.Clear(Color.Black);
        spriteBatch.Begin();
        spriteBatch.Draw(Main.screenTarget, Vector2.Zero, null, Color.White);
        spriteBatch.End();

        graphicsDevice.SetRenderTarget(_reflectionRT);
        graphicsDevice.Clear(Color.Black);

        spriteBatch.Begin();
        spriteBatch.Draw(Main.screenTarget, Vector2.Zero + new Vector2(Main.offScreenRange) / 2f, null, Color.White, 0, Vector2.Zero, 1f / DownSamples, SpriteEffects.None, 0f);
        spriteBatch.End();

        //Draw the current render back so no data is loss
        graphicsDevice.SetRenderTarget(Main.screenTarget);
        graphicsDevice.Clear(Color.Black);
        spriteBatch.Begin();
        spriteBatch.Draw(Main.screenTargetSwap, Vector2.Zero, Color.White);
        spriteBatch.End();
    }


    private void CalculateEdgePoints()
    {
        _edgeWaterPoints.Clear();
        (Point topLeft, Point bottomRight) = TileUtilities.CameraTileBounds(382, inside: 2);
        for (int x = topLeft.X; x < bottomRight.X; x++)
        {
            for (int y = topLeft.Y; y < bottomRight.Y; y++)
            {
                Tile tile = Main.tile[x, y];
                if (!tile.HasTile && tile.LiquidAmount > 0)
                {
                    Tile tileLeft = Main.tile[x - 1, y];
                    Tile tileRight = Main.tile[x + 1, y];
                    Tile tileBottom = Main.tile[x, y + 1];

                    if (tileLeft.HasTile && Main.tileSolid[tileLeft.TileType])
                    {
                        _edgeWaterPoints.Add(new Point(x - 1, y));
                    }

                    if (tileRight.HasTile && Main.tileSolid[tileRight.TileType])
                    {
                        _edgeWaterPoints.Add(new Point(x + 1, y));
                    }

                    if (tileBottom.HasTile && Main.tileSolid[tileBottom.TileType])
                    {
                        _edgeWaterPoints.Add(new Point(x, y + 1));
                    }
                }
            }
        }
    }

    private void RenderIntoEdgeShadeMap()
    {
        _renderEdgeCountdown--;
        if (_renderEdgeCountdown <= 0)
        {
            CalculateEdgePoints();
            _renderEdgeCountdown = 5;
        }

        SpriteBatch spriteBatch = Main.spriteBatch;
        GraphicsDevice graphicsDevice = spriteBatch.GraphicsDevice;
        graphicsDevice.SetRenderTarget(_waterEdgeShadingRT);
        graphicsDevice.Clear(Color.Transparent);

        spriteBatch.Begin();
        SpritebatchDrawer glowDrawer = SpritebatchDrawer.FromTextureGetLightingColor(
            AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset, Vector2.Zero);
        glowDrawer.scale *= 0.2f;
        glowDrawer.color = Color.White * 0.13f;
        glowDrawer.color.A = 0;
        foreach (Point edgeWaterPoint in _edgeWaterPoints)
        {
            Vector2 pos = edgeWaterPoint.ToWorldCoordinates();
            pos += new Vector2(Main.offScreenRange);
            glowDrawer.worldPosition = pos;
            spriteBatch.Draw(glowDrawer);
        }
        spriteBatch.End();
        graphicsDevice.SetRenderTarget(null);
    }


    public override void PostUpdateTime()
    {
        base.PostUpdateTime();
        _time += 0.0025f;
        float targetWaterAlpha = 1f;
        if (Main.LocalPlayer.ZoneDeepBelowCoralways)
            targetWaterAlpha = 0.1f;
        else if (Main.LocalPlayer.ZoneHarmonicCoralways)
            targetWaterAlpha = 0.2f;
        else if (Main.LocalPlayer.ZoneWonder)
            targetWaterAlpha = 0.95f;
        else if (Main.LocalPlayer.ZoneNormalUnderground)
        {
            targetWaterAlpha = 0.4f;
        }
            
        waterAlpha = MathHelper.Lerp(waterAlpha, targetWaterAlpha, 0.1f);
    }


    int _renderCountdown;
    int _renderEdgeCountdown;
    void RenderFancyWaters()
    {
        if (!LunarVeilClientConfig.Instance.LiquidsToggle)
            return;
        if (Main.gameMenu)
            return;
        if (!Lighting.UsingNewLighting)
            return;
        _renderCountdown--;
        //V1 Gradientizing
        void V1HeightGradient()
        {
            if (_renderCountdown <= 0)
            {
                CalculateHeightsToDraw();
                _renderCountdown = 3;
            }
            RenderIntoHeightMapTarget();
         //         RenderIntoReflectionHeightMap();
        }

        void V2HeightGradient()
        {
            //_waterSurfacePointLightMap = new();
            if (_renderCountdown <= 0)
            {

                WaterSurfaceScanner.Scan(TileUtilities.CameraTileRectangle(384), ref _surfaceLiquidPointsBuffer, ref _surfaceLiquidPointsLength);
                _waterSurfacePointLightMap.SetCastSize(_pixelWater.lightRadius);
                _waterSurfacePointLightMap.ApplyWaterSurfacePoints(_surfaceLiquidPointsBuffer, _surfaceLiquidPointsLength);
                _renderCountdown = 3;
                CalculateGradientVertices();
            }

            RenderIntoHeightMapTargetV2();
            RenderIntoReflectionHeightMap();
        }
        void V3HeightGradient()
        {
            //_waterSurfacePointLightMap = new();
            if (_renderCountdown <= 0)
            {

                WaterSurfaceScanner.Scan(TileUtilities.CameraTileRectangle(384), ref _surfaceLiquidPointsBuffer, ref _surfaceLiquidPointsLength);
                _waterSurfacePointLightMap.SetCastSize(_pixelWater.lightRadius);
                _waterSurfacePointLightMap.ApplyWaterSurfacePoints(_surfaceLiquidPointsBuffer, _surfaceLiquidPointsLength);
                _renderCountdown = 3;
                CalculateGradientVertices();
            }

            RenderIntoHeightMapTargetV3();
            RenderIntoReflectionHeightMap();
        }
        //V2 Gradientizing
        if (Main.LocalPlayer.ZoneNormalUnderground)
        {
            V3HeightGradient();
        }
        else if (Main.LocalPlayer.ZoneAbyss || _pixelWater.affectsLava || _pixelWater.starryShimmer)
        {
            V2HeightGradient();
        }
        else
            V1HeightGradient();
        RenderIntoWaterTextureTarget();
    }



    private void ApplyScreenOffset(float scale)
    {
        //Apply an offset so the texture doesn't move when you're moving
        //This will wrap inside the shader
        Vector2 texelSize = Vector2.One / new Vector2(_drawLocation.Width, _drawLocation.Height);
        Vector2 screenoffset = Main.screenPosition * texelSize;
        screenoffset *= (1f / scale);
        _waterEffect.Parameters["screenOffset"].SetValue(screenoffset);
    }

    private Vector2 CalculateScreenOffset(float scale)
    {
        Vector2 texelSize = Vector2.One / new Vector2(_drawLocation.Width, _drawLocation.Height);
        Vector2 screenoffset = Main.screenPosition * texelSize;
        screenoffset *= (1f / scale);
        return screenoffset;
    }
    private void DrawWaterBase(SpriteBatch spriteBatch)
    {
        GraphicsDevice graphicsDevice = spriteBatch.GraphicsDevice;
        if (_pixelWater.starryShimmer)
        {
            var pass = AssetReferences.Assets.Effects.StarryShimmer.CreateP0();
            pass.Parameters.ScreenOffset = CalculateScreenOffset(scale: 2f);
            pass.Parameters.Tiling = Vector2.One * 2 * Tiling * _pixelWater.TilingMultiplier;
            pass.Parameters.Time = Main.GlobalTimeWrappedHourly * 0.8f;
            pass.Parameters.Quantize = 9;
            pass.Parameters.Distortion = 0.05f;
            pass.Parameters.StartGradient = _pixelWater.StartGradientColor.ToVector3();
            pass.Parameters.EndGradient = _pixelWater.EndGradientColor.ToVector3();
            pass.Parameters.NormalDistortionStrength = 0.25f;
            pass.Parameters.NormalNoiseSampler = new HlslSampler2D()
            {
                Texture = _pixelWater.NoiseTexture.Value,
                Sampler = SamplerState.LinearWrap
            };
            pass.Parameters.NoiseTextureSampler = new HlslSampler2D()
            {
                Texture =  AssetReferences.Assets.NoiseTextures.StarNoise2.Asset.Value,
                Sampler = SamplerState.LinearWrap
            };
            pass.Parameters.InnerColor = Color.Pink.ToVector3();
            pass.Parameters.BloomColor = Color.DarkBlue.ToVector3();
            pass.Parameters.HeightMapSampler = new HlslSampler2D()
            {
                Texture = _waterHeightMapRT,
                Sampler = SamplerState.LinearWrap
            };
            pass.Apply();

            using (RT.Clear(_waterTextureRTSwap, Color.DarkViolet))
            {

                //Draw the base texture
                spriteBatch.Begin(SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    SamplerState.AnisotropicClamp,
                    DepthStencilState.None,
                    RasterizerState.CullNone,
                    pass.Shader);

                Color drawColor = _pixelWater.BackgroundColor * 0.8f;
                if (!_pixelWater.ignoreSkyColor)
                {
                    drawColor = drawColor.MultiplyRGB(Main.ColorOfTheSkies);
                }
                spriteBatch.Draw(_pixelWater.CausticsTexture.Value, _drawLocation, null, drawColor);
                spriteBatch.End();

                spriteBatch.Begin(SpriteSortMode.Deferred,
                    BlendState.Additive,
                    SamplerState.AnisotropicClamp,
                    DepthStencilState.None,
                    RasterizerState.CullNone,
                    null);

                PS.StarryShimmerRiverStars.Draw(spriteBatch, Main.screenPosition);
                spriteBatch.End();
            }
            return;
        }
        if (_pixelWater.affectsLava)
        {
            SuperLavaShader lavaShader = ShaderContent.GetInstance<SuperLavaShader>();
            lavaShader.ScreenOffset = CalculateScreenOffset(scale: 2f);
            lavaShader.Tiling = Vector2.One * 2 * Tiling * _pixelWater.TilingMultiplier;
            lavaShader.Time = Main.GlobalTimeWrappedHourly * 0.8f;
            lavaShader.Quantize = 9;
            lavaShader.Distortion = 0.05f;
            lavaShader.StartGradient = _pixelWater.StartGradientColor;
            lavaShader.EndGradient = _pixelWater.EndGradientColor;
            lavaShader.NormalDistortionStrength = 0.25f;
            lavaShader.NormalNoiseTexture = _pixelWater.NoiseTexture.Value;
            lavaShader.InnerColor = Color.Lerp(Color.Yellow, Color.Red, 0.5f);
            lavaShader.BloomColor = Color.Red;
            lavaShader.RockTexture = AssetManager.LoadBackground("LavaRocks").Value;
            lavaShader.GlowMap = ModContent.Request<Texture2D>("Stellamod/Assets/NoiseTextures/Clouds6").Value;
            lavaShader.HeightMap = _waterHeightMapRT;
            lavaShader.Effect.CurrentTechnique = lavaShader.Effect.Techniques["SpriteDrawing"];
            using (RT.Clear(_waterTextureRTSwap, Color.DarkGoldenrod))
            {

                //Draw the base texture
                spriteBatch.Begin(SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    SamplerState.AnisotropicClamp,
                    DepthStencilState.None,
                    RasterizerState.CullNone,
                    lavaShader.Effect);

                Color drawColor = _pixelWater.BackgroundColor * 0.8f;
                if (!_pixelWater.ignoreSkyColor)
                {
                    drawColor = drawColor.MultiplyRGB(Main.ColorOfTheSkies);
                }
                spriteBatch.Draw(_pixelWater.CausticsTexture.Value, _drawLocation, null, drawColor);
                spriteBatch.End();
            }
            return;
        }

        _waterEffect.CurrentTechnique = _waterEffect.Techniques["SpriteDrawing"];
        _waterEffect.Parameters["tiling"].SetValue(Vector2.One * 2 * Tiling * _pixelWater.TilingMultiplier);
        _waterEffect.Parameters["time"].SetValue(_time);
        _waterEffect.Parameters["levels"].SetValue(18);
        _waterEffect.Parameters["distortion"].SetValue(0.05f);
        _waterEffect.Parameters["startGradient"].SetValue(_pixelWater.StartGradientColor.ToVector3());
        _waterEffect.Parameters["endGradient"].SetValue(_pixelWater.EndGradientColor.ToVector3());
        _waterEffect.Parameters["causticsColor"].SetValue(_pixelWater.CausticsColor.ToVector4());
        _waterEffect.Parameters["HeightMapTexture"].SetValue(_waterHeightMapRT);

        _waterEffect.Parameters["brightenNoiseTexture"].SetValue(_pixelWater.NoiseTexture.Value);
        _waterEffect.Parameters["causticsNoiseTexture"].SetValue(_pixelWater.CausticsTexture.Value);
        _waterEffect.Parameters["foamNoiseTexture"].SetValue(_perlinNoise);
        _waterEffect.Parameters["foamLava"].SetValue(_pixelWater.affectsLava ? 0 : 1);
        ApplyScreenOffset(scale: 2);
        Vector2 stretchScale = new Vector2(1, 0.5f);
        using(RT.Clear(_waterTextureRTSwap, Color.LightSeaGreen))
        {
            //Draw the base texture
            spriteBatch.Begin(SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.AnisotropicClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                _waterEffect);

            Color baseColor = _pixelWater.BackgroundColor * 0.75f;
            if (!_pixelWater.ignoreSkyColor)
            {
                baseColor = baseColor.MultiplyRGB(Main.ColorOfTheSkies);
            }
            spriteBatch.Draw(_waterNoise1, _drawLocation, null, baseColor);
            spriteBatch.End();
        }

    }
    private void DrawReflection(SpriteBatch spriteBatch, RenderTarget2D reflectionRT, RenderTarget2D heightMapRT)
    {
        float reflectionDistance = 300;
        Vector2 reflectionTexelSize = reflectionRT.GetTexelSize();


        _waterEffect.CurrentTechnique = _waterEffect.Techniques["ReflectionDrawing"];
        _waterEffect.Parameters["reflectionDistance"].SetValue(reflectionDistance);
        _waterEffect.Parameters["reflectionTexelSize"].SetValue(reflectionTexelSize);
        _waterEffect.Parameters["reflectionPower"].SetValue(4f);
        _waterEffect.Parameters["ReflectionHeightTexture"].SetValue(heightMapRT);


        _waterEffect.Parameters["time"].SetValue(_time * 2);
        _waterEffect.Parameters["distortion"].SetValue(0.005f);
        _waterEffect.Parameters["NoiseTexture"].SetValue(_pixelWater.CausticsTexture.Value);
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, _waterEffect);
        spriteBatch.Draw(reflectionRT, Vector2.Zero, Color.White);
        spriteBatch.End();
    }

    private void UpscaleCoolAssTarget(RenderTarget2D target, SpriteBatch spriteBatch)
    {
        _drawLocation = new Rectangle(0, 0, _waterHeightMapRT.Width, _waterHeightMapRT.Height);
        
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, null);
        spriteBatch.Draw(target, _drawLocation, null, Color.White * 1f);
        spriteBatch.End();
    }

    private void DrawPosterization(RenderTarget2D target, SpriteBatch spriteBatch)
    {
        _drawLocation = new Rectangle(0, 0, _waterHeightMapRT.Width, _waterHeightMapRT.Height);
        
        _waterEffect.CurrentTechnique = _waterEffect.Techniques["PosterizeDrawing"];
        _waterEffect.Parameters["levels"].SetValue(10);

        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, _waterEffect);
        spriteBatch.Draw(target, _drawLocation, null, Color.White * 1f);
        spriteBatch.End();

        if (!_pixelWater.noLighting)
        {
            _waterEffect.CurrentTechnique = _waterEffect.Techniques["BlurDrawing"];
            spriteBatch.Begin(SpriteSortMode.Deferred, CustomBlendStates.Multiply, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, _waterEffect);
            spriteBatch.Draw(_waterLightMapRT, _drawLocation, null, Color.White * 1);
            spriteBatch.End();
        }
    }

    private void DrawPosterization(SpriteBatch spriteBatch)
    {
        _drawLocation = new Rectangle(0, 0, _waterHeightMapRT.Width, _waterHeightMapRT.Height);

        _waterEffect.CurrentTechnique = _waterEffect.Techniques["PosterizeDrawing"];
        _waterEffect.Parameters["levels"].SetValue(10);

        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, _waterEffect);
        spriteBatch.Draw(_waterTextureRTSwap, _drawLocation, null, Color.White * 1f);
        spriteBatch.End();

        if (!_pixelWater.noLighting)
        {
            _waterEffect.CurrentTechnique = _waterEffect.Techniques["BlurDrawing"];
            spriteBatch.Begin(SpriteSortMode.Deferred, CustomBlendStates.Multiply, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, _waterEffect);
            spriteBatch.Draw(_waterLightMapRT, _drawLocation, null, Color.White * 1);
            spriteBatch.End();
        }
    }

    private void UpdatePixelWater()
    {
        _pixelWaterComparer ??= new PixelWaterStyleComparer();
        Array.Sort(_pixelWaterStyles, _pixelWaterComparer);
        _pixelWater.SetDefaults();
        _activePixelWaterStyle = GetActivePixelWaterStyle();
        _activePixelWaterStyle.ModifyPixelWater(ref _pixelWater);



    }

    private void RenderIntoWaterTextureTarget()
    {
        _drawLocation = new Rectangle(0, 0, _waterTextureRTSwap.Width, _waterTextureRTSwap.Height);
        SpriteBatch spriteBatch = Main.spriteBatch;

        UpdatePixelWater();
        DrawWaterBase(spriteBatch);
     //   DrawWaterSurfaceBlur();

    }

    private void CalculateHeightsToDraw()
    {
        TileDrawing tilesRenderer = Main.instance.TilesRenderer;
        Vector2 unscaledPosition = Main.Camera.UnscaledPosition;
        Vector2 vector = new Vector2(Main.offScreenRange, Main.offScreenRange);
        WaterHelpers.GetScreenDrawArea(tilesRenderer, unscaledPosition, vector, out int firstTileX, out int lastTileX, out int firstTileY, out int lastTileY);
        int maxGradientHeight = _pixelWater.maxHeight;
        _heightsToDraw.Clear();
        for (int i = firstTileY; i < lastTileY + 4; i++)
        {
            for (int j = firstTileX - 2; j < lastTileX + 2; j++)
            {
                Tile tile = Main.tile[j, i];
                Tile firstAboveTile = Main.tile[j, i - 1];
                if (tile == null)
                    continue;

                int height = 0;
                if (firstAboveTile.LiquidAmount > 0)
                {
                    height++;
                }

                if (tile.LiquidAmount > 0 || firstAboveTile.LiquidAmount > 0)
                {

                    //Move upward until we hit an air tile, so we know how deep this water tile is
                    if (Main.LocalPlayer.ZoneOverworldHeight)
                    {
                        while (height < maxGradientHeight)
                        {
                            Tile aboveTile = Main.tile[j, i - height];
                            if (aboveTile.LiquidAmount == 0 && !aboveTile.IsHalfBlock)
                            {
                                break;
                            }
                            height++;
                        }

                    }
                    else
                    {
                        Point waterSurface = VeilGen.FindSurfaceOfWater(new Point(j, i), 16);

                        while (height < maxGradientHeight)
                        {
                            Tile aboveTile = Main.tile[j, i - height];
                            if (aboveTile.LiquidAmount == 0 && !WorldGen.SolidTile(j, i - height) && !aboveTile.IsHalfBlock)
                            {
                                break;
                            }
                            height++;
                        }

                    }

                    HeightDraw heightDraw = new HeightDraw();
                    heightDraw.tilePoint = new Vector2(j, i).ToWorldCoordinates(0, 0);

                    //Calculate the height value between 0-1
                    float heightSmoothing = height / (float)maxGradientHeight;
                    heightDraw.height = 1f - heightSmoothing;
                    _heightsToDraw.Add(heightDraw);
                }
            }
        }
    }
    void DrawLavaballs(SpriteBatch spriteBatch)
    {
        using var rt = RT.Context(RenderTargets.ScreenTarget);
        MetaballRenderer.PrepareMetaballContent(rt, LavaMetaballRenderer.metaballs);
        spriteBatch.Begin();
        spriteBatch.Draw(rt, Vector2.Zero, Color.White * 0.4F);
        spriteBatch.End();
    }

    void RenderIntoHeightMapTargetV3()
    {
        //For soem reason we need to apply the tile offset afterwards and can't just do it on the original draw??
        //I'm so confused ngl
        //I'll look again at this later since it feels like an unnecessary render target use, wait,
        //Make we could just translate it after it projects?
        GraphicsDevice graphicsDevice = Main.graphics.GraphicsDevice;
        RenderTargetBinding[] binding = new RenderTargetBinding[]
        {
            new RenderTargetBinding(_waterHeightMapRT),
            new RenderTargetBinding(_waterLightMapRT)
        };


        var output = DrawWaterSurfaceBlur();
        var sb = Main.spriteBatch;
        using (RT.Clear(binding, Color.Transparent))
        {
            var pass = AssetReferences.Assets.Effects.Generic.SpriteWaterLight.CreatePixelPass();
            pass.Apply();
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, effect: pass.Shader);
            sb.Draw(output, Vector2.Zero, Color.White);
            sb.End();
        }
    }

    private void RenderIntoHeightMapTargetV2()
    {
        //For soem reason we need to apply the tile offset afterwards and can't just do it on the original draw??
        //I'm so confused ngl
        //I'll look again at this later since it feels like an unnecessary render target use, wait,
        //Make we could just translate it after it projects?
        GraphicsDevice graphicsDevice = Main.graphics.GraphicsDevice;
        RenderTargetBinding[] binding = new RenderTargetBinding[]
        {
            new RenderTargetBinding(_waterHeightMapRT),
            new RenderTargetBinding(_waterLightMapRT)
        };

        using (RT.Clear(binding, Color.Transparent))
        {
            var waterlightPass = AssetReferences.Assets.Effects.Generic.WaterLight.CreatePixelPass();
            Vector2 pos = -Main.screenPosition;
            pos += new Vector2(Main.offScreenRange);
            Vector3 offset = new Vector3(pos,0);
            waterlightPass.Parameters.transformMatrix = TrailDrawer.SpritebatchTransformMatrix(Main.spriteBatch, Matrix.CreateTranslation(offset));
            waterlightPass.Apply();

            graphicsDevice.RasterizerState = RasterizerState.CullNone;
            graphicsDevice.SamplerStates[0] = SamplerState.AnisotropicClamp;
            graphicsDevice.BlendState = CustomBlendStates.Max;
            graphicsDevice.DepthStencilState = DepthStencilState.None;
            _waterSurfacePointLightMap.Draw(graphicsDevice);
        }
    }

    void CalculateGradientVertices()
    {
        _reflectionGradientVertexCount = 0;
        for(var i = 0; i < _surfaceLiquidPointsLength; i++)
        {
            ref var worldPos = ref _surfaceLiquidPointsBuffer[i];
            //Moving tile per tile is prob the fastest
            var tilePoint = new Vector2(worldPos.X, worldPos.Y + 16).ToTileCoordinates();

            int height = 0;
            int maxGradientHeight = _pixelWater.maxHeight;

            var bottom = tilePoint.Y + maxGradientHeight;
            var diff = (Main.maxTilesY - bottom);
            if (diff < 0)
                maxGradientHeight += diff;
            while (height < maxGradientHeight)
            {
                var tile = Main.tile[tilePoint.X, tilePoint.Y];
                if (tile.LiquidAmount == 0 && !tile.IsHalfBlock)
                {
                    break;
                }

                height++;
                tilePoint.Y++;
            }


   
            //we should not have the bottom point
            var bottomCenter = tilePoint.ToWorldCoordinates();
            var ySize = bottomCenter.Y - worldPos.Y;

            var offset = 42;
            var tl = new VertexPositionColor(
                new Vector3(worldPos.X - offset, worldPos.Y, 0), Color.White);

            var tr = new VertexPositionColor(
                new Vector3(worldPos.X + offset, worldPos.Y, 0), Color.White);

            var bottomColor = Color.White * (1f - ((float)height / (float)maxGradientHeight));
            var bl = new VertexPositionColor(
                new Vector3(bottomCenter.X - offset, bottomCenter.Y, 0), bottomColor);

            var br = new VertexPositionColor(
                new Vector3(bottomCenter.X + offset, bottomCenter.Y, 0), bottomColor);


            /*
             * 
             *                 //0
                vertices[index++] = topLeft;

                //1
                vertices[index++] = bottomRight;

                //2
                vertices[index++] = topRight;

                //3
                vertices[index++] = bottomLeft;
             */
            _reflectionGradientVerticesBuffer[_reflectionGradientVertexCount++] = tl;
            _reflectionGradientVerticesBuffer[_reflectionGradientVertexCount++] = bl;
            _reflectionGradientVerticesBuffer[_reflectionGradientVertexCount++] = tr;
            _reflectionGradientVerticesBuffer[_reflectionGradientVertexCount++] = br;
        
        
 
        }
    }

    void RenderIntoReflectionHeightMap()
    {
        GraphicsDevice graphicsDevice = Main.graphics.GraphicsDevice;
        RenderTargetBinding[] binding = new RenderTargetBinding[]
        {
            new RenderTargetBinding(_waterReflectionHeightMapRT),
        };
   

        using (RT.Clear(binding, Color.Transparent))
        {
            var waterlightPass = AssetReferences.Assets.Effects.Generic.WaterLightGradient.CreatePixelPass();
            Vector2 pos = -Main.screenPosition;
            pos += new Vector2(Main.offScreenRange);
            Vector3 offset = new Vector3(pos, 0);
            waterlightPass.Parameters.transformMatrix = TrailDrawer.SpritebatchTransformMatrix(Main.spriteBatch, Matrix.CreateTranslation(offset));
            waterlightPass.Apply();

            graphicsDevice.RasterizerState = RasterizerState.CullNone;
            graphicsDevice.SamplerStates[0] = SamplerState.AnisotropicClamp;
            graphicsDevice.BlendState =CustomBlendStates.Max;
            graphicsDevice.DepthStencilState = DepthStencilState.None;
            graphicsDevice.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, 
                _reflectionGradientVerticesBuffer, 0, _reflectionGradientVertexCount, 
                DrawUtilities.Indices, 0, _reflectionGradientVertexCount / 2);
            //Before we can draw we need to create the vertices and indices for the reflection gradient
            //So we have the surface points in world coordinates
            //we just take that and raycast downward until it hits something

            /*
            var waterlightPass = AssetReferences.Assets.Effects.Generic.WaterLight.CreatePixelPass();
            Vector2 pos = -Main.screenPosition;
            pos += new Vector2(Main.offScreenRange);
            Vector3 offset = new Vector3(pos, 0);
            waterlightPass.Parameters.transformMatrix = TrailDrawer.SpritebatchTransformMatrix(Main.spriteBatch, Matrix.CreateTranslation(offset));
            waterlightPass.Apply();

            graphicsDevice.RasterizerState = RasterizerState.CullNone;
            graphicsDevice.SamplerStates[0] = SamplerState.AnisotropicClamp;
            graphicsDevice.BlendState = CustomBlendStates.Max;
            graphicsDevice.DepthStencilState = DepthStencilState.None;
            _waterSurfacePointLightMap.Draw(graphicsDevice);*/
        }
    }


    private void RenderIntoHeightMapTarget()
    {
        SpriteBatch spriteBatch = Main.spriteBatch;
        TileBatch tileBatch = Main.tileBatch;
        GraphicsDevice graphicsDevice = spriteBatch.GraphicsDevice;
        RenderTargetBinding[] binding = new RenderTargetBinding[]
        {
            new RenderTargetBinding(_waterHeightMapRT),
            new RenderTargetBinding(_waterLightMapRT)
        };
        using(RT.Clear(binding, Color.Transparent))
        {
            Texture2D heightTile = TextureAssets.BlackTile.Value;


            _waterEffect.CurrentTechnique = _waterEffect.Techniques["HeightDrawing"];
            _waterEffect.Parameters["maxDepth"].SetValue(_pixelWater.maxHeight);

            void OldDraw()
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend,
                    SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, _waterEffect);
                foreach (HeightDraw heightDraw in _heightsToDraw)
                {
                    Point lightTilePoint = heightDraw.tilePoint.ToTileCoordinates();
                    Vector2 drawPosition = heightDraw.tilePoint - Main.screenPosition;


                    Vector3 lightColor = Lighting.GetColor(lightTilePoint).ToVector3();
                    if (_pixelWater.noLighting)
                        lightColor = Vector3.One;
                    Color drawColor = new Color(lightColor.X, lightColor.Y, lightColor.Z, heightDraw.height);

                    spriteBatch.Draw(heightTile, drawPosition + new Vector2(Main.offScreenRange), drawColor);
                }

                spriteBatch.End();
            }
        
            void NewDraw()
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend,
                    SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, _waterEffect);
                tileBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend,
    SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, _waterEffect);
                foreach (HeightDraw heightDraw in _heightsToDraw)
                {
                    Point lightTilePoint = heightDraw.tilePoint.ToTileCoordinates();
                    Vector2 drawPosition = heightDraw.tilePoint - Main.screenPosition;


                    Vector3 lightColor = Lighting.GetColor(lightTilePoint).ToVector3();
                    Lighting.GetCornerColors(lightTilePoint.X, lightTilePoint.Y, out var vertices);
                    if (_pixelWater.noLighting)
                        lightColor = Vector3.One;
                    Color drawColor = new Color(lightColor.X, lightColor.Y, lightColor.Z, heightDraw.height);

         
                    tileBatch.Draw(heightTile, drawPosition + new Vector2(Main.offScreenRange), vertices);
                }

                tileBatch.End();
                spriteBatch.End();
            }
            OldDraw();

        }

        binding = new RenderTargetBinding[]
       {
            new RenderTargetBinding(_waterReflectionHeightMapRT),
       };
        using (RT.Clear(binding, Color.Transparent))
        {

            spriteBatch.Begin();
            spriteBatch.Draw( _waterHeightMapRT, Vector2.Zero, Color.White);
            spriteBatch.End();

        }
    }

}
