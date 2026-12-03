using Stellamod.Assets;
using Stellamod.Common;
using Stellamod.Common.Shaders;
using Stellamod.Core.Pixelation;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;

public class HarpisInfinityDashTrail : ModProjectile, IDrawToRenderTarget
{
    float Alpha => EasingFunction.InOutSine((float)Projectile.timeLeft / 240F);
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
        Projectile.timeLeft = 240;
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

    public float WidthFunction(float completionRatio)
    {
        float baseWidth = 32;
        return MathHelper.SmoothStep(baseWidth, baseWidth, completionRatio);
    }

    public Color ColorFunction(float completionRatio)
    {
        return Color.Lerp(Color.White, Color.Transparent, MathHelper.SmoothStep(0f, 1f, completionRatio)) * EasingFunction.QuadraticBump(completionRatio);
    }

    private void DrawPixelTrail(GraphicsDevice graphicsDevice)
    {
        var shader = RichLaserShader.Instance;
        float alpha = MathHelper.Lerp(1f, 0f, EasingFunction.InOutSine((float)Projectile.timeLeft / 60f));
        shader.LaserColor = Color.Lerp(Color.White, Color.Black, alpha);
        shader.InnerColor = Color.Lerp(Color.LightGray, Color.Black, alpha);
        shader.OuterColor = Color.Lerp(Color.DarkGray, Color.Black, alpha);
        shader.LaserTexture = TrailRegistry.Dashtrail;
        TrailDrawer.Draw(Main.spriteBatch, Projectile.oldPos, ColorFunction, WidthFunction, shader, Projectile.Size * 0.5f);
    }

    private Color DashTrailColorFunction(float completionRatio)
    {
        return Color.Lerp(Color.White, Color.Transparent, completionRatio) * Alpha;
    }

    private float DashTrailWidthFunction(float completionRatio)
    {
        return MathHelper.SmoothStep(64, 64, completionRatio);
    }

    void DrawTrail(GraphicsDevice gDevice)
    {
        BasicLaserShader laserShader = BasicLaserShader.Instance;
        laserShader.LaserTexture = AssetManager.LaserTextures.SplittingTrail;
        laserShader.InnerColor = Color.White;
        laserShader.OuterColor = Color.DarkGray;
        TrailDrawer.Draw(Projectile.oldPos, DashTrailColorFunction, DashTrailWidthFunction, laserShader, Projectile.Size * 0.5f);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }
    public void DrawToRenderTargets()
    {
        PixelationManager.QueuePrimitivesDrawAction(DrawTrail, DrawLayer.OverNPCs);
        PixelationManager.QueuePrimitivesDrawAction(DrawPixelTrail, DrawLayer.OverNPCs);
    }
}
