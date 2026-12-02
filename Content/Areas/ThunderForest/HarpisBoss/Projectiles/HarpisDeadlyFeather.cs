using Stellamod.Core.Pixelation;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
public class HarpisDeadlyFeatherLodged : ModProjectile
{
    ref float Timer => ref Projectile.ai[0];
    int Frame => (int)Projectile.ai[1];
    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisDeadlyFeather.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 2;
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = Projectile.height = 32;
        Projectile.hostile = false;
        Projectile.timeLeft = 200;
        Projectile.light = 0.5F;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;
        Projectile.light = 0.05F;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer == 1)
        {
            HarpisCommon.MakeFeatherLodgeEffect(Projectile.Center, Projectile.velocity);
            HarpisCommon.PlayFeatherLodgeSound(Projectile.Center);
        }
        Projectile.frame = Frame;
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        Projectile.rotation += MathF.Sin(Timer * 0.4f) * 0.25f * MathHelper.Lerp(1f, 0f, EasingFunction.InOutSine(Timer / 60F));
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        var drawer = Projectile.Drawer;

        var outAlpha = EasingFunction.InOutSine((float)Projectile.timeLeft / 100F);
        drawer.color *= outAlpha;
        Main.spriteBatch.Draw(drawer);
        return false;
    }
}

public class HarpisDeadlyFeather : ModProjectile, 
    IDrawToRenderTarget
{
    ref float Timer => ref Projectile.ai[0];

    int Frame => (int)Projectile.ai[1];
    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisDeadlyFeather.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(16);
        Main.projFrames[Type] = 2;
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = Projectile.height = 16;
        Projectile.hostile = true;
        Projectile.timeLeft = 120;
        Projectile.light = 0.5F;
        Projectile.ignoreWater = true;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer == 1 && this.OwnedByLocalClient())
        {
            Projectile.ai[1] = MRand.Next(0, Main.projFrames[Type]);
            Projectile.netUpdate = true;
        }
        Projectile.frame = Frame;
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        if(Projectile.velocity.Length() < 16)
            Projectile.velocity *= 1.1f;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.SkyBlue, Color.Transparent, 0.2f);
        var drawer = Projectile.Drawer;
        Main.spriteBatch.Draw(drawer);
        return false;
    }

    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        HarpisCommon.MakeFeatherDeathEffect(Projectile.Center, Projectile.velocity);
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        if (this.OwnedByLocalClient())
        {
            var firer = ProjFirer.From<HarpisDeadlyFeatherLodged>(Projectile);
            firer.ai1 = Frame;
            firer.position = Projectile.position + oldVelocity * 2;
            firer.velocity = oldVelocity;
            firer.New();
        }
        return base.OnTileCollide(oldVelocity);
    }

    public void DrawToRenderTargets()
    {
        void DrawOutline(SpriteBatch sb)
        {
            var drawer = Projectile.Drawer;
            drawer.color = Color.Red;
            Main.spriteBatch.Draw(drawer);
        }
        OutlineRenderer.Queue(DrawOutline);
    }
}
