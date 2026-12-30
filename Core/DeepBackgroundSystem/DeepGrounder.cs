using Stellamod.Content.Areas.SpringHills.TilesSH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.DeepBackgroundSystem;


public class DeepGrounder : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringViner.KEY;
    public static Vector2? startPosition;
    public static Vector2? endPosition;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.width = 16;
        Item.height = 16;
        Item.rare = ItemRarityID.Green;
        Item.useTime = 2;
        Item.useAnimation = 2;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.autoReuse = true;
        Item.noMelee = true;
    }

    public override bool AltFunctionUse(Player player)
    {
        return true;
    }

    BackgroundType GetPlaceableBackgroundType()
    {
        return BackgroundType.SandyDesert;
    }

    public override bool? UseItem(Player player)
    {
       
        if (Main.myPlayer == player.whoAmI)
        {
            float mouseX = Main.MouseWorld.X;
            float mouseY = Main.MouseWorld.Y;//(int)(Main.MouseWorld.Y / 16);

            var tilePoint = new Vector2(mouseX, mouseY).ToTileCoordinates();
            var tile = Main.tile[tilePoint];
            var nextType = GetPlaceableBackgroundType();
            if (player.altFunctionUse == 2)
            {
                nextType = BackgroundType.None;
            }

            if (tile.DeepCaveWallType != nextType)
            {
                tile.DeepCaveWallType = nextType;
                if (Main.netMode != NetmodeID.SinglePlayer)
                {
                    NetMessage.SendTileSquare(-1, tilePoint.X, tilePoint.Y, 2, 2);
                }
            }
            ModContent.GetInstance<DeepBackgroundRenderer>().Rebuild();

        }

        return true;
    }
}

