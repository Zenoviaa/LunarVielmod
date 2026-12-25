using Stellamod.Core.Particles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public class DeeyaWeaknessGlobalNPC : GlobalNPC
{
    public static int DeeyaWeaknessType
    {
        get
        {
            if (field == 0)
                field = ModContent.BuffType<DeeyaWeakness>();
            return field;
        }
    }
    public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
    {
        base.ModifyIncomingHit(npc, ref modifiers);
        if (!npc.HasBuff(DeeyaWeaknessType))
            return;

        modifiers.Defense.Flat -= 15;
    }
}

public class DeeyaWeakness : ModBuff
{
    public override string Texture => AssetReferences.Assets.Textures.Buffs.DeeyaWeakness.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.debuff[Type] = true;
    }
    public override void Update(NPC npc, ref int buffIndex)
    {
        base.Update(npc, ref buffIndex);
        if (Rnd.NextBool(4))
        {
            var pos = npc.RandomPositionInNPCRect();
            ParticleUtils.ElementalMagic.CreateDeeyaBit(pos, -Vector2.UnitY, Rnd.NextFloat(0, 6.28f), Rnd.NextFloat(0.5f, 1f), Rnd.NextFloat(25, 45));
        }
    }
}
