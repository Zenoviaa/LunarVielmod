using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.CutawayHoleSystem;


[Autoload(Side = ModSide.Client)]
public class CutawayHolePreview : ModSystem
{
    public override void PostDrawTiles()
    {
        base.PostDrawTiles();
        if(Main.LocalPlayer.HeldItem.ModItem is ACutawayHoleItem holeItem)
        {
            Main.spriteBatch.Begin();
            foreach(CutawayHoleSystem.StampData data in CutawayHoleSystem.Instance)
            {
                var item = CutawayHoleLoader.Items[data.data.Type];
                var drawer = SpritebatchDrawer.FromTextureWhite(item.CutawayHoleTextureAsset);
                drawer.VerticalFrame(data.data.Frame, item.VariantCount);
                drawer.CenterOrigin();
                drawer.worldPosition = data.tilePoint.ToWorldCoordinates();
                drawer.color = Color.Red * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
                Main.spriteBatch.Draw(drawer);
            }
            foreach (CutawayHoleSystem.StampData data in CutawayHoleSystem.Instance)
            {
                var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
                //drawer.VerticalFrame(data.data.Frame, item.VariantCount);
                drawer.CenterOrigin();
                drawer.worldPosition = data.tilePoint.ToWorldCoordinates();
                drawer.color = Color.White * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
                Main.spriteBatch.Draw(drawer);
            }
            var item2 = CutawayHoleLoader.Items[holeItem.TypeToPlace];
            var drawer2 = SpritebatchDrawer.FromTextureWhite(item2.CutawayHoleTextureAsset);
            drawer2.VerticalFrame(holeItem.FrameToPlace, item2.VariantCount);
            drawer2.CenterOrigin();
            drawer2.worldPosition = Main.MouseWorld.ToTileCoordinates().ToWorldCoordinates();
            drawer2.color = Color.Green * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
            Main.spriteBatch.Draw(drawer2);
            Main.spriteBatch.End();
        }
        if (Main.LocalPlayer.HeldItem.ModItem is CutawayHoleEraser eraser)
        {
            Main.spriteBatch.Begin();
            foreach (CutawayHoleSystem.StampData data in CutawayHoleSystem.Instance)
            {
                var item = CutawayHoleLoader.Items[data.data.Type];
                var drawer = SpritebatchDrawer.FromTextureWhite(item.CutawayHoleTextureAsset);
                drawer.VerticalFrame(data.data.Frame, item.VariantCount);
                drawer.CenterOrigin();
                drawer.worldPosition = data.tilePoint.ToWorldCoordinates();
                drawer.color = Color.Red * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
                Main.spriteBatch.Draw(drawer);
            }
            foreach (CutawayHoleSystem.StampData data in CutawayHoleSystem.Instance)
            {
                var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
                //drawer.VerticalFrame(data.data.Frame, item.VariantCount);
                drawer.CenterOrigin();
                drawer.worldPosition = data.tilePoint.ToWorldCoordinates();
                drawer.color = Color.White * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
                Main.spriteBatch.Draw(drawer);
            }

            var drawer2 = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
            drawer2.CenterOrigin();
            drawer2.worldPosition = Main.MouseWorld.ToTileCoordinates().ToWorldCoordinates();
            drawer2.color = Color.Green * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
            Main.spriteBatch.Draw(drawer2);
            Main.spriteBatch.End();
        }

    }
}
