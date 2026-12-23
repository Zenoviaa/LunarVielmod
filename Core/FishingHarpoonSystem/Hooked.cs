using Stellamod.Core.Particles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.FishingHarpoonSystem;

public class Hooked : ModBuff
{
    public override string Texture => AssetReferences.Assets.Textures.Buffs.Hooked.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.debuff[Type] = true;
        BuffID.Sets.TimeLeftDoesNotDecrease[Type] = true;
    }

    public override void Update(NPC npc, ref int buffIndex)
    {
        base.Update(npc, ref buffIndex);
        if (Rnd.NextBool(4))
        {
            var pos = npc.RandomPositionInNPCRect();
            PS.BloodMist.Spawn(new()
            {
                position = pos,
                timeLeft = 120
            });
        }
    }
}
