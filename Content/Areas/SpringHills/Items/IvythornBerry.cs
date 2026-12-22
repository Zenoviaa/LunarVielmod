using Stellamod.Core.Particles;
using Terraria;
using Terraria.Audio;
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
        Item.noUseGraphic = true;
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
    ref float TargetScale => ref Projectile.ai[1];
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
            var vel = new Vector2(0, 2);
            vel = vel.RotatedByRandom(0.8F);
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = vel,
                timeLeft = 120,
                color = Color.DarkRed.ToVector4(),
                innerColor = Color.DarkRed.ToVector4(),
                outerColor = Color.Black.ToVector4(),
                scale = new Vector2(1f)
            });
        }
        Owner.velocity.X *= 0.1f;
        var startPos = Owner.Center;
        var start = startPos + new Vector2(Owner.direction * 32, 0);
        var end = startPos + new Vector2(Owner.direction * 16, 0);

        var progress = Timer / EatTime;
        var posToMoveTo = Vector2.Lerp(start, end, progress);
        posToMoveTo.Y -= 4;
        posToMoveTo.Y -= ExtraMath.Osc(-4f, 4f, 10);
        Projectile.Center = posToMoveTo;
        float rotation = Projectile.rotation;

        if(Timer < 60)
        {
            TargetScale = 1f;
        } else if (Timer < 120)
        {
            TargetScale = 0.75f;
        }
        else
        {
            TargetScale = 0.25f;
        }
        if(Timer == 60 || Timer == 120)
        {
            var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, TriColorPalette.Bloody, new Vector2(3, 10));
            fac.scaleRange *= 0.6f;
            ParticleUtils.CreateSwirlingDustCircle(fac);
            var eastSound = SoundID.Item2;
            SoundEngine.PlaySound(eastSound, Projectile.position);
        }

        Projectile.scale = MathHelper.Lerp(Projectile.scale, TargetScale, 0.1f);

        //  Owner.GetModPlayer<SwingPlayerV2>().isSwinging = true;
        var rot = (posToMoveTo - Owner.Center).ToRotation();
        Projectile.rotation = rot;
        Owner.itemRotation = rotation * Owner.direction;
        Owner.itemTime = 2;
        Owner.itemAnimation = 2;
        // Set composite arm allows you to set the rotation of the arm and stretch of the front and back arms independently
        Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, rot - MathHelper.ToRadians(90));// set arm position (90 degree offset since arm starts lowered)
        Owner.heldProj = Projectile.whoAmI;
        //Projectile.Center = Owner.Center;

        if (Timer >= EatTime)
        {
            Owner.Heal(10);
            Projectile.Kill();
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        var tex = AssetReferences.Assets.Textures.SpringHills.Items.IvythornBerry.Asset;
        var drawer = SpritebatchDrawer.FromTextureGetLightingColor(tex, Projectile.Center);
        drawer.rotation = Projectile.rotation;
        if(Owner.direction == -1)
        {
            drawer.rotation += MathHelper.Pi;
        }
        drawer.scale = new Vector2(Projectile.scale);
        Main.spriteBatch.Draw(drawer);
        return false;
    }
}
