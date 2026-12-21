using Stellamod.Content.Areas.SpringHills.TilesSH;
using Stellamod.WorldG;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Helpers;

public class TreeGrower : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 62;
        Item.height = 32;
        Item.scale = 0.9f;
        Item.rare = ItemRarityID.Green;
        Item.useTime = 2;
        Item.useAnimation = 2;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.autoReuse = false;
    }
    public override bool AltFunctionUse(Player player)
    {
        return true;
    }
    public override bool? UseItem(Player player)
    {
        int i = (int)Main.MouseWorld.X / 16;
        int j = (int)Main.MouseWorld.Y / 16;
        if (player.altFunctionUse == 2)
        {
            WorldGen.GrowTree(i, j);
        }
        else
        {
            void PlaceBerryPlant()
            {
                var tile = Main.tile[i, j];
                tile.HasTile = true;
                tile.TileFrameX = -1;
                tile.TileFrameY = -1;
                tile.TileType = (ushort)ModContent.TileType<IvythornBerryPlant>();
                WorldGen.TileFrame(i, j);
            }

           // PlaceBerryPlant();
            WorldGen.PlaceObject(i, j, ModContent.TileType<GlowingMossBerry>());
        }

   
        return true;
    }

}
public class TreeGrower2 : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 62;
        Item.height = 32;
        Item.scale = 0.9f;
        Item.rare = ItemRarityID.Green;
        Item.useTime = 2;
        Item.useAnimation = 2;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.autoReuse = false;
    }

    public override bool AltFunctionUse(Player player)
    {
        return true;
    }
    public override bool? UseItem(Player player)
    {
        if(Main.myPlayer == player.whoAmI)
        {
            int i = (int)Main.MouseWorld.X / 16;
            int j = (int)Main.MouseWorld.Y / 16;
            int height = Main.rand.Next(14, 25);

            void PlaceSpringShroom(int x, int y)
            {
                var tile = Main.tile[x, y];
                tile.HasTile = true;
                tile.TileFrameX = -1;
                tile.TileFrameY = -1;
                tile.TileType = (ushort)ModContent.TileType<SpringShroom>();
                WorldGen.TileFrame(x, y);
            }

            PlaceSpringShroom(i, j);
            /*
            if(player.altFunctionUse == 2)
            {
                VeilGen.PlaceTrees2x2<BigLushTree, BigLushTreeTop>(i, j, height);
            }
            else
            {
                height = Main.rand.Next(9, 15);
                VeilGen.PlaceTrees<LushTree, LushTreeTop>(i, j, height);
            }
 


            height += 1;

            if(Main.netMode != NetmodeID.SinglePlayer)
            {
                Point topLeft = new Point();
                topLeft.X = i;
                topLeft.Y = j;
                NetMessage.SendTileSquare(-1, topLeft.X, topLeft.Y, height, height);
            }*/
        }

        //  
        return true;
    }
}
