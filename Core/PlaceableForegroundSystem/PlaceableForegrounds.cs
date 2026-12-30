using Stellamod.Core.StampSystem;
using System.IO;
using Terraria.ModLoader;

namespace Stellamod.Core.PlaceableForegroundSystem;

public class PlaceableForegrounds : AStampSystem<PlaceableForegroundData>
{
    public override PlaceableForegroundData NetReceive(BinaryReader reader, Point tilePoint)
    {
        ushort startX = reader.ReadUInt16();
        ushort startY = reader.ReadUInt16();
        int type = reader.ReadInt32();
        return new(new Point(startX, startY), type);
    }

    public override void NetSend(ModPacket writer, PlaceableForegroundData data)
    {
        writer.Write((ushort)data.Start.X);
        writer.Write((ushort)data.Start.Y);
        writer.Write(data.Type);
    }
}