using Stellamod.Tiles;
using Terraria.GameContent.Creative;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.TilesSH
{
    public class SpringRockItem : DecorativeWallItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("Super silk!");
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;

        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = ModContent.WallType<SpringRock>();
        }
    }

    public class SpringRock : DecorativeWall
    {
        public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringRock_S.KEY;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
    }
    public class SpringRockTinyItem : DecorativeWallItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("Super silk!");
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;

        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = ModContent.WallType<SpringRockTiny>();
        }
    }

    public class SpringRockTiny : DecorativeWall
    {
        public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringRockTiny_S.KEY;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
    }

    public class SpringRockMossyItem : DecorativeWallItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("Super silk!");
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;

        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = ModContent.WallType<SpringRockMossy>();
        }
    }

    public class SpringRockMossy : DecorativeWall
    {
        public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringRockMossy_S.KEY;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
    }
    public class SpringRockPinkItem : DecorativeWallItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("Super silk!");
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;

        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = ModContent.WallType<SpringRockPink>();
        }
    }

    public class SpringRockPink : DecorativeWall
    {
        public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringRockPink_S.KEY;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
    }
}
