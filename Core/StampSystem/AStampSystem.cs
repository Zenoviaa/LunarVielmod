using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;


namespace Stellamod.Core.StampSystem;

public class StampChunkingSystem : ModSystem
{
    public const int MAX_CHUNKS = 9;
    public static Point[] ActiveChunks = new Point[MAX_CHUNKS];

    public const int CHUNK_SIZE = 64;
    float _renderNow;
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += UpdateChunking;
    }

    private void UpdateChunking(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        if (Main.gameMenu)
            return;
        _renderNow--;
        if(_renderNow <= 0)
        {
            _renderNow = 2;
            SetActiveChunks();
        }
    }
    public static void SetActiveChunks()
    {
        var center = Main.Camera.Center.ToTileCoordinates();
        var centerChunk = new Point(center.X / CHUNK_SIZE, center.Y / CHUNK_SIZE);
        var index = 0;
        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                ActiveChunks[index++] = centerChunk + new Point(i, j);
            }
        }
    }
}

public abstract class AStampSystem<DataType> :
    BaseStampSystem, IEnumerable where DataType : struct
{
    #region Chunk Enumeration
    public struct ActiveStampDataEnum : IEnumerator
    {
        Chunk _chunk;
        private int _chunkIndex;
        private int _itemIndex;
        public Rectangle _rectangle;
        AStampSystem<DataType> _instance;
        public ActiveStampDataEnum(AStampSystem<DataType> instance)
        {
            _instance = instance;
            _itemIndex = -1;
            _chunkIndex = 0;
            _chunk = instance.KeyToChunk(StampChunkingSystem.ActiveChunks[_chunkIndex]);
        }

        public bool MoveNext()
        {
            _itemIndex++;
            while(_itemIndex >= _chunk.stampData.Count)
            {
                _itemIndex = 0;
                _chunkIndex++;
                if(_chunkIndex >= StampChunkingSystem.ActiveChunks.Length)
                {
                    return false;
                }
                else
                {
                    _chunk = _instance.KeyToChunk(StampChunkingSystem.ActiveChunks[_chunkIndex]);
                }
            }

            return true;
        }

        public void Reset()
        {
            _itemIndex = -1;
            _chunkIndex = 0;
        }

        object IEnumerator.Current
        {
            get
            {
                return Current;
            }
        }

        public StampData Current
        {
            get
            {
                return _chunk.stampData[_itemIndex];
            }
        }
    }
    public IEnumerator GetEnumerator()
    {
        return new ActiveStampDataEnum(this);
    }
    #endregion
    public struct StampData
    {
        public Point tilePoint;
        public DataType data;
    }

    public class Chunk
    {
        public Chunk()
        {
            stampData = new List<StampData>();
        }
        public List<StampData> stampData;

        public bool TryFind(Point tilePoint, out DataType data)
        {
            data = default;
            for(var i = 0; i < stampData.Count; i++)
            {
                data = stampData[i].data;
                if (stampData[i].tilePoint == tilePoint)
                    return true;
            }
            return false;
        }
  
        public void Kill(Point tilePoint)
        {
            stampData.RemoveAll(x => x.tilePoint == tilePoint);
        }

        public void Add(Point tilePoint, DataType data)
        {
            var stamp = new StampData();
            stamp.tilePoint = tilePoint;
            stamp.data = data;

            for(var i = 0; i < stampData.Count; i++)
            {
                var s = stampData[i];
                if (stamp.tilePoint == s.tilePoint)
                {
                    stampData[i] = stamp;
                    return;
                }
            }

            
            stampData.Add(stamp);
        }
    }

    public string SaveKey => typeof(DataType).Name;
    public static AStampSystem<DataType> Instance { get; set; }
    public Dictionary<Point, Chunk> ChunkData { get; set; }

    
    public override void Init()
    {
        Instance = this;
    }


    public override void ClearWorld()
    {
        ChunkData = new Dictionary<Point, Chunk>();
        Instance = this;
    }

    public override void Load()
    {
        base.Load();
        ChunkData = new Dictionary<Point, Chunk>();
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
                var chunk = TileToChunk(point);
                if (!chunk.TryFind(point, out var data))
                    continue;


         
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
        List<Point> keys = new();
        List<DataType> datas = new();
        foreach(var chunk in ChunkData.Values)
        {
            foreach(var stampData in chunk.stampData)
            {
                keys.Add(stampData.tilePoint);
                datas.Add(stampData.data);
            }
        }

        tag[$"{SaveKey}_Keys"] = keys.ToList();
        tag[$"{SaveKey}_Values"] = datas.ToList();
    }

    public override void LoadWorldData(TagCompound tag)
    {
        var keys = tag.Get<List<Point>>($"{SaveKey}_Keys");
        var values = tag.Get<List<DataType>>($"{SaveKey}_Values");

        ChunkData = new Dictionary<Point, Chunk>();
        for(var i = 0; i < keys.Count; i++)
        {
            PlaceStamp(keys[i], values[i]);
        }
        /*
        Data = new Dictionary<Point, DataType>();
        for (var i = 0; i < keys.Count; i++)
        {
            Data.Add(keys[i], values[i]);
        }*/
    }
    public Chunk KeyToChunk(Point chunkTile)
    {
        if (ChunkData.ContainsKey(chunkTile))
        {
            return ChunkData[chunkTile];
        }
        else
        {
            var chunk = new Chunk();
            ChunkData.Add(chunkTile, chunk);
            return chunk;

        }
    }
    public Point TileToChunkKey(Point tilePoint)
    {
        Point chunkTile = new Point(
            tilePoint.X / StampChunkingSystem.CHUNK_SIZE,
            tilePoint.Y / StampChunkingSystem.CHUNK_SIZE);
        return chunkTile;

    }
    public Chunk TileToChunk(Point tilePoint)
    {
        return KeyToChunk(TileToChunkKey(tilePoint));

    }
    public void KillStamp(Point start)
    {
        var chunk = TileToChunk(start);
        chunk.Kill(start);
        if (Main.netMode != NetmodeID.SinglePlayer)
            ChunkNetSend(TileToChunkKey(start));
    }

    public void PlaceStamp(Point start, DataType data)
    {
        var chunk = TileToChunk(start);
        chunk.Add(start, data);
        if (Main.netMode != NetmodeID.SinglePlayer)
            ChunkNetSend(TileToChunkKey(start));
                //  SendSync(-1, -1, start.X, start.Y, 1, 1);
    }




    public void ChunkNetSend(Point chunkTile)
    {
        var chunk = KeyToChunk(chunkTile);
        var packet = Stellamod.Instance.GetPacket();
        packet.Write((byte)MessageType.StampChunkSync);
        packet.Write(Type);
        ChunkNetWrite(packet, chunkTile, chunk);
        packet.Send(-1);
    }



    public void ChunkNetWrite(ModPacket packet, Point chunkTile, Chunk chunk)
    {
        packet.Write(chunkTile);
        packet.Write(chunk.stampData.Count);
        foreach (var sd in chunk.stampData)
        {
            packet.Write((ushort)sd.tilePoint.X);
            packet.Write((ushort)sd.tilePoint.Y);
            NetSend(packet, sd.data);
        }    
    }

    public void ChunkNetRead(BinaryReader reader, out Point chunkTile)
    {
        chunkTile = reader.ReadPoint();
        var chunk = KeyToChunk(chunkTile);
        chunk.stampData.Clear();
        var count = reader.ReadInt32();
        for(var c = 0; c < count; c++)
        {
            var tx = reader.ReadUInt16();
            var ty = reader.ReadUInt16();
            var tilePoint = new Point(tx, ty);
            var data = NetReceive(reader, tilePoint);
            chunk.Add(tilePoint, data);
        }
    }

    public void SendSync(int requester, int ignore, params Point[] chunksToSend)
    {
        foreach(var chunkTile in chunksToSend)
        {
            ChunkNetSend(chunkTile);
        }
    }
    

    public override void HandleRequestPacket(BinaryReader reader, int whoAmI)
    {
        List<Point> chunksToSend = new();
        foreach(var kvp in ChunkData)
        {
            if (kvp.Value.stampData.Count <= 0)
                continue;
            chunksToSend.Add(kvp.Key);
        }

        if (chunksToSend.Count > 0)
        {
            foreach( var chunkToSync in chunksToSend)
            {
                ChunkNetSend(chunkToSync);
            }
        }
    }

    public override void ReceiveSync(BinaryReader reader, int whoAmI)
    {
        /*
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
        */
        ChunkNetRead(reader, out Point chunkTile);
        if (Main.netMode == NetmodeID.Server)
        {
            // Forward the changes to the other clients
            ChunkNetSend(chunkTile);
        }
    }

    public abstract void NetSend(ModPacket writer, DataType data);
    public abstract DataType NetReceive(BinaryReader reader, Point tilePoint);
}