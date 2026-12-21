using Stellamod.Content.Areas.SpringHills.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class IvythornBerryPlant : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.IvythornBerries.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.tileTable[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileLavaDeath[Type] = true;
        Main.tileFrameImportant[Type] = true;
        Main.tileSolid[Type] = false;
        Main.tileBlockLight[Type] = false;
        RegisterItemDrop(ModContent.ItemType<IvythornBerry>());

        TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.Sunflower, 0));
        TileObjectData.newTile.StyleLineSkip = 9; // This needs to be added to work for modded tiles.
        TileObjectData.addTile(Type);
    }

    public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
    {
        var drawer = SpritebatchDrawer.FromTextureWhite(TextureAssets.Tile[Type]);
        drawer.worldPosition = Vector2.TileToWorldOffscreenFix(i, j);
        drawer.color = Lighting.GetColor(i, j);
        drawer.VerticalFrame(Main.tile[i, j].TileFrameY, 3);
        drawer.BottomCenterOrigin();
        drawer.worldPosition.Y += 16;
        drawer.worldPosition.X += 8;
        drawer.rotation = ExtraMath.Osc(-0.1f, 0.1f, 0.5f, offset: i);
        spriteBatch.Draw(drawer);
        return false;
    }

    public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
    {
        Main.tile[i, j].TileFrameY = (byte)Main.rand.Next(3);

        return false;
    }
}