using Microsoft.Xna.Framework;
using Stellamod.Tiles;
using Terraria.GameContent.Creative;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.TilesSH
{
    //Wall Version
    public class StoneUnderBlock : DecorativeWallItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("Super silk!");
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;

        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = ModContent.WallType<StoneUnder>();
        }
    }

    public class StoneUnder : DecorativeWall
    {
        public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.StoneUnder_S.KEY;
        public override void SetStaticDefaults()
        {

            base.SetStaticDefaults();
            Origin = DrawOrigin.TopDown;
            StructureColor = Color.Gray;
            //If you need other static defaults it go here
        }
    }

    public class StoneObeliskBlock : DecorativeWallItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("Super silk!");
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;

        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = ModContent.WallType<StoneObelisk>();
        }
    }

    public class StoneObelisk : DecorativeWall
    {
        public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.StoneObelisk_S.KEY;
        public override void SetStaticDefaults()
        {

            base.SetStaticDefaults();
            StructureColor = Color.Gray;
            //If you need other static defaults it go here
        }
    }

    public class StoneTombBlock : DecorativeWallItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("Super silk!");
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;

        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = ModContent.WallType<StoneTomb>();
        }
    }

    public class StoneTomb : DecorativeWall
    {
        public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.StoneTomb_S.KEY;
        public override void SetStaticDefaults()
        {

            base.SetStaticDefaults();
            StructureColor = Color.Gray;
            //If you need other static defaults it go here
        }
    }

    public class BrokenCarraigeBlock : DecorativeWallItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("Super silk!");
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;

        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = ModContent.WallType<BrokenCarraige>();
        }
    }

    public class BrokenCarraige : DecorativeWall
    {
        public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.BrokenCarraige_S.KEY;
        public override void SetStaticDefaults()
        {

            base.SetStaticDefaults();
            StructureColor = Color.Gray;
            //If you need other static defaults it go here
        }
    }
}
