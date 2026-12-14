using Stellamod.Core.Godrays;
using Stellamod.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpecialTiles.EffectTiles
{


    public class GodraySpawnerItem : DecorativeWallItem
    {
        public override string Texture => AssetReferences.Assets.Textures.Ambient.FogSpawnerWallItem.KEY;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = ModContent.WallType<GodraySpawnerWall>();
        }
    }



    public class GodraySpawnerWall : ModWall
    {
        public override string Texture => AssetReferences.Assets.Textures.Ambient.FogSpawnerWall.KEY;
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (Main.rand.NextBool(100) && Main.hasFocus)
            {
                GodrayRenderer godrayRenderer = ModContent.GetInstance<GodrayRenderer>();
                Vector2 centerPos = new Point(i, j).ToWorldCoordinates();
                centerPos.Y += 128;
                godrayRenderer.AddGodrayParticle(centerPos + Main.rand.NextVector2Circular(64, 64));
            }
            return false;
        }
    }
}