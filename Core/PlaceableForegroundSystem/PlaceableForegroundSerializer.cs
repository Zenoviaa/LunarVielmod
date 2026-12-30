using Terraria.ModLoader.IO;

namespace Stellamod.Core.PlaceableForegroundSystem;

public class PlaceableForegroundSerializer : TagSerializer<PlaceableForegroundData, TagCompound>
{
    public override PlaceableForegroundData Deserialize(TagCompound tag)
    {
        var start = tag.Get<Point>("Start");
        var type = tag.Get<string>("Type");
        return new(start, NameToType(type));
    }
    public override TagCompound Serialize(PlaceableForegroundData value)
    {
        return new TagCompound
        {
            ["Start"] = value.Start,
            ["Type"] = TypeToName(value.Type),
        };
    }
    public int NameToType(string name)
    {
        return ForegroundLoader.GetForegroundType(name);
    }
    public string TypeToName(int type)
    {
        return ForegroundLoader.GetForegroundName(type);
        // return ForegroundLoader.Foregrounds[type].Name;
    }
}
