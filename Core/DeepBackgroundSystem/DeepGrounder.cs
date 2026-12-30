using Stellamod.Content.Areas.SpringHills.TilesSH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        Item.noUseGraphic = true;
        Item.noMelee = true;
        Item.UseSound = SoundID.Item42;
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
            tile.DeepCaveWallType = GetPlaceableBackgroundType();
            /*
            Vector2 proposedPosition = new Vector2(mouseX, mouseY);
            if (player.altFunctionUse == 2)
            {
                DeepBackgrounds.Instance.KillStamp(proposedPosition.ToTileCoordinates());

            }
            else
            {
                if (startPosition == null)
                {
                    startPosition = proposedPosition;

                }
                else if (endPosition == null)
                {
                    endPosition = proposedPosition;
                }

                if (startPosition != null && endPosition != null)
                {
                    Vector2 start = startPosition.Value;
                    Vector2 end = endPosition.Value;
                    Vector2 temp = start;

                    var rectangle = new Rectangle((int)start.X, (int)start.Y, (int)(end.X - start.X), (int)(end.Y - start.Y));
                    DeepBackgrounds.Instance.PlaceStamp(
                        start.ToTileCoordinates(),
                        new(GetPlaceableBackgroundType()));
                    startPosition = null;
                    endPosition = null;
                }
            }*/
        }

        return true;
    }
}

