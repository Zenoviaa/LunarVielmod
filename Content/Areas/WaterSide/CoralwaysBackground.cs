using ReLogic.Content;
using Stellamod.Content.Biomes;
using Stellamod.Core.BackgroundRendering;
using Terraria;

namespace Stellamod.Content.Areas.WaterSide;


public class CoralwaysBackground : ABackground
{

    //  float Offset => 20;
    void DrawBackgroundLayer(SpriteBatch spriteBatch, in BackgroundDrawing draw, Asset<Texture2D> background, int frame, int frameCount, float scale, float parallaxX, float parallaxY)
    {
  
        var drawPosition = Main.screenPosition;
        var xLoops = draw.CalculateXLoops(background.Width());
        var yLoops = draw.CalculateYLoops(background.Height());

        for (var x = -1; x <= xLoops; x++)
        {
            for (var y = -1; y <= yLoops; y++)
            {
                var drawer = SpritebatchDrawer.FromTextureGetLightingColor(background, drawPosition);
                drawer.drawOrigin = Vector2.Zero;
                drawer.scale *= scale;
                drawer.VerticalFrame(frame, frameCount);
                drawer.worldPosition += new Vector2(
                    (-draw.cameraMovement.X * parallaxX - drawer.Width * 1.25F) % (drawer.Width * scale),
                    (-draw.cameraMovement.Y * parallaxX - drawer.Height * 1.25F) % (drawer.Height * scale));

                drawer.worldPosition.X += drawer.Width * scale * x;
                drawer.worldPosition.Y += drawer.Height * scale * y;

                drawer.color = Color.White * draw.opacity;
//                drawer.color = Color.White;
            
                Main.spriteBatch.Draw(drawer);
            }
        }
    }

    public override void Draw(SpriteBatch spriteBatch, in BackgroundDrawing draw)
    {

        DrawBackgroundLayer(spriteBatch, draw, AssetReferences.Assets.Textures.Backgrounds.Coralways.Asset, 2, 3, scale: 2, parallaxX: 0.08f, parallaxY: 0.08f);
        DrawBackgroundLayer(spriteBatch, draw, AssetReferences.Assets.Textures.Backgrounds.Coralways.Asset, 1, 3, scale: 2, parallaxX: 0.11f, parallaxY: 0.11f);
        DrawBackgroundLayer(spriteBatch, draw, AssetReferences.Assets.Textures.Backgrounds.Coralways.Asset, 0, 3, scale: 2, parallaxX: 0.12f, parallaxY: 0.2f);
    }

    public override bool IsActive()
    {
        // return false;
        return Main.LocalPlayer.ZoneHarmonicCoralways;
    }
}
