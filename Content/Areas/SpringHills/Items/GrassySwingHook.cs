using Stellamod.Core.Bases;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.Items;

public class GrassySwingHookLine : GrappleLine
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.GrassySwingHook_Line.KEY;
}

public class GrassySwingHook : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.GrassySwingHook_NoHook.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToGrapple(grappleTileDistance: 24);
        Item.damage = 16;
        Item.DamageType = DamageClass.Ranged;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useTime = Item.useAnimation = 36;
        Item.shoot = ModContent.ProjectileType<GrassySwingHookLine>();
        Item.shootSpeed = 20;
        Item.autoReuse = false;
    }
    public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
    {
        Texture2D texture = AssetReferences.Assets.Textures.SpringHills.Items.GrassySwingHook.Asset.Value;
        spriteBatch.Draw(texture, position, null, Color.White, 0, texture.Size() / 2f, scale, SpriteEffects.None, 0);
        return false;
    }
}