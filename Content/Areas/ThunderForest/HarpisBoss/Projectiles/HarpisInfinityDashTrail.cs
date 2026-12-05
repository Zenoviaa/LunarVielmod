using Stellamod.Assets;
using Stellamod.Common;
using Stellamod.Common.Shaders;
using Stellamod.Common.Pixelation;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;

public class HarpisInfinityDashTrail : ModProjectile, IDrawToRenderTarget
{
    float Alpha => EasingFunction.InOutSine((float)Projectile.timeLeft / 20F);
    ref float Timer => ref Projectile.ai[0];
    NPC Parent => Main.npc[(int)Projectile.ai[1]];
    ref float TimeLeft => ref Projectile.ai[2];
    public override string Texture => ModType.NoTexture;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(64);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.tileCollide = false;
        Projectile.light = 0.6f;
        Projectile.ignoreWater = true;
        Projectile.hostile = true;
        Projectile.timeLeft = 60;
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
        float baseWidth = 36;
        return MathHelper.SmoothStep(baseWidth, 16, completionRatio);
    }

    Color White(float completionRatio) => Color.Lerp(Color.Transparent, Color.White, EasingFunction.OutExpo(completionRatio / 0.3f));
    public Color ColorFunction(float completionRatio)
    {
        var c = Color.Lerp(White(completionRatio), Color.Transparent, completionRatio) * Alpha * 0.7f;

        return c;
    }

    private void DrawPixelTrail(GraphicsDevice graphicsDevice)
    {
        var shader = BasicLaserAlphaShader.Instance;
        float alpha = MathHelper.Lerp(0.15F, 0f, EasingFunction.InOutSine((float)Projectile.timeLeft / 60f));
        shader.InnerColor = Color.Lerp(Color.LightGray, Color.Black, alpha);
        shader.OuterColor = Color.Lerp(Color.DarkGray, Color.Black, alpha);
        shader.LaserTexture = AssetReferences.Assets.LaserTextures.Aura.Asset;
        TrailDrawer.Draw(Main.spriteBatch, Projectile.oldPos, ColorFunction, WidthFunction, shader, Projectile.Size * 0.5f);
    }

    private Color DashTrailColorFunction(float completionRatio)
    {
        return Color.Lerp(White(completionRatio), Color.Transparent, completionRatio) * Alpha;
    }

    private float DashTrailWidthFunction(float completionRatio)
    {
        return MathHelper.SmoothStep(32, 16, completionRatio);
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
        PixelationManager.QueuePrimitivesDrawAction(DrawPixelTrail, DrawLayer.OverNPCsAdditive);
    }
}
