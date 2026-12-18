using Stellamod.Core.Shaders;
using Stellamod.Core.LunarLightingSystem;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpecialTiles.EffectTiles
{
    public class FogSpawnerWallItem : ModItem
    {
        public override string Texture => AssetReferences.Assets.Textures.Ambient.FogSpawnerWallItem.KEY;
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(ModContent.WallType<FogSpawnerWall>());
        }
    }

    public class FogSpawnerWall : ModWall
    {
        public override string Texture => AssetReferences.Assets.Textures.Ambient.FogSpawnerWall.KEY;
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            AddMapEntry(new Color(1, 1, 1));
        }

        public override bool CanExplode(int i, int j) => false;
        public override bool Drop(int i, int j, ref int type)
        {
            return false;
        }
    }
}
