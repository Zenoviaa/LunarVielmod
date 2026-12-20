using Microsoft.Xna.Framework.Input;
using Stellamod.Core.Shaders;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Core.ZTileSystem;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.Pixelation;

/// <summary>
/// Handles pixelation effects
/// </summary>
public class PixelTarget
{
    public delegate void PrimitivesDrawAction(GraphicsDevice graphicsDevice);
    public delegate void SpritebatchDrawAction(SpriteBatch spriteBatch, Vector2 screenPos);

    private int _renderCount = 0;
    private bool _mipMap;
    private readonly List<SpritebatchDrawAction> _spritebatchActionsQueue;
    private readonly List<PrimitivesDrawAction> _primitivesActionsQueue;
    private float _downSamples;
    private BlendState _blendState;
    public PixelTarget(int downSamples = 2, BlendState blendState = null, bool mipMap = false)
    {
        _mipMap = mipMap;
        _downSamples = downSamples;
        _spritebatchActionsQueue = new(100);
        _primitivesActionsQueue = new(100);
        _blendState = blendState == null ? BlendState.AlphaBlend : blendState;
    }

    public Color? outlineColor;
    public bool HasRenders => (_spritebatchActionsQueue.Count + _primitivesActionsQueue.Count + _renderCount) > 0;
    public void QueueSpritebatchDrawAction(SpritebatchDrawAction action)
    {
        _spritebatchActionsQueue.Add(action);
    }

    public void QueuePrimitiveDrawAction(PrimitivesDrawAction action)
    {
        _primitivesActionsQueue.Add(action);
    }


    void FlushPrimitiveDraws(GraphicsDevice graphicsDevice)
    {
        foreach (ref var drawAction in CollectionsMarshal.AsSpan(_primitivesActionsQueue))
        {
            graphicsDevice.RasterizerState = RasterizerState.CullNone;
            drawAction(graphicsDevice);
            _renderCount++;
        }
        _primitivesActionsQueue.Clear();
    }

    void FlushSpritebatchDraws(SpriteBatch spriteBatch, in Vector2 screenPosition)
    {
        foreach (ref var drawAction in CollectionsMarshal.AsSpan(_spritebatchActionsQueue))
        {
            drawAction(spriteBatch, Main.screenPosition);
            _renderCount++;
        }
        _spritebatchActionsQueue.Clear();
    }
    private void PrepareContent(RenderTargetHandle screenTarget)
    {
        SpriteBatch spriteBatch = Main.spriteBatch;
        GraphicsDevice graphicsDevice = spriteBatch.graphicsDevice;
        using (RT.Clear(screenTarget, Color.Transparent))
        {
            //Primitives cannot draw within the spritebatch cause they modify the graphics state
            //Which would cause inconsistent results if they drew within the spritebatch
            //To get around this we just have them draw before
            FlushPrimitiveDraws(graphicsDevice);
            spriteBatch.Begin(
                SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointClamp,
                DepthStencilState.None,
                Main.Rasterizer,
                null,
                Main.GameViewMatrix.TransformationMatrix);
            FlushSpritebatchDraws(spriteBatch, Main.screenPosition);
            spriteBatch.End();
        }


    }

    private void PreparePixelatedContent(RenderTargetHandle screenTarget, RenderTargetHandle halfScreenTarget)
    {
  
        SpriteBatch spriteBatch = Main.spriteBatch;
        GraphicsDevice graphicsDevice = spriteBatch.graphicsDevice;
        using (RT.Clear(screenTarget, Color.Transparent))
        {
            //Primitives cannot draw within the spritebatch cause they modify the graphics state
            //Which would cause inconsistent results if they drew within the spritebatch
            //To get around this we just have them draw before
            FlushPrimitiveDraws(graphicsDevice);
            spriteBatch.Begin(
                SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointClamp,
                DepthStencilState.None,
                Main.Rasterizer,
                null,
                Main.GameViewMatrix.TransformationMatrix);

            FlushSpritebatchDraws(spriteBatch, Main.screenPosition);
            spriteBatch.End();
        }

        using (RT.Clear(halfScreenTarget, Color.Transparent))
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null);
            float downScale = 1f / _downSamples;
            spriteBatch.Draw(screenTarget, Vector2.Zero, null, Color.White, 0, Vector2.Zero, downScale, SpriteEffects.None, 0);
            spriteBatch.End();
        }
    }
    private void DrawToScreenShaderPixelate()
    {
        /*
        void DrawPixelated()
        {
            using var screenTarget = RT.Context(RenderTargets.ScreenTarget);
            using var halfScreenTarget = RT.Context(RenderTargets.HalfScreenTarget);
            var spriteBatch = Main.spriteBatch;
            PreparePixelatedContent(screenTarget, halfScreenTarget);
            if (outlineColor.HasValue)
            {
                //Dunno why we weren't outlining with a shader before but here we go
                var outlinePass = AssetReferences.Assets.Effects.Generic.Outliner.CreatePixelPass();
                outlinePass.Parameters.texelSize = halfScreenTarget.Target.GetTexelSize();
                outlinePass.Apply();
                spriteBatch.Begin(
                    SpriteSortMode.Deferred,
                    _blendState,
                    SamplerState.PointClamp,
                    DepthStencilState.None,
                    Main.Rasterizer,
                    outlinePass.Shader);
                spriteBatch.Draw(halfScreenTarget, Vector2.Zero, null, outlineColor.Value, 0, Vector2.Zero, _downSamples, SpriteEffects.None, 0);
                spriteBatch.End();
            }
            else
            {
                spriteBatch.Begin(
                    SpriteSortMode.Deferred,
                    _blendState,
                    SamplerState.PointClamp,
                    DepthStencilState.None,
                    Main.Rasterizer,
                    null);
                spriteBatch.Draw(halfScreenTarget, Vector2.Zero, null, Color.White, 0, Vector2.Zero, _downSamples, SpriteEffects.None, 0);
                spriteBatch.End();
            }


        } 
        */
        void DrawPixelated2()
        {
            using var screenTarget = _mipMap ? RT.Context(RenderTargets.ScreenTargetMipMapped) : RT.Context(RenderTargets.ScreenTarget);
            PrepareContent(screenTarget);
            if (outlineColor.HasValue)
            {
                var pixelattePass = AssetReferences.Assets.Effects.CrystalShaders.PixelateWithOutline.CreatePixelPass();
                pixelattePass.Parameters.width = screenTarget.Width / _downSamples;
                pixelattePass.Parameters.height = screenTarget.Height / _downSamples;
                pixelattePass.Parameters.texelSize = screenTarget.Target.GetTexelSize() * 2;
                pixelattePass.Apply();
                var spriteBatch = Main.spriteBatch;
                spriteBatch.Begin(
                    SpriteSortMode.Deferred,
                    _blendState,
                    SamplerState.PointClamp,
                    DepthStencilState.None,
                    Main.Rasterizer,
                    pixelattePass.Shader);
                spriteBatch.Draw(screenTarget, Vector2.Zero, null, outlineColor.Value, 0, Vector2.Zero, 1, SpriteEffects.None, 0);
                spriteBatch.End();
            }
            else
            {
                var pixelattePass = AssetReferences.Assets.Effects.CrystalShaders.Pixelate.CreatePixelPass();
                pixelattePass.Parameters.width = screenTarget.Width / _downSamples;
                pixelattePass.Parameters.height = screenTarget.Height / _downSamples;
                pixelattePass.Apply();
                var spriteBatch = Main.spriteBatch;
                spriteBatch.Begin(
                    SpriteSortMode.Deferred,
                    _blendState,
                    SamplerState.PointClamp,
                    DepthStencilState.None,
                    Main.Rasterizer,
                    pixelattePass.Shader);
                spriteBatch.Draw(screenTarget, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 1, SpriteEffects.None, 0);
                spriteBatch.End();
            }
        }
        DrawPixelated2();
      //  Main.NewText("Old");

        /*
        if (Main.mouseLeft)
        {
            DrawPixelated2();
            Main.NewText("New");
        }
        else
        {
            DrawPixelated();
            Main.NewText("Old");
        }
 */
        /*

        */

    }
    public void DrawToScreen()
    {

        //Prepared Pixelated Content
        _renderCount = 0;
        if (_primitivesActionsQueue.Count <= 0 && _spritebatchActionsQueue.Count <= 0)
        {
            return;
        }

        DrawToScreenShaderPixelate();
    }
    public void DrawToScreenNoRestart()
    {
        if (_primitivesActionsQueue.Count <= 0 && _spritebatchActionsQueue.Count <= 0)
        {
            return;
        }
        SpriteBatch spriteBatch = Main.spriteBatch;
        spriteBatch.EndOut(out var oldParaemeters);
        using var screenTarget = _mipMap ? RT.Context(RenderTargets.ScreenTargetMipMapped) : RT.Context(RenderTargets.ScreenTarget);
        using var halfScreenTarget = RT.Context(RenderTargets.HalfScreenTarget);

        PreparePixelatedContent(screenTarget, halfScreenTarget);
        spriteBatch.Begin(oldParaemeters);
        spriteBatch.Draw(halfScreenTarget, Vector2.Zero, null, Color.White, 0, Vector2.Zero, _downSamples, SpriteEffects.None, 0);
       
    }

}

public interface IRenderer
{
    int Priority { get; }
    void Render();
}

public class RendererComparer : IComparer<IRenderer>
{
    public int Compare(IRenderer x, IRenderer y)
    {
        return x.Priority.CompareTo(y.Priority);
    }
}
[Autoload(Side = ModSide.Client)]
public class RTManager : ModSystem
{
    private IRenderer[] _renderers;
    private RendererComparer _comparer;
    public override void OnModLoad()
    {
        base.OnModLoad();
        On_Main.CheckMonoliths += ManageCustomRenderTargets;
        List<IRenderer> renderers = new List<IRenderer>();
        foreach (var modSystem in ModContent.GetContent<ModSystem>())
        {
            if (modSystem is IRenderer renderer)
            {
                renderers.Add(renderer);
            }
        }
        _renderers = renderers.ToArray();
        _comparer = new RendererComparer();
    }
    public override void OnModUnload()
    {
        base.OnModUnload();
        On_Main.CheckMonoliths -= ManageCustomRenderTargets;

    }
    public override void Unload()
    {
        base.Unload();
        _renderers = null;
        _comparer = null;
    }

    private void ManageCustomRenderTargets(On_Main.orig_CheckMonoliths orig)
    {
        if (!Main.gameMenu)
        {
            //I'm pretty sure order matters here, so we're going to just manually setup an order
            Array.Sort(_renderers, _comparer);
            for (int i = 0; i < _renderers.Length; i++)
            {
                IRenderer renderer = _renderers[i];

                renderer.Render();
            }
        }
        orig();
    }
}

public interface IDrawToRenderTarget
{
    void DrawToRenderTargets();
}


[Autoload(Side = ModSide.Client)]
public class PrepareRenderTargetDrawsSystem : ModSystem
{
    public static event Action OnRenderTargetDrawsReady;
    public static event Action OnFinalTargetsReady;
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += CheckRenderTargetDraws;
    }

    private void CheckRenderTargetDraws(On_Main.orig_CheckMonoliths orig)
    {
        if (!Main.gameMenu)
        {
            foreach (var proj in Main.ActiveProjectiles)
            {
                if (proj.ModProjectile is IDrawToRenderTarget drawToRenderTarget)
                    drawToRenderTarget.DrawToRenderTargets();
            }

            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.ModNPC is IDrawToRenderTarget drawToRenderTarget)
                    drawToRenderTarget.DrawToRenderTargets();
            }
            OnRenderTargetDrawsReady?.Invoke();
            OnFinalTargetsReady?.Invoke();
        }

        orig();
    }
}
/// <summary>
/// Manages create a pixelation effect for our weapons
/// </summary>
[Autoload(Side = ModSide.Client)]
public class PixelationManager : ModSystem
{
    private PixelTarget _overNPCsPixelTarget;
    private PixelTarget _overNPCsPixelTargetAdditive;
    private PixelTarget _overNPCsPixelTargetWithOutline;
    private PixelTarget _behindNPCsPixelTargetWithOutline;
    private PixelTarget _frontGrassPixelTarget;
    private PixelTarget _backGrassPixelTarget;
    private PixelTarget _overPlayersPixelTarget;
    private PixelTarget _behindTilesPixelTarget;
    private PixelTarget _behindTilesOutlinePixelTarget;
    private PixelTarget _superBehindTilesPixelTarget;
    private PixelTarget _waterTarget;

    //This one needs to go last
    public int Priority => 10;
    public static event Action OnBehindGrass;
    public static event Action OnInFrontGrass;
    public override void Load()
    {
        base.Load();

        PrepareRenderTargetDrawsSystem.OnFinalTargetsReady += Render;
        On_FilterManager.EndCapture += RenderToPixelRTs;

        On_Main.DoDraw_Tiles_NonSolid += RenderBehindTiles2;
        On_Main.DoDraw_DrawNPCsBehindTiles += RenderBehindTiles;
        On_Main.DoDraw_DrawNPCsOverTiles += DrawOverNPCs;
        On_Main.DrawPlayers_AfterProjectiles += RenderOverPlayers;
        On_Main.DrawInfernoRings += RenderOverWater;
        On_Main.DrawDust += RenderOverDust;
        On_Main.DrawCachedNPCs += RenderBehindEverything;
        //On_Main.DrawCachedProjs += RenderLater;
     //   ZTileMap.OnRenderForeground += RenderLater;
    }

    private void RenderBehindEverything(On_Main.orig_DrawCachedNPCs orig, Main self, List<int> npcCache, bool behindTiles)
    {
        if(npcCache == Main.instance.DrawCacheNPCsBehindNonSolidTiles && behindTiles)
        {
            if (_superBehindTilesPixelTarget.HasRenders)
            {
                SpriteBatch spriteBatch = Main.spriteBatch;

                Main.tileBatch.End();
                Main.spriteBatch.End();

                _superBehindTilesPixelTarget.DrawToScreen();

                Main.tileBatch.Begin();
                Main.spriteBatch.Begin();
            }
        }
        orig(self, npcCache, behindTiles);
    }

    private void RenderOverDust(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        if (!Main.gameMenu)
        {
            _overPlayersPixelTarget.DrawToScreen();
        }

    }

    private void RenderOverWater(On_Main.orig_DrawInfernoRings orig, Main self)
    {
        orig(self);
        if (!Main.gameMenu)
        {
            _waterTarget.DrawToScreenNoRestart();
        }
    }

    private void RenderToPixelRTs(On_FilterManager.orig_EndCapture orig,
        FilterManager self, RenderTarget2D finalTexture, RenderTarget2D screenTarget1, RenderTarget2D screenTarget2,
        Color clearColor)
    {
        /*
        if (!Main.gameMenu)
        {
      
            Render();
        }*/
        orig(self, finalTexture, screenTarget1, screenTarget2, clearColor);

    }

    public override void OnModLoad()
    {
        base.OnModLoad();
        _overNPCsPixelTarget = new PixelTarget( downSamples: 2, BlendState.AlphaBlend);
        _overNPCsPixelTargetWithOutline = new PixelTarget( downSamples: 2, BlendState.AlphaBlend);
        _overNPCsPixelTargetWithOutline.outlineColor = Color.Black;

        _behindNPCsPixelTargetWithOutline = new PixelTarget(downSamples: 2, BlendState.AlphaBlend);
        _behindNPCsPixelTargetWithOutline.outlineColor = Color.Black;

        _overNPCsPixelTargetAdditive = new PixelTarget( downSamples: 2, BlendState.Additive);

        _frontGrassPixelTarget = new PixelTarget( downSamples: 2, BlendState.AlphaBlend, true);
        _frontGrassPixelTarget.outlineColor = Color.Lerp(Color.Goldenrod, Color.Black, 0.7f);

        _backGrassPixelTarget = new PixelTarget( downSamples: 2, BlendState.AlphaBlend, true);
        _backGrassPixelTarget.outlineColor = Color.Lerp(Color.Goldenrod, Color.Black, 0.7f);

        _overPlayersPixelTarget = new PixelTarget( downSamples: 2, BlendState.AlphaBlend);


        _behindTilesPixelTarget = new PixelTarget(downSamples: 2, BlendState.AlphaBlend);
        _behindTilesOutlinePixelTarget = new PixelTarget(downSamples: 2, BlendState.AlphaBlend);

        _waterTarget = new PixelTarget(downSamples: 2, BlendState.AlphaBlend);

        _superBehindTilesPixelTarget = new PixelTarget(downSamples: 2, BlendState.Additive);
    }
    public override void Unload()
    {
        base.Unload();
        _overNPCsPixelTarget = null;
        _overNPCsPixelTargetWithOutline = null;
        _behindNPCsPixelTargetWithOutline = null;
        _overNPCsPixelTargetAdditive = null;
        _frontGrassPixelTarget = null;
        _backGrassPixelTarget = null;
        _overPlayersPixelTarget = null;
        _behindTilesPixelTarget = null;
        _behindTilesOutlinePixelTarget = null;
        _waterTarget = null;
        _superBehindTilesPixelTarget = null;
    }

    private void RenderBehindTiles2(On_Main.orig_DoDraw_Tiles_NonSolid orig, Main self)
    {

        if (_behindTilesPixelTarget.HasRenders)
        {
            SpriteBatch spriteBatch = Main.spriteBatch;
            spriteBatch.End();
            _behindTilesPixelTarget.DrawToScreen();
            _behindTilesOutlinePixelTarget.DrawToScreen();
            OnBehindGrass?.Invoke();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
        }

        orig(self);
    }

    private void RenderBehindTiles(On_Main.orig_DoDraw_DrawNPCsBehindTiles orig, Main self)
    {
    
        _backGrassPixelTarget.DrawToScreen();
        orig(self);
    }

    private void RenderOverPlayers(On_Main.orig_DrawPlayers_AfterProjectiles orig, Main self)
    {
        orig(self);
        if (!Main.gameMenu)
        {
            _frontGrassPixelTarget.DrawToScreen();
            OnInFrontGrass?.Invoke();

        }
    }

    private void DrawOverNPCs(On_Main.orig_DoDraw_DrawNPCsOverTiles orig, Main self)
    {


        if (!Main.gameMenu)
        {
            _behindNPCsPixelTargetWithOutline.DrawToScreen();
        }
        orig(self);
        if (!Main.gameMenu)
        {
            _overNPCsPixelTarget.DrawToScreen();
            _overNPCsPixelTargetWithOutline.DrawToScreen();
            _overNPCsPixelTargetAdditive.DrawToScreen();
        }
    }

    private PixelTarget GetPixelTarget(DrawLayer drawLayer)
    {
        switch (drawLayer)
        {
            default:
                return _overNPCsPixelTarget;
            case DrawLayer.OverNPCsWithOutline:
                return _overNPCsPixelTargetWithOutline;
            case DrawLayer.OverNPCsAdditive:
                return _overNPCsPixelTargetAdditive;
            case DrawLayer.BehindNPCsWithOutline:
                return _behindNPCsPixelTargetWithOutline;
            case DrawLayer.FrontGrassTarget:
                return _frontGrassPixelTarget;
            case DrawLayer.BackGrassTarget:
                return _backGrassPixelTarget;
            case DrawLayer.OverPlayers:
                return _overPlayersPixelTarget;
            case DrawLayer.BehindTiles:
                return _behindTilesPixelTarget;
            case DrawLayer.BehindTilesOutline:
                return _behindTilesOutlinePixelTarget;
            case DrawLayer.OverWater:
                return _waterTarget;
            case DrawLayer.BehindTilesBehindNpcs:
                return _superBehindTilesPixelTarget;
        }
    }
    public static void QueueSpritebatchDrawAction(PixelTarget.SpritebatchDrawAction drawAction, DrawLayer drawLayer = DrawLayer.OverNPCs)
    {
        if (Main.netMode == NetmodeID.Server)
            return;
        if (Main.mapFullscreen)
            return;

        PixelTarget target = ModContent.GetInstance<PixelationManager>().GetPixelTarget(drawLayer);
        target.QueueSpritebatchDrawAction(drawAction);
    }

    public static void QueuePrimitivesDrawAction(PixelTarget.PrimitivesDrawAction drawAction, DrawLayer drawLayer = DrawLayer.OverNPCs)
    {
        if (Main.netMode == NetmodeID.Server)
            return;
        if (Main.mapFullscreen)
            return;
        PixelTarget target = ModContent.GetInstance<PixelationManager>().GetPixelTarget(drawLayer);
        target.QueuePrimitiveDrawAction(drawAction);
    }

    public void Render()
    {
        Color skyColor = Main.ColorOfTheSkies;
        Color grassColor = Color.DarkGreen.MultiplyRGB(skyColor);
        _frontGrassPixelTarget.outlineColor = Color.Lerp(grassColor, Color.Black, 0.7f);
        _backGrassPixelTarget.outlineColor = Color.Lerp(grassColor, Color.Black, 0.7f);
        _behindTilesOutlinePixelTarget.outlineColor = Color.Black;
    }
}

public enum DrawLayer
{
    OverNPCs = 0,
    OverNPCsWithOutline = 1,
    OverNPCsAdditive = 2,
    BehindNPCsWithOutline = 3,
    FrontGrassTarget = 4,
    BackGrassTarget = 5,
    OverPlayers = 6,
    BehindTiles,
    BehindTilesOutline,

    OverWater,
    BehindTilesBehindNpcs,
    None
}
