using Terraria.ModLoader.IO;

namespace Stellamod.Core.DeepBackgroundSystem;

public class DeepBackgroundSerializer : TagSerializer<DeepBackgroundData, TagCompound>
{
    public override DeepBackgroundData Deserialize(TagCompound tag)
    {
        var rect = tag.Get<Rectangle>("Rect");
        var type = (BackgroundType)tag.Get<byte>("Type");
        return new(type, rect);
    }

    public override TagCompound Serialize(DeepBackgroundData value)
    {
        return new TagCompound
        {
            ["Rect"] = value.BackgroundRectangle,
            ["Type"] = (byte)value.Type,
        };
    }
}
