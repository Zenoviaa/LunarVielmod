using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public class ElementalEnchanterGlobalItem : GlobalItem
{
    public const string SAVE_KEY = "elementEnchantment";
    public override bool InstancePerEntity => true;
    public ElementEnchantment elementEnchantment;

    public override float UseSpeedMultiplier(Item item, Player player)
    {
        var mult = 1f;
        switch (elementEnchantment)
        {
            case ElementEnchantment.Radiance:
                mult = 1.25f;
                break;
        }
        return base.UseSpeedMultiplier(item, player) * mult;
    }
    public override void NetSend(Item item, BinaryWriter writer)
    {
        base.NetSend(item, writer);
        var globalItem = item.GetGlobalItem<ElementalEnchanterGlobalItem>();
        writer.Write((byte)globalItem.elementEnchantment);
    }

    public override void NetReceive(Item item, BinaryReader reader)
    {
        base.NetReceive(item, reader);
        var globalItem = item.GetGlobalItem<ElementalEnchanterGlobalItem>();
        globalItem.elementEnchantment = (ElementEnchantment)reader.ReadByte();
    }

    public override void SaveData(Item item, TagCompound tag)
    {
        base.SaveData(item, tag);
        tag[SAVE_KEY] = (byte)elementEnchantment;
    }

    public override void LoadData(Item item, TagCompound tag)
    {
        base.LoadData(item, tag);
        elementEnchantment = (ElementEnchantment)tag.Get<byte>(SAVE_KEY);
    }
}
