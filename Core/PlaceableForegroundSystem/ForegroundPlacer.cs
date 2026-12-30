using Stellamod.Content.Areas.Collosseum.TilesCL;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.PlaceableForegroundSystem;

public class ForegroundPlacer : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.UI.DevTools.ForegroundPlacer.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.width = 16;
        Item.height = 16;
        Item.rare = ItemRarityID.Green;
        Item.useTime = 30;
        Item.useAnimation = 30;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.autoReuse = false;
        Item.noUseGraphic = true;
        Item.noMelee = true;
        Item.UseSound = SoundID.Item42;
    }


    public override bool AltFunctionUse(Player player)
    {
        return true;
    }

    public override bool? UseItem(Player player)
    {
        if (Main.myPlayer == player.whoAmI)
        {
            float mouseX = Main.MouseWorld.X;
            float mouseY = Main.MouseWorld.Y;//(int)(Main.MouseWorld.Y / 16);

            Vector2 proposedPosition = new Vector2(mouseX, mouseY);
            if (player.altFunctionUse == 2)
            {
                PlaceableForegrounds.Instance.KillStamp(proposedPosition.ToTileCoordinates());

            }
            else
            {
                PlaceableForegrounds.Instance.PlaceStamp(
                    proposedPosition.ToTileCoordinates(),
                    new(proposedPosition.ToTileCoordinates(), ForegroundLoader.ForegroundType<PlaceableDesertForeground1>()));
            }
        }


        return true;
    }
}
