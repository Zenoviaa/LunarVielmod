using System.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.StampSystem;

public abstract class BaseStampSystem : ModType
{
    public int Type {  get; set; }

    protected sealed override void Register()
    {
        ModTypeLookup<BaseStampSystem>.Register(this);
    }
    public sealed override void SetupContent()
    {
        base.SetupContent();
        SetStaticDefaults();
    }

    /// <summary>
    /// Called once when the mod loads the type for the stamp system, initialize singletons and statics here
    /// </summary>
    public abstract void Init();

    /// <summary>
    /// Called once the system enters the world to reset everything
    /// </summary>
    public abstract void ClearWorld();

    public abstract void SaveWorldData(TagCompound tag);
    public abstract void LoadWorldData(TagCompound tag);

    public abstract void ReceiveSync(BinaryReader reader, int whoAmI);
    public abstract void HandleRequestPacket(BinaryReader reader, int whoAmI);

    public abstract void SerializeToStructure(Point bottomLeft, Point topRight, TagCompound root);
    public abstract void DeserializeFromStructure(Point bottomLeft, TagCompound root);
}
