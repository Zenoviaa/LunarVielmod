using Stellamod.Core.Particles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.Items;

public class IvythornBerry : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.IvythornBerry.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.useStyle = ItemUseStyleID.EatFood;
        Item.UseSound = SoundID.Item2;
        Item.useTurn = true;
        Item.useAnimation = (Item.useTime = 180);
        Item.maxStack = Item.CommonMaxStack;
        Item.consumable = true;
        Item.rare = ItemRarityID.Blue;
        Item.shoot = ModContent.ProjectileType<EatingIvythornBerry>();
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        position = player.Center;
        velocity = new Vector2(1, 0);
        return base.Shoot(player, source, position, velocity, type, damage, knockback);
    }
}

public class EatingIvythornBerry : ModProjectile
{
    float EatTime => 180;
    Player Owner => Main.player[Projectile.owner];
    ref float Timer => ref Projectile.ai[0];
    public override string Texture => ModType.NoTexture;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.timeLeft = 360;
        Projectile.tileCollide = false;
        Projectile.light = 0.4f;
        Projectile.penetrate = -1;
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if (Timer % 3 == 0)
        {
            var pos = Projectile.Center;
            var vel = new Vector2(0, -8);
            vel = vel.RotatedByRandom(0.8F);
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = vel,
                timeLeft = 120,
                color = Color.DarkRed.ToVector4(),
                innerColor = Color.DarkRed.ToVector4(),
                outerColor = Color.Black.ToVector4(),
                scale = new Vector2(0.4f)
            });
        }
        Owner.velocity.X *= 0.1f;
        Projectile.Center = Owner.Center;

        if (Timer >= EatTime)
        {
            Owner.Heal(10);
            Projectile.Kill();
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }
}
