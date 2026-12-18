using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpecialTiles.EffectTiles;


public class FogSpawnerTile : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.Ambient.FogSpawnerTile.KEY;
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = false;
        LocalizedText name = CreateMapEntryName();
        AddMapEntry(new Color(178, 163, 190), name);
        MineResist = 1f;
        MinPick = 145;
    }

    public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {
        base.DrawEffects(i, j, spriteBatch, ref drawData);
        if (Main.gameInactive)
            return;

        if (MRand.NextBool(8))
        {
            AtmosphereOverhaul.NewMist(Vector2.TileToWorldCenter(i, j) + MRand.NextVector2Circular(256, 256));
        }
        if (MRand.NextBool(8))
        {
            AtmosphereOverhaul.NewBit(Vector2.TileToWorldCenter(i, j) + MRand.NextVector2Circular(256, 256), MRand.NextVector2Circular(2, 2) + new Vector2(0, -2));
        }
    }
}


public class FogSpawnerBlock : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Ambient.FogSpawnerBlock.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;
    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<FogSpawnerTile>());
    }
}
public class BackFogSpawnerTile : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.Ambient.FogSpawnerTile.KEY;
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = false;
        LocalizedText name = CreateMapEntryName();
        AddMapEntry(new Color(178, 163, 190), name);
        MineResist = 1f;
        MinPick = 145;
    }

    public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {
        base.DrawEffects(i, j, spriteBatch, ref drawData);
        if (Main.gameInactive)
            return;
        if (MRand.NextBool(8))
        {
            AtmosphereOverhaul.NewBackMist(Vector2.TileToWorldCenter(i, j) + MRand.NextVector2Circular(256, 256));
        }
    }
}


public class BackFogSpawnerBlock : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Ambient.FogSpawnerBlock.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;
    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<BackFogSpawnerTile>());
    }
}