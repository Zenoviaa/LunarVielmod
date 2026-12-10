using Stellamod.WorldG;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static System.Net.Mime.MediaTypeNames;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;


public class LushTreeStump : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.LushTreeStump.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        LocalizedText name = CreateMapEntryName();
        TileID.Sets.IsATreeTrunk[Type] = true;
        Main.tileAxe[Type] = true;
        AddMapEntry(new Color(169, 200, 93), name);
        RegisterItemDrop(ItemID.Wood);
    }
    public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        base.KillTile(i, j, ref fail, ref effectOnly, ref noItem);

        if (fail || effectOnly)
            return;

        Framing.GetTileSafely(i, j).HasTile = false;
        var upTile = Framing.GetTileSafely(i, j - 1);
        var leftTile = Framing.GetTileSafely(i - 1, j);
        var rightTIle = Framing.GetTileSafely(i + 1, j);
        bool up = upTile.TileType == Type;
        bool left = leftTile.TileType == Type;
        bool right = rightTIle.TileType == Type;
        if (up)
            WorldGen.KillTile(i, j - 1);
        if (left)
            WorldGen.KillTile(i - 1, j);
        if(right)
            WorldGen.KillTile(i + 1, j);

    }

    public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
    {
        short x = 0;
        short y = 0;

        bool left = Framing.GetTileSafely(i - 1, j).TileType == Type;
        bool right = Framing.GetTileSafely(i + 1, j).TileType == Type;
        bool up = Framing.GetTileSafely(i, j - 1).TileType == Type;
        bool down = Framing.GetTileSafely(i, j + 1).TileType == Type;


        if (!down && right && up && !left)
        {
            y = 18 * 2;
            x = 0;
        }
        else if (!left && right && up && down)
        {
            y = 18 * 1;
            x = 0;
        }
        else if (!up && !left && down && right)
        {
            x = 0;
            y = 0;
        }
        else if (!up && left && right && down)
        {
            y = 0;
            x = 18;
        }
        else if (!up && !right && left && down)
        {
            x = 18 * 2;
            y = 0;
        }
        else if (up && !right && left && down)
        {
            x = 18 * 2;
            y = 18;
        }
        else if (up && left && !right && !down)
        {
            x = 18 * 2;
            y = 18 * 2;
        }
        else if (!down && left && right && up)
        {
            x = 18;
            y = 18 * 2;
        }
        else
        {
            x = 18;
            y = 18;
        }
        Tile tile = Framing.GetTileSafely(i, j);
        tile.TileFrameX = x;
        tile.TileFrameY = y;
        return false;
    }
}

public class LushTreeTop : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.LushTreeTop.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        LocalizedText name = CreateMapEntryName();
        TileID.Sets.IsATreeTrunk[Type] = true;
        Main.tileAxe[Type] = true;
        AddMapEntry(new Color(169, 200, 93), name);
        RegisterItemDrop(ItemID.Wood);
    }

    private float GetLeafSway(float offset, float magnitude, float speed)
    {
        return (float)Math.Sin(Main.GameUpdateCount * speed + offset) * magnitude;
    }

    public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {
        base.DrawEffects(i, j, spriteBatch, ref drawData);
        Main.instance.TilesRenderer.AddSpecialLegacyPoint(new Point(i, j));
    }
    public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
    {
        return true;
    }

    public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
    {
        Vector2 pos = Vector2.TileToWorldOffscreenFix(i, j); //(new Vector2(i, j) + VeilGen.TileAdj) * 16;
        var tex = TextureAssets.Tile[Type].Value;
        var drawer = SpritebatchDrawer.FromTextureWhite(tex);
        drawer.color = Lighting.GetColor(i, j);
        drawer.worldPosition = pos;

        var hash = new Point(i, j).GetHashCode();
        var frame = (int)ExtraMath.Osc(0, 2, 0, hash);
        drawer.VerticalFrame(frame, 3);
        drawer.BottomCenterOrigin();
        drawer.rotation = GetLeafSway(3, 0.05f, 0.008f);
        drawer.worldPosition += new Vector2(15, 18);
        spriteBatch.Draw(drawer);
    }
}
public class LushTree : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.LushTree.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        LocalizedText name = CreateMapEntryName();
        TileID.Sets.IsATreeTrunk[Type] = true;
        Main.tileAxe[Type] = true;
        AddMapEntry(new Color(169, 200, 93), name);
        RegisterItemDrop(ItemID.Wood);
    }

    private float GetLeafSway(float offset, float magnitude, float speed)
    {
        return (float)Math.Sin(Main.GameUpdateCount * speed + offset) * magnitude;
    }

    public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
    {
        var hash = new Point(i, j).GetHashCode();
        var osc = ExtraMath.Osc(0f, 1f, speed: 0, hash);
        var drawBranch = osc < 0.25f;
        var flip = osc < 0.075F;
        if (drawBranch && j % 3 == 0)
        {
            Vector2 pos2 = (new Vector2(i + 1, j) + VeilGen.TileAdj) * 16;
            Texture2D tex2 = AssetReferences.Assets.Textures.SpringHills.Tiles.LushTree_Branches.Asset.Value;
            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(tex2, pos2);

            int frame = 0;
            var hash2 = new Point(i + 1, j).GetHashCode();
            var osc2 = ExtraMath.Osc(0f, 1f, speed: 0, hash2);
            if (osc2 < 0.5f)
            {
                frame = 1;
            }

            drawer.VerticalFrame(frame, 2);
            drawer.LeftCenterOrigin();
            drawer.rotation = GetLeafSway(0, 0.25f, 0.01f);
            drawer.color = Lighting.GetColor(i, j);
            if (flip)
            {
                drawer.spriteEffects = SpriteEffects.FlipHorizontally;
                drawer.drawOrigin.X = drawer.Width - drawer.drawOrigin.X;
                drawer.worldPosition.X -= 16;
            }
            spriteBatch.Draw(drawer);
        }

  //      bool left = Framing.GetTileSafely(i - 1, j).TileType == Type;
//        bool right = Framing.GetTileSafely(i + 1, j).TileType == Type;
        bool up = Framing.GetTileSafely(i, j - 1).TileType == Type;
        bool down = Framing.GetTileSafely(i, j + 1).TileType == Type;

        if(up && !down)
        {
            var pos = Vector2.TileToWorldOffscreenFix(i, j);
            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(
                AssetReferences.Assets.Textures.SpringHills.Tiles.LushTreeTrunk.Asset, 
                pos);
            drawer.color = Lighting.GetColor(i, j);
            drawer.worldPosition += new Vector2(11);
            spriteBatch.Draw(drawer);
        }

        return base.PreDraw(i, j, spriteBatch);
    }
    public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        if (fail || effectOnly)
            return;

        Framing.GetTileSafely(i, j).HasTile = false;
        var upTile = Framing.GetTileSafely(i, j - 1);
        bool up = upTile.TileType == Type || upTile.TileType == ModContent.TileType<LushTreeTop>();
        if (up)
            WorldGen.KillTile(i, j - 1);
    }

    public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
    {
        short x = 0;
        short y = 0;

        bool left = Framing.GetTileSafely(i - 1, j).TileType == Type;
        bool right = Framing.GetTileSafely(i + 1, j).TileType == Type;
        bool up = Framing.GetTileSafely(i, j - 1).TileType == Type;
        bool down = Framing.GetTileSafely(i, j + 1).TileType == Type;

        if (up || down)
        {
            x = 0;
            y = (short)(Main.rand.Next(4) * 18);
            if (!down)
            {
                y = 18 * 3;
            }
        }
        else if (right)
        {
            y = 4 * 18;
            x = 0;
        }
        else if (left)
        {
            y = 4 * 18;
            x = 18 * 3;
        }



        Tile tile = Framing.GetTileSafely(i, j);
        tile.TileFrameX = x;
        tile.TileFrameY = y;
        return false;
    }
}
