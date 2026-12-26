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
    public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        base.PostDraw(npc, spriteBatch, screenPos, drawColor);
        if (!npc.HasBuff(DeeyaWeaknessType))
            return;


        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.DeeyaMark.Asset);
        var maxFrame = 4;
        var frame = (Main.GlobalTimeWrappedHourly * 4F) % maxFrame;
        drawer.VerticalFrame((int)frame, 4);
        drawer.CenterOrigin();
        drawer.worldPosition = npc.Top;
        drawer.worldPosition.Y -= 48;
        spriteBatch.Draw(drawer);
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
        var timeLeft = npc.buffTime[buffIndex];
        if(timeLeft == 1)
        {
            for(var i = 0; i < 16; i++)
            {
                var pos = npc.Top;
                pos += Rnd.NextVector2Circular(24, 24);
                pos.Y -= 48;
                ParticleUtils.ElementalMagic.CreateDeeyaBit(pos, Rnd.NextVector2Circular(3, 3), Rnd.NextFloat(0, 6.28f), Rnd.NextFloat(0.5f, 1f), Rnd.NextFloat(25, 45));
            }
        }
        if (Rnd.NextBool(4))
        {
            var pos = npc.RandomPositionInNPCRect();
            ParticleUtils.ElementalMagic.CreateDeeyaBit(pos, -Vector2.UnitY, Rnd.NextFloat(0, 6.28f), Rnd.NextFloat(0.5f, 1f), Rnd.NextFloat(25, 45));
        }
    }
}
