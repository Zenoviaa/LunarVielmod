using Stellamod.Core.BackgroundRendering;
using Stellamod.Core.LunarLightingSystem;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Core.Shaders;
using Stellamod.WorldG;
using System.Collections.Generic;
using System.Threading;
using Terraria;

namespace Stellamod.Content.Areas.SpringHills;

public class SpringHillsCaveWall : ABackground
{
    int _drawBufferLength;
    int[] _drawBuffer = new int[32];
    Cutout[] _cutouts = new Cutout[1000];

    public Vector2 GodrayDirection => LightingGlobals.ShadowDirection;
    public int VariantCount => 9;


    public readonly bool[] IsSmall = new bool[]
    {
        false,
        false,
        false,
        true,
        true,
        false,
        false,
        true,
        true
    };
    public record struct Cutout(Point TilePosition, int Frame);
    public override bool IsCaveLayer()
    {
        return true;
    }
    public override void OnEnterWorld()
    {
        base.OnEnterWorld();
        //RerollCutouts();
        QueueCutouts();

    }

    void QueueCutouts()
    {
        //This is just a visual thing, so we can just call it on the threadpool and forget about it
        ThreadPool.QueueUserWorkItem((object? s) => RerollCutouts());
    }
    void RerollCutouts()
    {
        _cutouts = new Cutout[1000];
        var deadZones = new List<Rectangle>();
        bool IntersectsSomething(Rectangle myDeadZone)
        {
            foreach(var otherDeadZone in deadZones)
            {
                if (otherDeadZone.Intersects(myDeadZone))
                    return true;
            }
            return false;
        }
        for (var i = 0; i < _cutouts.Length; i++)
        {
            ref var ct = ref _cutouts[i];
            ct.TilePosition = new Point(
                Rnd.Next(0, Main.maxTilesX),
                Rnd.Next((int)Main.worldSurface, (int)Main.rockLayer));
            ct.Frame = Rnd.Next(0, VariantCount);

            var size = IsSmall[ct.Frame] ? 8 : 25;
            var myDeadZone = TileUtilities.CenterTileRectangle(ct.TilePosition, size, size);
            for (var a = 0; a < 32; a++)
            {

                var tile = Main.tile[ct.TilePosition];
                if (VeilGen.DensityPleaseNoWater(ct.TilePosition.X, ct.TilePosition.Y, 25) <= 0.18f && !IntersectsSomething(myDeadZone))
                {
                    break;
                }
                else
                {
                    ct.TilePosition = new Point(
                        Rnd.Next(0, Main.maxTilesX),
                        Rnd.Next((int)Main.worldSurface, (int)Main.rockLayer));
                    myDeadZone = TileUtilities.CenterTileRectangle(ct.TilePosition, size, size);
                }
            }

            deadZones.Add(myDeadZone);
        }
    }

    public override void Update()
    {
        base.Update();
        if (Main.GameUpdateCount % 15 == 0)
        {
            CalculateCutoutsToDraw();
        }
        for (var i = 0; i < _drawBufferLength; i++)
        {

            ref var index = ref _drawBuffer[i];
            ref var ct = ref _cutouts[index];
            var pos = ct.TilePosition.ToWorldCoordinates();
            Lighting.AddLight(pos, new Vector3(1.4f));
        }

    }

    void CalculateCutoutsToDraw()
    {
        var fluff = 32;
        var tileScreenPosition = Main.screenPosition.ToTileCoordinates();
        var bottomTileScreenPosition = tileScreenPosition + new Point(Main.screenWidth / 16, Main.screenHeight / 16);

        tileScreenPosition -= new Point(fluff, fluff);
        bottomTileScreenPosition += new Point(fluff, fluff);
        _drawBufferLength = 0;
        var tileScreenRect = new Rectangle(tileScreenPosition.X, tileScreenPosition.Y, bottomTileScreenPosition.X - tileScreenPosition.X, bottomTileScreenPosition.Y - tileScreenPosition.Y);
        for (var i = 0; i < _cutouts.Length; i++)
        {
            if (_drawBufferLength >= _drawBuffer.Length)
                break;

            ref var ct = ref _cutouts[i];
            if (!tileScreenRect.Contains(ct.TilePosition))
                continue;
            _drawBuffer[_drawBufferLength++] = i;
        }
    }

    public override void Draw(SpriteBatch spriteBatch, in BackgroundDrawing draw)
    {
        /*
        
        if (Main.mouseRight && Main.mouseRightRelease)
        {
                QueueCutouts();

        }*/
        spriteBatch.EndOut(out var oldParameters);
        using var rt = RT.Context(RenderTargets.ScreenTarget);
        using (RT.Clear(rt, Color.Transparent))
        {
            var drawPosition = Main.screenPosition;
            var tex = AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWall.Asset;
            var xLoops = draw.CalculateXLoops(tex.Width());
            var yLoops = draw.CalculateYLoops(tex.Height());

            xLoops++;
            yLoops++;
            //  WallDrawing
            //   Main

            float scale = 1;
            float parallaxX = 1;
            float parallaxY = 1;

            //I have no clue why the tilebatch is not working, people keep saying to use it, but I just tried and absolutely nothing
            //so I'm just handling the batching myself and drawing the quads manually
            //might just make my own batch later

            var batch = new List<VertexPositionColorTexture>();
            var primCount = 0;
            var tw = tex.Width();
            var th = tex.Height();
            var maxSecSize = 256;

            for (var x = -1; x < xLoops; x++)
            {
                for (var y = -1; y < yLoops; y++)
                {
                    for (var tx = 0; tx < tw; tx += maxSecSize)
                    {
                        for (var ty = 0; ty < th; ty += maxSecSize)
                        {
                            primCount += 2;
                            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(tex, drawPosition);


                            drawer.drawOrigin = Vector2.Zero;

                            var w = drawer.Width;
                            var h = drawer.Height;
                            var sw = maxSecSize;
                            var sh = maxSecSize;
                            //var sw = w 
                            drawer.worldPosition = drawPosition;

                            drawer.worldPosition.X += -draw.cameraMovement.X * parallaxX % (w * scale);
                            drawer.worldPosition.Y += -draw.cameraMovement.Y * parallaxY % (h * scale);
                            drawer.worldPosition.X += w * scale * x;
                            drawer.worldPosition.Y += h * scale * y;
                            drawer.worldPosition += new Vector2(tx, ty);

                            var tlPosition = drawer.worldPosition;
                            var trPosition = drawer.worldPosition + new Vector2(sw, 0);
                            var blPosition = drawer.worldPosition + new Vector2(0, sh);
                            var brPosition = drawer.worldPosition + new Vector2(sw, sh);

                            //drawer.sourceRect = new Rectangle((int)tx, (int)ty, 16, 16);
                            Color topLeft = Lighting.GetColor(drawer.worldPosition.ToTileCoordinates());
                            Color topRight = Lighting.GetColor((drawer.worldPosition + new Vector2(sw, 0)).ToTileCoordinates());
                            Color bottomLeft = Lighting.GetColor((drawer.worldPosition + new Vector2(0, sh)).ToTileCoordinates());
                            Color bottomRight = Lighting.GetColor((drawer.worldPosition + new Vector2(sw, sh)).ToTileCoordinates());

                            var darkeningColor = Color.Gray;
                            topLeft = topLeft.MultiplyRGB(darkeningColor);
                            topRight = topRight.MultiplyRGB(darkeningColor);
                            bottomLeft = bottomLeft.MultiplyRGB(darkeningColor);
                            bottomRight = bottomRight.MultiplyRGB(darkeningColor);

                            topLeft *= draw.opacity;
                            topRight *= draw.opacity;
                            bottomLeft *= draw.opacity;
                            bottomRight *= draw.opacity;

                            var leftTex = tx / (float)tw;
                            var rightTex = (tx + maxSecSize) / (float)tw;
                            var topTex = ty / (float)th;
                            var bottomTex = (ty + maxSecSize) / (float)th;

                            VertexPositionColorTexture tl = new VertexPositionColorTexture(new(tlPosition, 0), topLeft, new Vector2(leftTex, topTex));
                            VertexPositionColorTexture tr = new VertexPositionColorTexture(new(trPosition, 0), topRight, new Vector2(rightTex, topTex));
                            VertexPositionColorTexture bl = new VertexPositionColorTexture(new(blPosition, 0), bottomLeft, new Vector2(leftTex, bottomTex));
                            VertexPositionColorTexture br = new VertexPositionColorTexture(new(brPosition, 0), bottomRight, new Vector2(rightTex, bottomTex));

                            batch.Add(tl);
                            batch.Add(tr);
                            batch.Add(bl);
                            batch.Add(br);
                        }
                    }
                }
            }

            var pass = AssetReferences.Assets.Effects.Generic.CaveBackground.CreatePrimitivesPass();
            pass.Parameters.transformMatrix = TrailDrawer.UnscaledWorldViewPoint;
            pass.Parameters.spriteSampler = new()
            {
                Texture = tex.Value,
                Sampler = SamplerState.PointClamp
            };
            pass.Apply();
            Main.graphics.GraphicsDevice.BlendState = BlendState.AlphaBlend;
            Main.graphics.GraphicsDevice.Textures[0] = tex.Value;
            DrawUtilities.DrawUserIndexedPrimitivesWithEffect(batch.ToArray(), DrawUtilities.Indices, primCount, pass.Shader);


            spriteBatch.Begin(SpriteSortMode.Deferred, blendState: BlendState.AlphaBlend);
            var holeCutoutOutliner = AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutoutOutliner.Asset;
            var cutoutDrawer2 = SpritebatchDrawer.FromTextureWhite(holeCutoutOutliner);

            var outlineColor = Color.DarkGreen.Darken(0.85f);
            //   outlineColor = Color.Red;
            cutoutDrawer2.color = outlineColor;

            for (var i = 0; i < _drawBufferLength; i++)
            {
                ref var ct = ref _cutouts[_drawBuffer[i]];
                cutoutDrawer2.VerticalFrame(ct.Frame, VariantCount);
                cutoutDrawer2.CenterOrigin();
                cutoutDrawer2.worldPosition = ct.TilePosition.ToWorldCoordinates();
                spriteBatch.Draw(cutoutDrawer2);
            }

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, blendState: CustomBlendStates.SubtractSprite);
            var holeCutout = AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutout.Asset;
            var cutoutDrawer = SpritebatchDrawer.FromTextureWhite(holeCutout);


            for (var i = 0; i < _drawBufferLength; i++)
            {
                ref var ct = ref _cutouts[_drawBuffer[i]];
                cutoutDrawer.VerticalFrame(ct.Frame, VariantCount);
                cutoutDrawer.CenterOrigin();
                cutoutDrawer.worldPosition = ct.TilePosition.ToWorldCoordinates();
                spriteBatch.Draw(cutoutDrawer);
            }

            spriteBatch.End();


            //  spriteBatch.Draw(rt, Vector2.Zero, Color.White);
        }

        PixelationManager.QueueSpritebatchDrawAction(DrawGodraysFull, DrawLayer.OverWater);

        //     cutoutDrawer.color =

        /*
        spriteBatch.Begin(SpriteSortMode.Deferred, blendState: BlendState.AlphaBlend);

        for (var i = 0; i < _drawBufferLength; i++)
        {
            ref var ct = ref _cutouts[_drawBuffer[i]];
            cutoutDrawer.VerticalFrame(ct.Frame + VariantCount, FrameCount);
            cutoutDrawer.CenterOrigin();
            cutoutDrawer.worldPosition = ct.TilePosition.ToWorldCoordinates();
            spriteBatch.Draw(cutoutDrawer);
        }

        spriteBatch.End();
        */



        DrawCutoutHoleSky(spriteBatch, rt);

        /*
        var outlinePass = AssetReferences.Assets.Effects.Generic.Outliner.CreatePixelPass();
        outlinePass.Parameters.texelSize = rt.Target.GetTexelSize()  ;
        outlinePass.Apply();
        */
        spriteBatch.Begin(
            SpriteSortMode.Deferred,
            BlendState.AlphaBlend,
            SamplerState.PointClamp,
            DepthStencilState.None,
            Main.Rasterizer,
            null,
            oldParameters.matrix);
        spriteBatch.Draw(rt, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 1, SpriteEffects.None, 0);
        spriteBatch.End();

        spriteBatch.Begin(oldParameters);
        //throw new NotImplementedException();
    }


    void EmitLightFromCutoutHoles()
    {

    }

    void DrawCutoutHoleSky(SpriteBatch sb, RenderTargetHandle cutoutTarget)
    {
        var pass = AssetReferences.Assets.Effects.Generic.CutoutSky.CreatePixelPass();

        pass.Apply();
        using (sb.Ctx(sb.Parameters with { effect = pass.Shader, blendState = BlendState.AlphaBlend }))
        {
            sb.Draw(cutoutTarget, Vector2.Zero, AtmosphereOverhaul.ColorOfBackgroundDepthFade);
        }
        AtmosphereOverhaul.Instance.DrawTheNewSky();
        if (sb.beginCalled)
            sb.End();
        /*

        */
        /*
        var holeCutout = AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutout.Asset;
        var cutoutDrawer = SpritebatchDrawer.FromTextureWhite(holeCutout);
        for (var i = 0; i < _drawBufferLength; i++)
        {
            ref var ct = ref _cutouts[_drawBuffer[i]];
            cutoutDrawer.VerticalFrame(ct.Frame, VariantCount);
            cutoutDrawer.CenterOrigin();
            cutoutDrawer.worldPosition = ct.TilePosition.ToWorldCoordinates();
            sb.Draw(cutoutDrawer);
        }
        */
    }

    void DrawGodrayMask(SpriteBatch sb, RenderTargetHandle rt)
    {
        var distance = 180;
        var steps = distance / 8f;
        var stepRatios = 1f / steps;
        var direction = GodrayDirection;
        var tex = AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutout.Asset;
        var drawer = SpritebatchDrawer.FromTextureWhite(tex);

        //     Main.NewText(direction);
        sb.EndOut(out var oldParameters);
        using (RT.Clear(rt, Color.Transparent))
        {
            sb.Begin();
            for (var i = 0; i < _drawBufferLength; i++)
            {
                ref var ct = ref _cutouts[_drawBuffer[i]];
                var start = ct.TilePosition.ToWorldCoordinates();
                var end = start + direction * distance;

                drawer.VerticalFrame(ct.Frame, VariantCount);
                //drawer.color = Color.White;
                for (var j = 1f; j >= 0f; j -= stepRatios)
                {
                    var inBetween = Vector2.Lerp(start, end, j);
                    drawer.CenterOrigin();
                    drawer.worldPosition = inBetween;
                    drawer.color = Color.White * (1f - j) * 0.03f;
                    sb.Draw(drawer);
                }
            }
            sb.End();
        }
        sb.Begin(oldParameters);
    }
    void DrawGodrayMaskNoBleed(SpriteBatch sb, RenderTargetHandle rt)
    {
        var distance = 128;
        var steps = distance / 8F;
        var stepRatios = 1f / steps;
        var direction = GodrayDirection;
        var tex = AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutout.Asset;
        var drawer = SpritebatchDrawer.FromTextureWhite(tex);

        sb.EndOut(out var oldParameters);
        using (RT.Clear(rt, Color.Transparent))
        {
            sb.Begin();
            for (var i = 0; i < _drawBufferLength; i++)
            {
                ref var ct = ref _cutouts[_drawBuffer[i]];
                var start = ct.TilePosition.ToWorldCoordinates();

                drawer.VerticalFrame(ct.Frame, VariantCount);
                drawer.color = Color.White;
                drawer.CenterOrigin();
                drawer.worldPosition = start;
                sb.Draw(drawer);
            }

            sb.End();

            BlendState SubtractSprite = new BlendState
            {
                AlphaSourceBlend = Blend.SourceAlpha,
                AlphaDestinationBlend = Blend.One,
                AlphaBlendFunction = BlendFunction.ReverseSubtract,
                ColorSourceBlend = Blend.SourceAlpha,
                ColorDestinationBlend = Blend.One,
                ColorBlendFunction = BlendFunction.ReverseSubtract
            };

            sb.Begin(SpriteSortMode.Deferred, blendState: SubtractSprite);
            sb.Draw(Main.instance.tileTarget, Main.sceneTilePos - Main.screenPosition, Color.White);
            sb.End();
        }
        sb.Begin(oldParameters);
    }

    void DrawGodrays(SpriteBatch sb, RenderTargetHandle maskRT)
    {
        //actually we don't even need a separate render target for this
        //we can sample the mask render target based on the screen position of the pixel!

        var pass = AssetReferences.Assets.Effects.Generic.CutoutGodray.CreatePixelPass();
        pass.Parameters.maskSampler = new()
        {
            Texture = maskRT,
            Sampler = SamplerState.PointClamp
        };
        pass.Parameters.screenSize = new Vector2(Main.screenWidth, Main.screenHeight);
        pass.Apply();
        using (sb.Ctx(sb.Parameters with { effect = pass.Shader }))
        {
            for (var i = 0; i < _drawBufferLength; i++)
            {
                ref var ct = ref _cutouts[_drawBuffer[i]];
                var start = ct.TilePosition.ToWorldCoordinates();
                var vel = GodrayDirection;
                var rot = vel.ToRotation();
                var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.CutoutGodray.Asset);
                drawer.worldPosition = start;
                drawer.rotation = rot;
                drawer.color = Color.White;
                sb.Draw(drawer);
            }
        }
    }

    void DrawGodraysMarched(SpriteBatch sb, RenderTargetHandle maskRT)
    {
        var pass = AssetReferences.Assets.Effects.Generic.CutoutGodraysMarch.CreatePixelPass();
        pass.Parameters.maskSampler = new()
        {
            Texture = maskRT,
            Sampler = SamplerState.PointClamp
        };
        pass.Parameters.screenSize = new Vector2(Main.screenWidth, Main.screenHeight);
        pass.Parameters.castTexel = (Vector2.One / new Vector2(Main.screenWidth, Main.screenHeight)) * -6;
        pass.Apply();
        using (sb.Ctx(sb.Parameters with { effect = pass.Shader, blendState = BlendState.Additive, samplerState = SamplerState.AnisotropicClamp }))
        {
            sb.Draw(maskRT, Vector2.Zero, Color.SkyBlue * 0.6F);
        }
    }
    void DrawGodraysJustTheMask(SpriteBatch sb, RenderTargetHandle maskRT)
    {
        sb.Draw(maskRT, Vector2.Zero, AtmosphereOverhaul.ColorOfBackgroundDepthFade);
    }
    void DrawGodraysFull(SpriteBatch sb, Vector2 sp)
    {
        using var maskRT = RT.Context(RenderTargets.ScreenTarget);
        DrawGodrayMask(sb, maskRT);
        DrawGodraysJustTheMask(sb, maskRT);
    }

    public override bool IsActive()
    {
        return Main.LocalPlayer.ZoneNormalUnderground;
    }
}
