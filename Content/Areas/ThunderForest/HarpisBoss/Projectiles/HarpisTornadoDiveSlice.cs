using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;

public class HarpisTornadoDiveSlice : ModProjectile
{
    ref float Timer => ref Projectile.ai[0];
    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisDeadlyWindSlice.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 96;
        Projectile.height = 96;
        Projectile.hostile = true;
        Projectile.timeLeft = 100;
        Projectile.light = 0.5F;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer % 6 == 0)
        {
            HarpisCommon.MakeWindSliceParticle(
                Projectile.Center + MRand.NextVector2Circular(64, 64), 
                MRand.NextVector2Circular(1, 1));
        }
        Projectile.rotation = Projectile.velocity.ToRotation();
    }

    public override bool PreDraw(ref Color lightColor)
    {
        var drawer = Projectile.Drawer;
        var outAlpha = EasingFunction.InOutSine((float)Projectile.timeLeft / 100F);
        drawer.color *= outAlpha;
        Main.spriteBatch.Draw(drawer);
        return false;
    }

    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
    }
}
