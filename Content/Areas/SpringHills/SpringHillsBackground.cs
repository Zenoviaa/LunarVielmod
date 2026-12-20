using ReLogic.Content;
using Stellamod.Content.Biomes;
using Stellamod.Core.BackgroundRendering;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Core.Shaders;
using Stellamod.WorldG;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.Graphics;
using Terraria.Utilities;
using static Terraria.GameContent.Animations.IL_Actions.Sprites;

namespace Stellamod.Content.Areas.SpringHills;

public class SpringHillsCaveWall : ABackground
{
    int _drawBufferLength;
    int[] _drawBuffer;
    Cutout[] _cutouts;
    public int VariantCount => 4;
    public int FrameCount => VariantCount * 2;
    public record struct Cutout(Point TilePosition, int Frame);
    public override bool IsCaveLayer()
    {
        return true;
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
        _drawBuffer ??= new int[32];
        _cutouts ??= new Cutout[1000];
        if (_cutouts[0].TilePosition == Point.Zero)
        {
            for(var i = 0; i < _cutouts.Length; i++)
            {
                ref var ct = ref _cutouts[i];
                ct.TilePosition = new Point(
                    MRand.Next(0, Main.maxTilesX),
                    MRand.Next((int)Main.worldSurface, (int)Main.rockLayer));
                for(var a = 0; a < 16; a++)
                {

                    var tile = Main.tile[ct.TilePosition];
                    if (VeilGen.Density(ct.TilePosition.X, ct.TilePosition.Y, 25) < 0.75f)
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

        if(Main.GameUpdateCount % 15 == 0)
        {
            CalculateCutoutsToDraw();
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
            //    Main.NewText(xLoops);

            //I have no clue why the tilebatch is not working, people keep saying to use it, but I just tried and absolutely nothing
            //so I'm just handling the batching myself and drawing the quads manually
            //might just make my own batch later

            var batch = new List<VertexPositionColorTexture>();
            var draws = 0;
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
                            drawer.scale *= scale;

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


                            /*
                            var spriteSize = new Vector2(256, 256);
                            var texelSize = Vector2.One / new Vector2(tw, th);
                            leftTex *= spriteSize.X * texelSize.X;
                            rightTex *= spriteSize.X * texelSize.X;
                            topTex *= spriteSize.Y * texelSize.Y;
                            bottomTex *= spriteSize.Y * texelSize.Y;
                            */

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
                cutoutDrawer.VerticalFrame(ct.Frame, FrameCount);
                cutoutDrawer.CenterOrigin();
                cutoutDrawer.worldPosition = ct.TilePosition.ToWorldCoordinates();
                spriteBatch.Draw(cutoutDrawer);
            }

            spriteBatch.End();

            cutoutDrawer.color = Color.DarkGreen.Darken(0.85f);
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


         
            
                
            

            spriteBatch.Begin(oldParameters);
            spriteBatch.Draw(rt, Vector2.Zero, Color.White);
        }
       
        //throw new NotImplementedException();
    }

    public override bool IsActive()
    {
        return Main.LocalPlayer.ZoneNormalUnderground;
    }
}
public class SpringHillsBackground : ABackground
{
    float CalculateReferenceY()
    {
        var surfaceWorld = (float)Main.worldSurface;
        surfaceWorld *= 16;
        var SnapParallaxY = surfaceWorld - 2430;
        var ParallaxReferenceY = SnapParallaxY - 384;
        return ParallaxReferenceY;
    }

    float CalculateYParallaxOffset(float screenYStart, float parallaxYFactor, float referenceY)
    {
        float y = -screenYStart * 512;
        var diffParallaxY = referenceY - Main.Camera.Center.Y;
        var dist = MathF.Abs(diffParallaxY);
        var factor = EasingFunction.InOutSine(dist / 666F);
        var diffDrawY = diffParallaxY * factor;
        if (diffDrawY > 0)
            diffDrawY *= 1f;
        else
            diffDrawY *= 0;

        var snappingParallaxY = (float)(diffDrawY * parallaxYFactor);
        var newY = snappingParallaxY;
        y += newY;
        return y;
    }

    float Offset => 20;
    void DrawBackgroundLayer(SpriteBatch spriteBatch, in BackgroundDrawing draw, Asset<Texture2D> background, int frame, int frameCount, float scale, float parallaxX, float parallaxY, Vector2 drawOffset, float depth)
    {
        var drawPosition = Main.screenPosition;
        var xLoops = draw.CalculateXLoops(background.Width());
        parallaxY = 0.1f;
        var offset = CalculateYParallaxOffset(0.7f, parallaxY, CalculateReferenceY());
        offset += 360;
        float nightDepth = AtmosphereOverhaul.GetDarkness();

        for (var x = -1; x < xLoops; x++)
        {
            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(background, drawPosition);
            drawer.drawOrigin = Vector2.Zero;
            drawer.scale *= scale;
            drawer.worldPosition += new Vector2(-draw.cameraMovement.X * parallaxX % (drawer.Width * scale), 0);
            drawer.worldPosition.X += drawer.Width * scale * x;
            drawer.worldPosition.Y += offset;
            drawer.worldPosition.Y += Offset;
            drawer.worldPosition += drawOffset;

            Color drawColor = new Color(depth, nightDepth, 1f, draw.opacity);
            drawer.color = drawColor;
            drawer.VerticalFrame(frame, frameCount);
            Main.spriteBatch.Draw(drawer);
        }
    }

    public override void Draw(SpriteBatch spriteBatch, in BackgroundDrawing draw)
    {
        var pass = AssetReferences.Assets.Effects.Generic.Tint.CreatePixelPass();
        pass.Parameters.skyColor = AtmosphereOverhaul.ColorOfBackgroundDepthFade.ToVector4();
        pass.Apply();

        float sizeUp = 2f;


        using (spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader }))
        {
            DrawBackgroundLayer(spriteBatch, draw, AssetReferences.Assets.Textures.Backgrounds.SpringHills.Asset, 2, 4, scale: sizeUp, parallaxX: 0.06f, parallaxY: 0.1f, drawOffset: Vector2.Zero, 0.8f);
            DrawBackgroundLayer(spriteBatch, draw, AssetReferences.Assets.Textures.Backgrounds.SpringHills.Asset, 1, 4, scale: sizeUp, parallaxX: 0.09f, parallaxY: 0.165f, drawOffset: Vector2.Zero, 0.6f);
            DrawBackgroundLayer(spriteBatch, draw, AssetReferences.Assets.Textures.Backgrounds.SpringHills.Asset, 0, 4, scale: sizeUp, parallaxX: 0.12f, parallaxY: 0.25f, drawOffset: Vector2.Zero, 0.3f);
            DrawBackgroundLayer(spriteBatch, draw, AssetReferences.Assets.Textures.Backgrounds.SpringHills.Asset, 3, 4, scale: sizeUp, parallaxX: 0.1f, parallaxY: 0.25f, drawOffset: new Vector2(0, 533 * sizeUp), 0.1f);
        }




    }

    public override bool IsActive()
    {

        BiomePlayer biomePlayer = Main.LocalPlayer.GetModPlayer<BiomePlayer>();
        bool isActive = biomePlayer.ZoneForest || biomePlayer.ZoneSpringHills || biomePlayer.ZoneEveroseVillage || Main.LocalPlayer.GetModPlayer<MyPlayer>().ZoneVillage;
        return isActive;
    }
}
