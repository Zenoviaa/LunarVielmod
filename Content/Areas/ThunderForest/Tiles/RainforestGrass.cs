using Stellamod.Content.Areas.PunkerTown.TilesPT;
using Stellamod.Core.Grass;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.ThunderForest;


public class RainforestGrass : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.Rainforest.Tiles.RainforestGrass.KEY;
    public override void SetStaticDefaults()
    {

        TileID.Sets.JungleBiome[Type] = 1;
        TileID.Sets.Grass[Type] = true;
        TileID.Sets.NeedsGrassFraming[Type] = false;
        GrassTileSystem.RegisterGrassyTile<TallGrass>(Type);

        Main.tileSolid[Type] = true;
        Main.tileMergeDirt[Type] = true;

        //idk if i actually need to do both of these but better safe than sorry
        Main.tileMerge[Type][TileID.Mud] = true;
        Main.tileMerge[TileID.Mud][Type] = true;

        Main.tileMerge[Type][TileID.JungleGrass] = true;
        Main.tileMerge[TileID.JungleGrass][Type] = true;

        Main.tileMerge[Type][TileID.Grass] = true;
        Main.tileMerge[TileID.Grass][Type] = true;


        Main.tileBlockLight[Type] = true;
        RegisterItemDrop(ModContent.ItemType<RainforestGrassBlock>());
        // DustType = Main.rand.Next(110, 113);

        MineResist = 1f;
        MinPick = 25;

        AddMapEntry(new Color(110, 74, 51));
    }

    public override void NumDust(int i, int j, bool fail, ref int num)
    {
        num = fail ? 1 : 3;
    }
    public override bool CanExplode(int i, int j) => false;
}

public class RainforestGrassBlock : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Rainforest.Tiles.RainforestGrassBlock.KEY;
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<RainforestGrass>());
    }
}