using Stubble.Core.Classes;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.StampSystem;



public class StampManager : ModSystem
{
    public static BaseStampSystem[] StampSystems;
    public override void Unload()
    {
        base.Unload();
        StampSystems = null;
    }

    public override void PostSetupContent()
    {
        base.PostSetupContent();
        //Initialize singletons and types
        //I'm pretty sure that type initialization will be the same regardless of platform
        //So we can send the type over the network
        var stampSystems = new List<BaseStampSystem>();
        var instances = ModContent.GetContent<BaseStampSystem>();
        var i = 0;
        foreach (var instance in instances)
        {
            instance.Type = i;
            instance.Init();
            stampSystems.Add(instance);
            i++;
        }
        StampSystems = stampSystems.ToArray();
    }
    public override void ClearWorld()
    {
        base.ClearWorld();
        for (var i = 0; i < StampSystems.Length; i++)
        {
            var stampSystem = StampSystems[i];
            stampSystem.ClearWorld();
        }
    }
    public override void SaveWorldData(TagCompound tag)
    {
        base.SaveWorldData(tag);
        for (var i = 0; i < StampSystems.Length; i++)
        {
            var stampSystem = StampSystems[i];
            stampSystem.SaveWorldData(tag);
        }
    }
    public override void LoadWorldData(TagCompound tag)
    {
        base.LoadWorldData(tag);
        for (var i = 0; i < StampSystems.Length; i++)
        {
            var stampSystem = StampSystems[i];
            stampSystem.LoadWorldData(tag);
        }
    }

    public static void RequestStampDataFromNetwork()
    {
        for (var i = 0; i < StampSystems.Length; i++)
        {
            var stampSystem = StampSystems[i];
            ModPacket packet = Stellamod.Instance.GetPacket(capacity: 32);
            packet.Write((byte)MessageType.RequestStampData);
            packet.Write(stampSystem.Type);
            packet.Send();
        }
    }

    public static void SerializeToStructure(Point bottomLeft, Point topRight, TagCompound root)
    {
        for (var i = 0; i < StampSystems.Length; i++)
        {
            StampSystems[i].SerializeToStructure(bottomLeft, topRight, root);

        }
    }
    public static void DeserializeFromStructure(TagCompound root, Point bottomLeft)
    {
        for (var i = 0; i < StampSystems.Length; i++)
        {
            StampSystems[i].DeserializeFromStructure(bottomLeft, root);

        }
    }
    public static void HandleRequestPacket(BinaryReader reader, int whoAmI)
    {
        int type = reader.ReadInt32();
        var stampSystem = StampSystems[type];
        stampSystem.HandleRequestPacket(reader, whoAmI);
    }

    public static void ReceiveSync(BinaryReader reader, int whoAmI)
    {
        int type = reader.ReadInt32();
        var stampSystem = StampSystems[type];
        stampSystem.ReceiveSync(reader, whoAmI);
    }


}

public class StampPlayer : ModPlayer
{
    public override void OnEnterWorld()
    {
        base.OnEnterWorld();
        if (Main.netMode == NetmodeID.SinglePlayer)
            return;
        if (Main.netMode == NetmodeID.Server)
            return;

        //Request 
        StampManager.RequestStampDataFromNetwork();
        // SpringVineRenderer.RequestSpringVineData();
    }
}
