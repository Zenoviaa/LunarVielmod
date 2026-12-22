using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills
{
    public class SpringCavesMusic : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;
        public override int Music
        {
            get
            {
                return AssetReferences.Assets.Music.SpringCaves.Slot;
            }
        }
        public override bool IsSceneEffectActive(Player player)
        {
            return player.ZoneNormalUnderground;
        }
    }
}
