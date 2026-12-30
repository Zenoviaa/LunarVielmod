using ReLogic.Content;
using Stellamod.Content.Biomes;
using Stellamod.Core.BackgroundRendering;
using System;
using Terraria;
using Terraria.ID;

namespace Stellamod.Content.Areas.SpringHills;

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
        if (Main.LocalPlayer.ZoneDesert)
            return false;
        BiomePlayer biomePlayer = Main.LocalPlayer.GetModPlayer<BiomePlayer>();
        bool isActive = biomePlayer.ZoneForest || biomePlayer.ZoneSpringHills || biomePlayer.ZoneEveroseVillage || Main.LocalPlayer.GetModPlayer<MyPlayer>().ZoneVillage;
        return isActive;
    }
}
