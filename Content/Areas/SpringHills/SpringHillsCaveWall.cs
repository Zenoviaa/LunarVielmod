using Stellamod.Core.BackgroundRendering;
using Stellamod.Core.Godrays;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Core.Shaders;
using Stellamod.WorldG;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills;

public class SpringHillsCaveWall : ABackground
{
    int _drawBufferLength;
    int[] _drawBuffer = new int[32];
    Cutout[] _cutouts = new Cutout[1000];
    public int VariantCount => 9;
    public int FrameCount => VariantCount * 2;
    public record struct Cutout(Point TilePosition, int Frame);
    public override bool IsCaveLayer()
    {
        return true;
    }
    public override void OnEnterWorld()
    {
        base.OnEnterWorld();
        RerollCutouts();
    }

    void RerollCutouts()
    {
        _cutouts = new Cutout[1000];
        for (var i = 0; i < _cutouts.Length; i++)
        {
            ref var ct = ref _cutouts[i];
            ct.TilePosition = new Point(
                MRand.Next(0, Main.maxTilesX),
                MRand.Next((int)Main.worldSurface, (int)Main.rockLayer));
            for (var a = 0; a < 32; a++)
            {

                var tile = Main.tile[ct.TilePosition];
                if (VeilGen.Density(ct.TilePosition.X, ct.TilePosition.Y, 25) <= 0.18f)
                {
                    break;
                }
                else
                {
                    ct.TilePosition = new Point(
                        MRand.Next(0, Main.maxTilesX),
                        MRand.Next((int)Main.worldSurface, (int)Main.rockLayer));
                }
            }
            ct.Frame = MRand.Next(0, VariantCount);
        }
    }
    public override void Update()
    {
        base.Update();
        if (Main.GameUpdateCount % 15 == 0)
        {
            CalculateCutoutsToDraw();
        }
        if(Main.GameUpdateCount % 15 == 0)
        {
            for (var i = 0; i < _drawBufferLength; i++)
            {
                if (!MRand.NextBool(16))
                    continue;
                ref var index = ref _drawBuffer[i];
                ref var ct = ref _cutouts[index];
                var pos = ct.TilePosition.ToWorldCoordinates();
                GodrayRenderer godrayRenderer = ModContent.GetInstance<GodrayRenderer>();
                Vector2 centerPos = pos;
                centerPos += new Vector2(256, 444);
              //  centerPos.Y += 128;
                godrayRenderer.AddGodrayParticle(centerPos + Main.rand.NextVector2Circular(128, 8));
            }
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
        var t = 0;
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
        if (Main.mouseRight)
        {
            RerollCutouts();
        }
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

                            var leftTex = (float)tx / (float)tw;
                            var rightTex = (float)(tx + maxSecSize) / (float)tw;
                            var topTex = (float)ty / (float)th;
                            var bottomTex = (float)(ty + maxSecSize) / (float)th;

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

            BlendState SubtractSprite = new BlendState
            {
                AlphaSourceBlend = Blend.SourceAlpha,
                AlphaDestinationBlend = Blend.One,
                AlphaBlendFunction = BlendFunction.ReverseSubtract,
                ColorSourceBlend = Blend.SourceAlpha,
                ColorDestinationBlend = Blend.One,
                ColorBlendFunction = BlendFunction.ReverseSubtract
            };

            spriteBatch.Begin(SpriteSortMode.Deferred, blendState: SubtractSprite);
            var holeCutout = AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutout.Asset;
            var cutoutDrawer = SpritebatchDrawer.FromTextureWhite(holeCutout);


            for(var i = 0; i < _drawBufferLength; i++)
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
        var outlineColor = Color.DarkGreen.Darken(0.85f);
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





        var outlinePass = AssetReferences.Assets.Effects.Generic.Outliner.CreatePixelPass();
        outlinePass.Parameters.texelSize = rt.Target.GetTexelSize() * 2;
        outlinePass.Apply();

        spriteBatch.Begin(
            SpriteSortMode.Deferred,
            BlendState.AlphaBlend,
            SamplerState.PointClamp,
            DepthStencilState.None,
            Main.Rasterizer,
            outlinePass.Shader);
        spriteBatch.Draw(rt, Vector2.Zero, null, outlineColor, 0, Vector2.Zero, 1, SpriteEffects.None, 0);
        spriteBatch.End();

        spriteBatch.Begin(oldParameters);
        //throw new NotImplementedException();
    }

    public override bool IsActive()
    {
        return Main.LocalPlayer.ZoneNormalUnderground;
    }
}
