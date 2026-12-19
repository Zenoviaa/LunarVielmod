using ReLogic.Content;
using Stellamod.Content.Biomes;
using Stellamod.Core.BackgroundRendering;
using Stellamod.Core.Shaders;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.Graphics;
using static Terraria.GameContent.Animations.IL_Actions.Sprites;

namespace Stellamod.Content.Areas.SpringHills;

public class SpringHillsCaveWall : ABackground
{
    public override bool IsCaveLayer()
    {
        return true;
    }

    public override void Draw(SpriteBatch spriteBatch, in BackgroundDrawing draw)
    {

        spriteBatch.EndOut(out var oldParameters);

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
        for (var x = -1; x < xLoops; x++)
        {
            for (var y = -1; y < yLoops; y++)
            {
                primCount += 2;
                var drawer = SpritebatchDrawer.FromTextureGetLightingColor(tex, drawPosition);
                drawer.drawOrigin = Vector2.Zero;
                drawer.scale *= scale;

                var w = drawer.Width;
                var h = drawer.Height;
                drawer.worldPosition = drawPosition;

                drawer.worldPosition.X += -draw.cameraMovement.X * parallaxX % (w * scale);
                drawer.worldPosition.Y += -draw.cameraMovement.Y * parallaxY % (h * scale);
                drawer.worldPosition.X += w * scale * x;
                drawer.worldPosition.Y += h * scale * y;

                var tlPosition = drawer.worldPosition;
                var trPosition = drawer.worldPosition + new Vector2(w, 0);
                var blPosition = drawer.worldPosition + new Vector2(0, h);
                var brPosition = drawer.worldPosition + new Vector2(w, h);

                //drawer.sourceRect = new Rectangle((int)tx, (int)ty, 16, 16);
                Color topLeft = Lighting.GetColor(drawer.worldPosition.ToTileCoordinates());
                Color topRight = Lighting.GetColor((drawer.worldPosition + new Vector2(w, 0)).ToTileCoordinates());
                Color bottomLeft = Lighting.GetColor((drawer.worldPosition + new Vector2(0, h)).ToTileCoordinates());
                Color bottomRight = Lighting.GetColor((drawer.worldPosition + new Vector2(w, h)).ToTileCoordinates());

                var darkeningColor = Color.Gray;
                topLeft = topLeft.MultiplyRGB(darkeningColor);
                topRight = topRight.MultiplyRGB(darkeningColor);
                bottomLeft = bottomLeft.MultiplyRGB(darkeningColor);
                bottomRight = bottomRight.MultiplyRGB(darkeningColor);

                topLeft *= draw.opacity;
                topRight *= draw.opacity;
                bottomLeft *= draw.opacity;
                bottomRight *= draw.opacity;
                Color drawColor = Lighting.GetColor(drawer.worldPosition.ToTileCoordinates());
                drawer.color = drawColor * draw.opacity;
                var vertexColors = new VertexColors(topLeft, topRight, bottomRight, bottomLeft);

                VertexPositionColorTexture tl = new VertexPositionColorTexture(new(tlPosition, 0), topLeft, new Vector2(0, 0));
                VertexPositionColorTexture tr = new VertexPositionColorTexture(new(trPosition, 0), topRight, new Vector2(1, 0));
                VertexPositionColorTexture bl = new VertexPositionColorTexture(new(blPosition, 0), bottomLeft, new Vector2(0, 1));
                VertexPositionColorTexture br = new VertexPositionColorTexture(new(brPosition, 0), bottomRight, new Vector2(1, 1));

                batch.Add(tl);
                batch.Add(tr);
                batch.Add(bl);
                batch.Add(br);
                //   tileBatch.Draw(drawer.texture, drawer.worldPosition - Main.screenPosition + new Vector2(Main.offScreenRange, Main.offScreenRange), null, vertexColors, Vector2.Zero, 1f, SpriteEffects.None);
                //spriteBatch.Draw(drawer);
                // var colors = Lighting.get
                //   tileBatch.Draw(drawer.texture, drawer.worldPosition - Main.screenPosition, );
            }

        }
        var pass = AssetReferences.Assets.Effects.Generic.CaveBackground.CreatePrimitivesPass();
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
        pass.Parameters.spriteSampler = new()
        {
            Texture = tex.Value,
            Sampler = SamplerState.PointClamp
        };
        pass.Apply();
        Main.graphics.GraphicsDevice.BlendState = BlendState.AlphaBlend;
        Main.graphics.GraphicsDevice.Textures[0] = tex.Value;
        DrawUtilities.DrawUserIndexedPrimitivesWithEffect(batch.ToArray(), DrawUtilities.Indices, primCount, pass.Shader);
        


        spriteBatch.Begin(oldParameters);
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
