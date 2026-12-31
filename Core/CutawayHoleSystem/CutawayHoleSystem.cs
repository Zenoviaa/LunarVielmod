using Stellamod.Core.StampSystem;
using System.IO;
using Terraria.ModLoader;

namespace Stellamod.Core.CutawayHoleSystem;

public class CutawayHoleSystem : AStampSystem<CutawayHoleData>
{
    public override CutawayHoleData NetReceive(BinaryReader reader, Point tilePoint)
    {
        ushort startX = reader.ReadUInt16();
        ushort startY = reader.ReadUInt16();
        byte type = reader.ReadByte();
        byte frame = reader.ReadByte();
        return new CutawayHoleData(new Point(startX, startY), type, frame);
    }

    public override void NetSend(ModPacket writer, CutawayHoleData data)
    {
        writer.Write((ushort)data.TilePoint.X);
        writer.Write((ushort)data.TilePoint.Y);
        writer.Write(data.Type);
        writer.Write(data.Frame);
    }
}
