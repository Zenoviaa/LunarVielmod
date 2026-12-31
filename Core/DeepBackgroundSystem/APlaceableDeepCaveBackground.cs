using ReLogic.Content;
using Stellamod.Core.BackgroundRendering;
using Stellamod.Core.LunarLightingSystem;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Core.Shaders;
using System.Collections.Generic;
using Terraria;
using static Stellamod.Core.DeepBackgroundSystem.DeepBackgroundRenderer;
using Stellamod.Core.CutawayHoleSystem;

namespace Stellamod.Core.DeepBackgroundSystem;


//Alright, so for this system we should probably make a base background and each b
public abstract class APlaceableDeepCaveBackground : ABackground
{
    private readonly List<Point> _tileMask = new();
    private readonly List<CutawayHoleSystem.CutawayHoleSystem.StampData> _cutouts = new();
    public abstract Asset<Texture2D> BackgroundTextureAsset { get; }
    public abstract Asset<Texture2D> TileMaskTextureAsset { get; }
    public abstract int VariantCount { get;  }
    public abstract BackgroundType Type { get; }
    public virtual Color OutlineColor => Color.DarkGreen.Darken(0.85f);
    public Vector2 GodrayDirection => LightingGlobals.ShadowDirection;

    public override bool IsCaveLayer()
    {
        return true;
    }

    public override void Update()
    {
        base.Update();
        foreach(var ct in _cutouts)
        {
            var pos = ct.tilePoint.ToWorldCoordinates();
            Lighting.AddLight(pos, new Vector3(1.4f));
        }
    }
    public void SetTileMask(List<DeepBackgroundRenderData> deepBackgroundData)
    {
        _tileMask.Clear();
        _cutouts.Clear();
        for(var i = 0; i < deepBackgroundData.Count; i++)
        {
            var data = deepBackgroundData[i];
            if (data.BackgroundType != Type)
                continue;
            _tileMask.Add(data.TilePoint);
        }
        foreach(CutawayHoleSystem.CutawayHoleSystem.StampData data in CutawayHoleSystem.CutawayHoleSystem.Instance)
        {
            _cutouts.Add(data);
        }
    }

    void DrawTileMask(SpriteBatch spriteBatch, IList<Point> maskRectangles)
    {
        //So to d
        var drawer = SpritebatchDrawer.FromTextureWhite(TileMaskTextureAsset);
       // drawer.drawOrigin = Vector2.Zero;
        for (var i = 0; i < maskRectangles.Count; i++)
        {
            drawer.worldPosition = maskRectangles[i].ToWorldCoordinates();
            /*
            var rect = maskRectangles[i];
            rect.Location += new Point(-(int)Main.screenPosition.X, -(int)Main.screenPosition.Y);
            drawer.dstRect = rect;
            */
            spriteBatch.Draw(drawer);
        }
    }

    public override void Draw(SpriteBatch spriteBatch, in BackgroundDrawing draw)
    {
        spriteBatch.EndOut(out var oldParameters);
        using var rt = RT.Context(RenderTargets.ScreenTarget);
        using var tileMask = RT.Context(RenderTargets.ScreenTarget);
        using(RT.Clear(tileMask, Color.Transparent))
        {
            using (spriteBatch.Ctx(oldParameters with { matrix = Matrix.Identity, blendState = BlendState.AlphaBlend }))
            {
                DrawTileMask(spriteBatch, _tileMask);
            }
        }

        using (RT.Clear(rt, Color.Transparent))
        {
            var drawPosition = Main.screenPosition;
            //  var tex = AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWall.Asset;
            var tex = BackgroundTextureAsset;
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
            //We have to draw the mask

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
            DrawUtilities.DrawUserIndexedPrimitivesWithEffect(
                batch.ToArray(), 
                DrawUtilities.Indices, 
                primCount, 
                pass.Shader);


            spriteBatch.Begin(SpriteSortMode.Deferred, blendState: BlendState.AlphaBlend);
      
            foreach(var ct in _cutouts)
            {
                var item = CutawayHoleLoader.Items[ct.data.Type];
                var holeCutoutOutliner = item.CutawayHoleTextureOutlinerAsset; //AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutoutOutliner.Asset;
                var cutoutDrawer2 = SpritebatchDrawer.FromTextureWhite(holeCutoutOutliner);
                cutoutDrawer2.color = OutlineColor;
                cutoutDrawer2.VerticalFrame(ct.data.Frame, item.VariantCount);
                cutoutDrawer2.CenterOrigin();
                cutoutDrawer2.worldPosition = ct.data.TilePoint.ToWorldCoordinates();
                spriteBatch.Draw(cutoutDrawer2);
            }

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, blendState: CustomBlendStates.SubtractSprite);
 

            foreach (var ct in _cutouts)
            {
                var item = CutawayHoleLoader.Items[ct.data.Type];
                var holeCutout = item.CutawayHoleTextureAsset;
                var cutoutDrawer = SpritebatchDrawer.FromTextureWhite(holeCutout);

                cutoutDrawer.VerticalFrame(ct.data.Frame, item.VariantCount);
                cutoutDrawer.CenterOrigin();
                cutoutDrawer.worldPosition = ct.data.TilePoint.ToWorldCoordinates();
                spriteBatch.Draw(cutoutDrawer);
            }

            spriteBatch.End();
        }

        PixelationManager.QueueSpritebatchDrawAction(DrawGodraysFull, DrawLayer.OverWater);

        //Mask the background over top of the tile mask
        var mask = AssetReferences.Assets.Effects.MaskA.CreatePixelPass();
        mask.Parameters.maskTexture = tileMask;
        mask.Apply();
        spriteBatch.Begin(
            SpriteSortMode.Deferred,
            BlendState.AlphaBlend,
            SamplerState.PointClamp,
            DepthStencilState.None,
            Main.Rasterizer,
            mask.Shader,
            oldParameters.matrix);
        spriteBatch.Draw(rt, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 1, SpriteEffects.None, 0);
        spriteBatch.End();

        spriteBatch.Begin(oldParameters);
    }


    void DrawGodrayMask(SpriteBatch sb, RenderTargetHandle rt)
    {
        var distance = 180;
        var steps = distance / 8f;
        var stepRatios = 1f / steps;
        var direction = GodrayDirection;


        //     Main.NewText(direction);
        sb.EndOut(out var oldParameters);
        using (RT.Clear(rt, Color.Transparent))
        {
            sb.Begin();
            foreach(var ct in _cutouts)
            {
                var item = CutawayHoleLoader.Items[ct.data.Type];
                var tex = item.CutawayHoleTextureAsset; //AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutout.Asset;
                var drawer = SpritebatchDrawer.FromTextureWhite(tex);
                var start = ct.data.TilePoint.ToWorldCoordinates();
                var end = start + direction * distance;

                drawer.VerticalFrame(ct.data.Frame, item.VariantCount);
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
        return _tileMask.Count > 0;
    }
}
