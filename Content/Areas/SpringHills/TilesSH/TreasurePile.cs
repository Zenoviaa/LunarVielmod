using Stellamod.Content.Areas.SpringHills.Items;
using Stellamod.Content.CommonMaterials;
using Stellamod.Content.Currencies;
using Stellamod.Core.Particles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;


namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class TreasurePile : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.TreasurePile.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.tileFrameImportant[Type] = true;
        Main.tileNoFail[Type] = true;
        Main.tileObsidianKill[Type] = true;
        Main.tileLighted[Type] = true;

        DustType = DustID.Grass;


        TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
        TileObjectData.newTile.Height = 3;
        TileObjectData.newTile.Width = 5;
        TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16 };
        TileObjectData.newTile.StyleWrapLimit = 2; //not really necessary but allows me to add more subtypes of chairs below the example chair texture
        TileObjectData.newTile.StyleMultiplier = 2; //same as above
        TileObjectData.newTile.StyleHorizontal = true;
        TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
        TileObjectData.addTile(Type);

        AddMapEntry(new Color(236, 160, 48));
    }
    
    public override bool KillSound(int i, int j, bool fail)
    {

        return base.KillSound(i, j, fail);
    }

    public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        base.KillTile(i, j, ref fail, ref effectOnly, ref noItem);
        if (!fail)
        {
            int frameWidth = 16 * 5;
            int frameHeight = 16 * 3;
            var tile = Main.tile[i, j];
            var pos = Vector2.TileToWorldCenter(i, j);
            if (tile.TileFrameX % frameWidth == 0 && tile.TileFrameY % frameHeight == 0)
            {
                var sound = AssetReferences.Assets.Sounds.PrimeMagicCast1.Asset;
                SoundEngine.PlaySound(sound, pos);
            }

            for(var k = 0; k < 18; k++)
            {
                PS.IvynLeaf.Spawn(new()
                {
                    position = pos + Rnd.NextVector2Circular(32, 32),
                    velocity = Rnd.NextVector2Circular(3, 3) + new Vector2(0, -6),
                    timeLeft = Rnd.Next(45, 180),
                    scale = Rnd.NextFloat(0.5f, 1.2f),
                    rotation = Rnd.NextFloat() * 6.28f,
                });
            }
        }
    }

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
    {
        base.ModifyLight(i, j, ref r, ref g, ref b);
        r += 1f;
        g += 1f;
        b += 1f;
    }

    public override IEnumerable<Item> GetItemDrops(int i, int j)
    {
        var rand = Main.rand;
        yield return new Item(ModContent.ItemType<RuinMedal>(), rand.Next(1, 3));
        yield return new Item(ModContent.ItemType<IvythornBerry>(), rand.Next(1, 3));
        if (rand.NextBool(5))
            yield return new Item(ModContent.ItemType<Ivythorn>(), rand.Next(1, 4));
        if (rand.NextBool(10))
        {
            var randIndex = rand.Next(4);
            switch (randIndex)
            {
                case 0:
                    yield return new Item(ItemID.Daybloom, rand.Next(1, 3));
                    break;
                case 1:
                    yield return new Item(ItemID.Moonglow, rand.Next(1, 4));
                    break;
                case 2:
                    yield return new Item(ItemID.Waterleaf, rand.Next(1, 4));
                    break;
                case 3:
                    yield return new Item(ItemID.Blinkroot, rand.Next(1, 4));
                    break;
            }



        }

    }

    public override void EmitParticles(int i, int j, Tile tile, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
    {
        base.EmitParticles(i, j, tile, tileFrameX, tileFrameY, tileLight, visible);
        if (visible && Rnd.NextBool(32))
        {
            var pos = Vector2.TileToWorldCenter(i, j);
            pos += Rnd.NextVector2Circular(4);
            pos.X -= 24;
            PS.TreasureSparkle.Spawn(new()
            {
                position = pos,
                timeLeft = 80,
                scale = 1f,
                velocity = new Vector2(0, 0.2f),
            });
        }
    }

    public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {

        // Since this tile does not have the hovering part on its sheet, we have to animate it ourselves
        // Therefore we register the top-left of the tile as a "special point"
        // This allows us to draw things in SpecialDraw
        int frameWidth = 16 * 5;
        int frameHeight = 16 * 3;
        if (drawData.tileFrameX % frameWidth == 0 && drawData.tileFrameY % frameHeight == 0)
        {

            Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
        }
    }

    public virtual Vector2 DrawOffset()
    {
        return Vector2.Zero;
    }

    public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
    {
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset);
        drawer.color = Lighting.GetColor(i, j);
        drawer.CenterOrigin();
        drawer.rotation = ExtraMath.Osc(-0.05f, 0.05f, offset: i);
        drawer.worldPosition = Vector2.TileToWorldOffscreenFix(i, j);
        drawer.worldPosition += new Vector2(10, 38);
        drawer.scale *= 0.5f * ExtraMath.Osc(0.6f, 1f);
        drawer.color = Color.Gold * 0.08f;
        drawer.color.A = 0;
        spriteBatch.Draw(drawer);

        drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.SpringHills.Tiles.TreasurePile_Outline.Asset);
        drawer.color = Lighting.GetColor(i, j);
        drawer.CenterOrigin();
      //  drawer.rotation = ExtraMath.Osc(-0.05f, 0.05f, offset: i);
        drawer.worldPosition = Vector2.TileToWorldOffscreenFix(i, j);
        drawer.worldPosition += new Vector2(38, 27);
      //  drawer.scale *= 0.5f * ExtraMath.Osc(0.6f, 1f);
        drawer.color = Color.LightGreen * ExtraMath.Osc(0.6f, 1f, speed: 6);
        
        spriteBatch.Draw(drawer);
    }
}
