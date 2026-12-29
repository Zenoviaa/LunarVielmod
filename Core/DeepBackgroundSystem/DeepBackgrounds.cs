using Stellamod.Core.StampSystem;
using System.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.DeepBackgroundSystem;

public class DeepBackgrounds : AStampSystem<DeepBackgroundData>
{

    public override DeepBackgroundData NetReceive(BinaryReader reader, Point tilePoint)
    {
        byte startX = reader.ReadByte();
        Rectangle rect = reader.ReadRectangle();
        return new((BackgroundType)startX, rect);
    }

    public override void NetSend(ModPacket writer, DeepBackgroundData data)
    {
        writer.Write((byte)data.Type);
        writer.Write(data.BackgroundRectangle);
    }
}
