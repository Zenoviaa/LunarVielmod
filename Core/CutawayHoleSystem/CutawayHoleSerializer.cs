using Terraria.ModLoader.IO;

namespace Stellamod.Core.CutawayHoleSystem;

public class CutawayHoleSerializer : TagSerializer<CutawayHoleData, TagCompound>
{
    public override CutawayHoleData Deserialize(TagCompound tag)
    {
        var start = tag.Get<Point>("CTP");
        var type = tag.Get<string>("CType");
        var frame = tag.Get<byte>("CFrame");
        return new(start, (byte)NameToType(type), frame);
    }

    public override TagCompound Serialize(CutawayHoleData value)
    {
        return new TagCompound
        {
            ["CTP"] = value.TilePoint,
            ["CType"] = TypeToName(value.Type),
            ["CFrame"] = value.Frame
        };
    }

    public int NameToType(string name)
    {
        return CutawayHoleLoader.GetItemType(name);
    }

    public string TypeToName(int type)
    {
        return CutawayHoleLoader.GetItemName(type);
    }
}
