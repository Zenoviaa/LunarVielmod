using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod;

[Autoload(Side = ModSide.Client)]
public class TileResprites : ModSystem
{
    public override void Load()
    {
        base.Load();

        if (!Main.dedServ && Main.netMode != NetmodeID.Server && LunarVeilClientConfig.Instance.VanillaTexturesToggle == true)
        {
            TextureAssets.Tile[TileID.Dirt] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/DirtRE");
            TextureAssets.Tile[TileID.IceBlock] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/IceRE");
            TextureAssets.Tile[TileID.SnowBlock] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/SnowRE");
            TextureAssets.Wall[WallID.Dirt] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/DirtWallRE");
            TextureAssets.Tile[TileID.Stone] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/StoneRE");
            TextureAssets.Tile[TileID.Grass] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/GrassRE");
            TextureAssets.Tile[TileID.ClayBlock] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/ClayRE");
            TextureAssets.Tile[TileID.Sand] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/SandRE");
            TextureAssets.Tile[TileID.HardenedSand] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/HardSandRE");
            TextureAssets.Tile[TileID.Sandstone] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/StoneSandRE");
            TextureAssets.Tile[TileID.Mud] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/MudRE");
            TextureAssets.Tile[TileID.CrimsonGrass] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/CrimGrassRE");
            TextureAssets.Tile[TileID.JungleGrass] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/MudGrassRE");
            TextureAssets.Tile[TileID.CorruptGrass] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/CrorpGrassRE");
            TextureAssets.Tile[TileID.Crimstone] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/CrimStoneRE");
            TextureAssets.Tile[TileID.WoodBlock] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/WoodRE");
            TextureAssets.Tile[TileID.GrayBrick] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/StoneBrickRE");
            TextureAssets.Tile[TileID.Pearlstone] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/PearlstoneRE");
            TextureAssets.Tile[TileID.Granite] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/GraniteRE");
            TextureAssets.Tile[TileID.Marble] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/MarbRE");
            TextureAssets.Tile[TileID.MushroomGrass] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/MushGrassRE");
            TextureAssets.Tile[TileID.Ebonstone] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/CrorpStoneRE");
            TextureAssets.Tile[TileID.Ash] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/AshingRE");
            TextureAssets.Tile[TileID.ObsidianBrick] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/AshedRE");
            TextureAssets.Tile[TileID.Cloud] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/CloudRE");
            TextureAssets.Tile[TileID.Pearlsand] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/PearlSandRE");
            TextureAssets.Tile[TileID.SnowCloud] = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/SnowCloudRE");
        }

        var config = LunarVeilClientConfig.Instance;

        if (!Main.dedServ && Main.netMode != NetmodeID.Server && config.VanillaUIRespritesToggle)
        {
            //Replace UI
            string categoryPanel = "Stellamod/Assets/Textures/UI/CategoryPanel";
            string categoryPanelHot = "Stellamod/Assets/Textures/UI/CategoryPanelHot";

            TextureAssets.InventoryBack = ModContent.Request<Texture2D>(categoryPanel);
            TextureAssets.InventoryBack2 = ModContent.Request<Texture2D>(categoryPanel);
            TextureAssets.InventoryBack3 = ModContent.Request<Texture2D>(categoryPanel);
            TextureAssets.InventoryBack4 = ModContent.Request<Texture2D>(categoryPanel);
            TextureAssets.InventoryBack5 = ModContent.Request<Texture2D>(categoryPanel);
            TextureAssets.InventoryBack6 = ModContent.Request<Texture2D>(categoryPanel);
            TextureAssets.InventoryBack7 = ModContent.Request<Texture2D>(categoryPanel);
            TextureAssets.InventoryBack8 = ModContent.Request<Texture2D>(categoryPanel);
            TextureAssets.InventoryBack9 = ModContent.Request<Texture2D>(categoryPanel);
            TextureAssets.InventoryBack10 = ModContent.Request<Texture2D>(categoryPanelHot);
            TextureAssets.InventoryBack11 = ModContent.Request<Texture2D>(categoryPanelHot);
            TextureAssets.InventoryBack12 = ModContent.Request<Texture2D>(categoryPanelHot);
            TextureAssets.InventoryBack13 = ModContent.Request<Texture2D>(categoryPanelHot);
            TextureAssets.InventoryBack14 = ModContent.Request<Texture2D>(categoryPanelHot);
            TextureAssets.InventoryBack15 = ModContent.Request<Texture2D>(categoryPanelHot);
            TextureAssets.InventoryBack16 = ModContent.Request<Texture2D>(categoryPanelHot);
            TextureAssets.InventoryBack17 = ModContent.Request<Texture2D>(categoryPanelHot);
            TextureAssets.InventoryBack18 = ModContent.Request<Texture2D>(categoryPanelHot);
            TextureAssets.InventoryBack19 = ModContent.Request<Texture2D>(categoryPanelHot);


            TextureAssets.ScrollLeftButton = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/UI/BackButton");
            TextureAssets.ScrollRightButton = ModContent.Request<Texture2D>("Stellamod/Assets/Textures/UI/ForwardButton");
        }

    }
    public override void Unload()
    {
        base.Unload();
        if (!Main.dedServ)
        {
            string backButton = "Terraria/Images/UI/Bestiary/Button_Back";
            string forwardButton = "Terraria/Images/UI/Bestiary/Button_Forward";

            TextureAssets.InventoryBack = ModContent.Request<Texture2D>(InventoryBackPath(0));
            TextureAssets.InventoryBack2 = ModContent.Request<Texture2D>(InventoryBackPath(2));
            TextureAssets.InventoryBack3 = ModContent.Request<Texture2D>(InventoryBackPath(3));
            TextureAssets.InventoryBack4 = ModContent.Request<Texture2D>(InventoryBackPath(4));
            TextureAssets.InventoryBack5 = ModContent.Request<Texture2D>(InventoryBackPath(5));
            TextureAssets.InventoryBack6 = ModContent.Request<Texture2D>(InventoryBackPath(6));
            TextureAssets.InventoryBack7 = ModContent.Request<Texture2D>(InventoryBackPath(7));
            TextureAssets.InventoryBack8 = ModContent.Request<Texture2D>(InventoryBackPath(8));
            TextureAssets.InventoryBack9 = ModContent.Request<Texture2D>(InventoryBackPath(9));
            TextureAssets.InventoryBack10 = ModContent.Request<Texture2D>(InventoryBackPath(10));
            TextureAssets.InventoryBack11 = ModContent.Request<Texture2D>(InventoryBackPath(11));
            TextureAssets.InventoryBack12 = ModContent.Request<Texture2D>(InventoryBackPath(12));
            TextureAssets.InventoryBack13 = ModContent.Request<Texture2D>(InventoryBackPath(13));
            TextureAssets.InventoryBack14 = ModContent.Request<Texture2D>(InventoryBackPath(14));
            TextureAssets.InventoryBack15 = ModContent.Request<Texture2D>(InventoryBackPath(15));
            TextureAssets.InventoryBack16 = ModContent.Request<Texture2D>(InventoryBackPath(16));
            TextureAssets.InventoryBack17 = ModContent.Request<Texture2D>(InventoryBackPath(17));
            TextureAssets.InventoryBack18 = ModContent.Request<Texture2D>(InventoryBackPath(18));
            TextureAssets.InventoryBack19 = ModContent.Request<Texture2D>(InventoryBackPath(19));
            TextureAssets.ScrollLeftButton = ModContent.Request<Texture2D>(backButton);
            TextureAssets.ScrollRightButton = ModContent.Request<Texture2D>(forwardButton);
        }

        if (!Main.dedServ)
        {
            UnloadTile(TileID.Dirt);
            UnloadTile(TileID.IceBlock);
            UnloadTile(TileID.SnowBlock);
            UnloadWall(WallID.Dirt);
            UnloadTile(TileID.Stone);
            UnloadTile(TileID.Grass);
            UnloadTile(TileID.ClayBlock);
            UnloadTile(TileID.Sand);
            UnloadTile(TileID.HardenedSand);
            UnloadTile(TileID.Sandstone);
            UnloadTile(TileID.Mud);
            UnloadTile(TileID.CrimsonGrass);
            UnloadTile(TileID.JungleGrass);
            UnloadTile(TileID.CorruptGrass);
            UnloadTile(TileID.Crimstone);
            UnloadTile(TileID.WoodBlock);
            UnloadTile(TileID.GrayBrick);
            UnloadTile(TileID.Pearlstone);
            UnloadTile(TileID.GraniteBlock);
            UnloadTile(TileID.Granite);
            UnloadTile(TileID.MarbleBlock);
            UnloadTile(TileID.Marble);
            UnloadTile(TileID.MushroomGrass);
            UnloadTile(TileID.Ebonstone);
            UnloadTile(TileID.Ash);
            UnloadTile(TileID.ObsidianBrick);
            UnloadTile(TileID.Cloud);
            UnloadTile(TileID.Pearlsand);
            UnloadTile(TileID.SnowCloud);
        }
    }
    private void UnloadTile(int tileID)
    {
        TextureAssets.Tile[tileID] = ModContent.Request<Texture2D>($"Terraria/Images/Tiles_{tileID}");
    }

    private void UnloadWall(int wallID)
    {
        TextureAssets.Wall[wallID] = ModContent.Request<Texture2D>($"Terraria/Images/Wall_{wallID}");
    }

    private string InventoryBackPath(int tileID)
    {
        if (tileID == 0)
            return $"Terraria/Images/Inventory_Back";
        return $"Terraria/Images/Inventory_Back{tileID}";
    }


}
