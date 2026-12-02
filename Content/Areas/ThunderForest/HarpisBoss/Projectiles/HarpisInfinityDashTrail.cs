using Stellamod.Common;
using Stellamod.Core.Pixelation;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;

public class HarpisInfinityDashTrail : ModProjectile, IDrawToRenderTarget
{
    ref float Timer => ref Projectile.ai[0];
    NPC Parent => Main.npc[(int)Projectile.ai[1]];
    public override string Texture => ModType.NoTexture;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(64);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 64;
        Projectile.height = 64;
        Projectile.tileCollide = false;
        Projectile.light = 0.6f;
        Projectile.ignoreWater = true;
        Projectile.timeLeft = 120;
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }
    public override void AI()
    {
        base.AI();
        Timer++;
        Projectile.Center = Parent.Center;
    }
    void DrawTrail(GraphicsDevice gDevice)
    {

    }
    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }
    public void DrawToRenderTargets()
    {
        PixelationManager.QueuePrimitivesDrawAction(DrawTrail, DrawLayer.BehindTilesBehindNpcs);
    }
}
