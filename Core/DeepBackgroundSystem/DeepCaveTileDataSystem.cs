using System;
using Terraria;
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


class DeepCaveTileDataSystem : ModSystem
{
    bool _failedLoad;
    const string KEY = "DeepCaveTileData";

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
}