using Stellamod.Content.Areas.Tundra.Abyss;
using Stellamod.Core.ZTileSystem;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.DeepBackgroundSystem;

public static class DeepCaveBackgroundExtension
{
    extension(Tile tile)
    {
        public BackgroundType DeepCaveWallType
        {
            get => (BackgroundType)tile.Get<DeepCaveTileData>().DeepCaveWallType;
            set => tile.Get<DeepCaveTileData>().DeepCaveWallType = (byte)value;
        }
    }
}

struct DeepCaveTileData : ITileData
{
    public byte DeepCaveWallType;
}

class DeepCaveTileDataRequestPlayer : ModPlayer
{
    public override void OnEnterWorld()
    {
        base.OnEnterWorld();;
        if (Main.netMode == NetmodeID.SinglePlayer)
            return;
        if (Main.netMode == NetmodeID.Server)
            return;
        DeepCaveTileDataSystem.RequestAllData();
    }
}

class DeepCaveTileDataSystem : ModSystem
{
    bool _failedLoad;
    const string KEY = "DeepCaveTileData";

    public override void Load()
    {
        base.Load();
        On_NetMessage.SendData += SendTileData;
    }



    private void SendTileData(On_NetMessage.orig_SendData orig, int msgType, int remoteClient, int ignoreClient, NetworkText text, int number, float number2, float number3, float number4, int number5, int number6, int number7)
    {
        orig(msgType, remoteClient, ignoreClient, text, number, number2, number3, number4, number5, number6, number7);
       //20 is tile data iirc

        if(msgType == 20)
        {
            var x = (int)number;
            var y = (int)number2;
            var width = (int)number3;
            var height = (int)number4;
            var rect = new Rectangle(x, y, width, height);
            SendDeepCaveSync(remoteClient, ignoreClient, rect);
        }
    }

    //Seeing how to mess with tile daat
    //REference: https://github.com/ProjectStarlight/StarlightRiver/blob/master/Core/Systems/AuroraWaterSystem/AuroraWaterSystem.cs
    public override unsafe void SaveWorldData(TagCompound tag)
    {
        if (_failedLoad)
        {
            Mod.Logger.Info("Did not save deep cave data as it previously failed to load.");
            _failedLoad = false;
            return;
        }

        DeepCaveTileData[] myData = Main.tile.GetData<DeepCaveTileData>();
        byte[] data = new byte[myData.Length];

        fixed (DeepCaveTileData* ptr = myData)
        {
            byte* bytePtr = (byte*)ptr;
            var span = new Span<byte>(bytePtr, myData.Length);
            var target = new Span<byte>(data);
            span.CopyTo(target);
        }

        tag.Add(KEY, data);
    }

    public override unsafe void LoadWorldData(TagCompound tag)
    {
        DeepCaveTileData[] targetData = Main.tile.GetData<DeepCaveTileData>();
        byte[] data = tag.GetByteArray(KEY);

        if (targetData.Length != data.Length)
        {
            Mod.Logger.Error($"Failed to load deep cave raw data, saved data was of incorrect size. Loaded data was {data.Length}, expected {targetData.Length}. Deep cave data will not be loaded.");
            _failedLoad = true;
            return;
        }

        fixed (DeepCaveTileData* ptr = targetData)
        {
            byte* bytePtr = (byte*)ptr;
            var span = new Span<byte>(bytePtr, targetData.Length);
            var target = new Span<byte>(data);
            target.CopyTo(span);
        }
    }
    public static void SendDeepCaveSync(int requester, int ignore, Rectangle areaToSend)
    {
        if (Main.netMode == NetmodeID.SinglePlayer)
            return;

        var packet = Stellamod.Instance.GetPacket();
        packet.Write((byte)MessageType.DeepCaveSync);
        packet.Write(areaToSend);
        
        for(var x = areaToSend.Left; x < areaToSend.Right; x++)
        {
            for(var y = areaToSend.Top; y < areaToSend.Bottom; y++)
            {
                var p = new Point(x, y);
                var tile = Main.tile[p];
                packet.Write((byte)tile.DeepCaveWallType);
            }
        }
        
        packet.Send(-1);
    }

    public static void RequestAllData()
    {
        int sections = 32;
        int sectionsX = Main.maxTilesX / sections;
        int sectionsY = Main.maxTilesY / sections;
        for (int x = 0; x < sections; x++)
        {
            for (int y = 0; y < sections; y++)
            {
                var rect = new Rectangle(sectionsX * x, sectionsY * y, sectionsX, sectionsY);
                var packet = Stellamod.Instance.GetPacket();
                packet.Write((byte)MessageType.RequestDeepCaveData);
                packet.Write(rect);
                packet.Send(-1);
            }
        }
    }

    public static void HandleRequestPacket(BinaryReader reader, int whoAmI)
    {
        var rect = reader.ReadRectangle();
        SendDeepCaveSync(whoAmI, -1, rect);
    }

    public static void ReceiveDeepCaveSync(BinaryReader reader, int whoAmI)
    {
        var area = reader.ReadRectangle();
        for (var x = area.Left; x < area.Right; x++)
        {
            for (var y = area.Top; y < area.Bottom; y++)
            {
                var p = new Point(x, y);
                var tile = Main.tile[p];
                byte wallType = reader.ReadByte();
                tile.DeepCaveWallType = (BackgroundType)wallType;
                //  packet.Write((byte)tile.DeepCaveWallType);
            }
        }
        if(Main.netMode == NetmodeID.Server)
        {
            SendDeepCaveSync(-1, -1, area);
        }
    }
}