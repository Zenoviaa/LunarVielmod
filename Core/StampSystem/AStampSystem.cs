using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.StampSystem;

public abstract class AStampSystem<DataType> :
    BaseStampSystem where DataType : struct
{
    public string SaveKey => typeof(DataType).Name;
    public static AStampSystem<DataType> Instance { get; set; }
    public Dictionary<Point, DataType> Data { get; set; }
    public override void Init()
    {
        Instance = this;
    }

    public override void ClearWorld()
    {
        Data = new Dictionary<Point, DataType>();
        Instance = this;
    }

    public override void Load()
    {
        base.Load();
        Data = new Dictionary<Point, DataType>();
    }

    public override void Unload()
    {
        base.Unload();
        Instance = null;
    }

    public override void DeserializeFromStructure(Point bottomLeft, TagCompound root)
    {
        var keys = root.Get<List<Point>>($"{SaveKey}_Keys");
        var values = root.Get<List<DataType>>($"{SaveKey}_Values");
        if (keys.Count != values.Count)
            return;

        for (var k = 0; k < keys.Count; k++)
        {
            Point offset = keys[k];
            Point point = new Point(bottomLeft.X + offset.X, bottomLeft.Y - offset.Y);
            PlaceStamp(point, values[k]);
        }
    }


    public override void SerializeToStructure(Point bottomLeft, Point topRight, TagCompound root)
    {
        //throw new NotImplementedException();
        List<Point> points = new();
        List<DataType> datas = new();
        for (int x = bottomLeft.X; x <= topRight.X; x++)
        {
            for (int y = bottomLeft.Y; y >= topRight.Y; y--)
            {
                Point point = new Point(x, y);
                if (!Data.ContainsKey(point))
                    continue;
                var data = Data[point];
                int xOffset = x - bottomLeft.X;
                int yOffset = bottomLeft.Y - y;

                points.Add(new Point(xOffset, yOffset));
                datas.Add(data);
            }
        }

        root[$"{SaveKey}_Keys"] = points;
        root[$"{SaveKey}_Values"] = datas;
    }

    public override void SaveWorldData(TagCompound tag)
    {
        if (Data.Count <= 0)
            return;

        tag[$"{SaveKey}_Keys"] = Data.Keys.ToList();
        tag[$"{SaveKey}_Values"] = Data.Values.ToList();
    }

    public override void LoadWorldData(TagCompound tag)
    {
        var keys = tag.Get<List<Point>>($"{SaveKey}_Keys");
        var values = tag.Get<List<DataType>>($"{SaveKey}_Values");

        Data = new Dictionary<Point, DataType>();
        for (var i = 0; i < keys.Count; i++)
        {
            Data.Add(keys[i], values[i]);
        }
    }

    public void KillStamp(Point start)
    {
        if (!Data.ContainsKey(start))
            return;
        Data.Remove(start);
        if (Main.netMode != NetmodeID.SinglePlayer)
            SendSync(-1, -1, start.X, start.Y, 1, 1);
    }

    public void PlaceStamp(Point start, DataType data)
    {
        if (Data.ContainsKey(start))
        {
            Data[start] = data;
        }
        else
        {
            Data.Add(start, data);
        }

        if (Main.netMode != NetmodeID.SinglePlayer)
            SendSync(-1, -1, start.X, start.Y, 1, 1);
    }

    public void SendSync(int requester, int ignore, int x, int y, int width, int height)
    {
        Rectangle rect = new Rectangle(x, y, width, height);
        List<ValueTuple<Point, DataType>> points = new();
        foreach (var kvp in Data)
        {
            if (rect.Contains(kvp.Key))
            {
                points.Add(new(kvp.Key, kvp.Value));
            }
        }

        SendSync(requester, ignore, rect, points);
    }


    public void SendSync(int requester, int ignore, Rectangle areaToSend, List<ValueTuple<Point, DataType>> points)
    {
        var packet = Stellamod.Instance.GetPacket();
        packet.Write((byte)MessageType.StampSync);
        packet.Write(Type);
        packet.Write(areaToSend.X);
        packet.Write(areaToSend.Y);
        packet.Write(areaToSend.Width);
        packet.Write(areaToSend.Height);
        packet.Write(points.Count);
        foreach (var p in points)
        {
            packet.Write((ushort)p.Item1.X);
            packet.Write((ushort)p.Item1.Y);
            NetSend(packet, p.Item2);
        }
        packet.Send(-1);
    }

    public override void HandleRequestPacket(BinaryReader reader, int whoAmI)
    {
        //This should loop over the world, appending points and when it gets to big it cuts it off and goes next
        List<ValueTuple<Point, DataType>> points = new();
        foreach (var wf in Data)
        {
            points.Add(new(wf.Key, wf.Value));
            if (points.Count >= 1000)
            {
                SendSync(whoAmI, -1, Rectangle.Empty, points);
                points.Clear();
            }
        }

        if (points.Count > 0)
        {
            SendSync(whoAmI, -1, Rectangle.Empty, points);
        }
    }

    public override void ReceiveSync(BinaryReader reader, int whoAmI)
    {
        int x = reader.ReadInt32();
        int y = reader.ReadInt32();
        int width = reader.ReadInt32();
        int height = reader.ReadInt32();

        Rectangle rect = new Rectangle(x, y, width, height);
        var pointsToRemove = Data.Keys.Where(x => rect.Contains(x));
        foreach (var ptr in pointsToRemove)
        {
            Data.Remove(ptr);
        }

        int count = reader.ReadInt32();
        List<ValueTuple<Point, DataType>> points = new();
        for (int i = 0; i < count; i++)
        {
            ushort tpx = reader.ReadUInt16();
            ushort tpy = reader.ReadUInt16();
            Point tp = new(tpx, tpy);
            var data = NetReceive(reader, tp);
            var vtp = new ValueTuple<Point, DataType>(new Point(tpx, tpy), data);
            Data.Add(tp, data);
            points.Add(vtp);
        }

        if (Main.netMode == NetmodeID.Server)
        {
            // Forward the changes to the other clients
            SendSync(-1, -1, rect, points);
        }
    }

    public abstract void NetSend(ModPacket writer, DataType data);
    public abstract DataType NetReceive(BinaryReader reader, Point tilePoint);
}