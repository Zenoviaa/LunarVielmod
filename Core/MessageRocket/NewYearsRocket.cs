using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.MessageRocket;


public class NewYearsRocket : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Fun.NewYearsRocket.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.CommonMaxStack = 1;
        Item.damage = 19;
        Item.knockBack = 2;
        Item.DamageType = DamageClass.Generic;
        Item.useTime = Item.useAnimation = 32;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.shoot = ModContent.ProjectileType<MessageRocket>();
    }

    public override bool AltFunctionUse(Player player)
    {
        return true;
    }
    public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
    {
        base.ModifyShootStats(player, ref position, ref velocity, ref type, ref damage, ref knockback);
        position = player.Bottom;
        position.Y -= 16;
        velocity = new Vector2(0, -1);
    }
    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        return base.Shoot(player, source, position, velocity, type, damage, knockback);
    }

    public override void NetReceive(BinaryReader reader)
    {
        base.NetReceive(reader);
    }
    public override void NetSend(BinaryWriter writer)
    {
        base.NetSend(writer);
    }
    public override void LoadData(TagCompound tag)
    {
        base.LoadData(tag);
    }
    public override void SaveData(TagCompound tag)
    {
        base.SaveData(tag);
    }
}
