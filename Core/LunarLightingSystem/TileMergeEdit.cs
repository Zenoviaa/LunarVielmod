using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Common.LunarLightingSystem
{
    public class TileMergeEdit : ModSystem
    {
        public override void PostAddRecipes()
        {
            base.PostAddRecipes();
            for (int i = 0; i < Main.tileMerge.Length; i++)
            {
                for (int j = 0; j < Main.tileMerge.Length; j++)
                {
                    if (TileID.Sets.Torch[i] || TileID.Sets.Torch[j])
                        continue;
                    if (TileID.Sets.NoMerge[i] || TileID.Sets.NoMerge[j])
                        continue;

                    Main.tileMerge[i][j] = true;
                    Main.tileMerge[j][i] = true;
                }
            }
        }
        public override void OnModLoad()
        {
            base.OnModLoad();
            /*
            foreach(var tile in ModContent.GetContent<ModTile>())
            {
                Main.tileBlendAll[tile.Type] = true;
                TileID.Sets.BlockMergesWithMergeAllBlockOverride[tile.Type] = true;
            }*/
        }
    }
}
