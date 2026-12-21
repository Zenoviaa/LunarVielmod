using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class GlowingMossBerryPlayer : ModPlayer
{
    public int GlowingMossedBuff
    {
        get
        {
            if (field == 0)
            {
                field = ModContent.BuffType<GlowingMossed>();
            }
            return field;
        }
    }
    public int GlowingMossBerryType
    {
        get
        {
            if (field == 0)
            {
                field = ModContent.TileType<GlowingMossBerry>(); ;
            }
            return field;
        }
    }
    bool IsTouchingGlowingMossBerry()
    {
        var centerTile = Player.Center.ToTileCoordinates();
        var topTile = centerTile + new Point(0, -1);
        var bottomTile = centerTile + new Point(0, 1);

        centerTile = TileUtilities.Clamp(centerTile);
        topTile = TileUtilities.Clamp(topTile);
        bottomTile = TileUtilities.Clamp(bottomTile);

        var ctile = Main.tile[centerTile];
        var ttile = Main.tile[topTile];
        var btile = Main.tile[bottomTile];

        bool IsMatchin(Tile tile)
        {
            return tile.HasTile && tile.TileType == GlowingMossBerryType;
        }
        return IsMatchin(ctile) || IsMatchin(ttile) || IsMatchin(btile);

    }

    void SplatEffect()
    {
        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Player.Center, TriColorPalette.BlueBerry, new Vector2(4, 12));
        fac.particleCount *= 3;
        ParticleUtils.CreateSwirlingDustCircle(fac);
        var wiggle = AssetReferences.Assets.Sounds.WigglerShot3.Asset with { PitchVariance = 0.6f, Volume = 0.6f };
        SoundEngine.PlaySound(wiggle, Player.position);
    }

    public override void PostUpdateMiscEffects()
    {
        base.PostUpdateMiscEffects();

        if (IsTouchingGlowingMossBerry())
        {
            if (!Player.HasBuff(GlowingMossedBuff))
            {
                SplatEffect();
            }
            Player.AddBuff(GlowingMossedBuff, 2);
        }

    }
}

public class GlowingMossed : ModBuff
{
    public override string Texture => AssetReferences.Assets.Textures.Buffs.GlowingMossed.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.debuff[Type] = true;
        BuffID.Sets.TimeLeftDoesNotDecrease[Type] = true;
    }

    public override void Update(Player player, ref int buffIndex)
    {
        base.Update(player, ref buffIndex);
        if (player.wet || player.lavaWet)
        {
            player.DelBuff(buffIndex);
        }
        Lighting.AddLight(player.Center, new Vector3(0.4f, 0.4f, 2f));
        if (MRand.NextBool(4))
        {
            var pos = player.position;
            pos.X += MRand.Next(0, player.width);
            pos.Y += MRand.Next(0, player.height);
            PS.MossDrop.Spawn(new()
            {
                position = pos,
                timeLeft = 80,
                velocity = new Vector2(0, 1),
            });
        }
    }
}

public class GlowingMossBerry : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.GlowingMossBerry.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.tileFrameImportant[Type] = true;
        Main.tileNoFail[Type] = true;
        Main.tileObsidianKill[Type] = true;
        Main.tileLighted[Type] = true;

        DustType = DustID.Grass;
        MineResist = 2f;
        MinPick = 100;

        TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
        TileObjectData.newTile.Height = 4;
        TileObjectData.newTile.Width = 5;
        TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16 };
        TileObjectData.newTile.StyleWrapLimit = 2; //not really necessary but allows me to add more subtypes of chairs below the example chair texture
        TileObjectData.newTile.StyleMultiplier = 2; //same as above
        TileObjectData.newTile.StyleHorizontal = true;
        TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
        TileObjectData.addTile(Type);

        AddMapEntry(new Color(148, 18, 26));
    }
    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
    {
        base.ModifyLight(i, j, ref r, ref g, ref b);
        r += 1f;
        g += 1f;
        b += 1f;
    }

    public override void EmitParticles(int i, int j, Tile tile, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
    {
        base.EmitParticles(i, j, tile, tileFrameX, tileFrameY, tileLight, visible);
        if (visible && MRand.NextBool(32))
        {
            var pos = Vector2.TileToWorldCenter(i, j);
            pos += MRand.NextVector2Circular(4);
            pos.X -= 24;
            PS.MossDrop.Spawn(new()
            {
                position = pos,
                timeLeft = 80,
                velocity = new Vector2(0, 1),
            });
        }
    }

    public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {

        // Since this tile does not have the hovering part on its sheet, we have to animate it ourselves
        // Therefore we register the top-left of the tile as a "special point"
        // This allows us to draw things in SpecialDraw
        int frameWidth = 16 * 5;
        int frameHeight = 16 * 4;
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
        var  drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset);
        drawer.color = Lighting.GetColor(i, j);
        drawer.CenterOrigin();
        drawer.rotation = ExtraMath.Osc(-0.05f, 0.05f, offset: i);
        drawer.worldPosition = Vector2.TileToWorldOffscreenFix(i, j);
        drawer.worldPosition += new Vector2(10, 38);
        drawer.scale *= 0.5f * ExtraMath.Osc(0.6f, 1f);
        drawer.color = Color.Blue * 0.35f;
        drawer.color.A = 0;
        spriteBatch.Draw(drawer);

        drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.SpringHills.Tiles.GlowingMossBerry_Bulb.Asset);

        drawer.color = Lighting.GetColor(i, j);
        drawer.TopCenterOrigin();
        drawer.rotation = ExtraMath.Osc(-0.05f, 0.05f, offset: i);
        drawer.worldPosition = Vector2.TileToWorldOffscreenFix(i, j);
        drawer.worldPosition += new Vector2(12, 4);
        spriteBatch.Draw(drawer);

    }



}
