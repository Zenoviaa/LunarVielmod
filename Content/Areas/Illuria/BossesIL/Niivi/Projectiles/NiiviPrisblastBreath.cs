using Stellamod.Core;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi.Projectiles;

public class NiiviPrisblastBreath : ModProjectile,
    IDrawToRenderTarget
{
    Vector2 _hitPoint;
    ref float Timer => ref Projectile.ai[0];
    NPC Parent => Main.npc[(int)Projectile.ai[1]];
    public override string Texture => ModType.NoTexture;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 2560;
        Projectile.height = 16;
        Projectile.penetrate = -1;
        Projectile.light = 0.6f;
        Projectile.timeLeft = 240;
    }
    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
    {
        float collisionPoint = 0;
        var lineWidth = 80;
        Vector2 position = Projectile.Center + Projectile.velocity;
        Vector2 previousPosition = Projectile.Center;
        if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), position, previousPosition, lineWidth, ref collisionPoint))
            return true;
        return false;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        Projectile.Center = Parent.Center;
        _hitPoint = CollisionHelper.SolidTileRayCast(Projectile.Center, Projectile.velocity, 2400);
        if (!Parent.active)
            Projectile.Kill();
    }

    public override bool PreDraw(ref Color lightColor)
    {
        return false;
        //return base.PreDraw(ref lightColor);
    }
    public override void OnHitPlayer(Player target, Player.HurtInfo info)
    {
        base.OnHitPlayer(target, info);
    }

    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
    }
    Color GetTrailColor(float ratio)
    {
        return Color.White;
    }
    float GetTrailWidth(float ratio)
    {
        return MathHelper.SmoothStep(36, 128, ratio);
    }

    void DrawRainbowFlare(SpriteBatch spriteBatch, Vector2 sp)
    {

    }
    void DrawPixelatedBeam(GraphicsDevice gDevice)
    {
        var points = DrawUtilities.InterpolateBetweenPoints(Projectile.Center, _hitPoint, 128);
        var pass = AssetReferences.Assets.Effects.Niivi.NiiviSuperRay.CreatePrimitivesPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
        pass.Parameters.spriteSampler = new HlslSampler()
        {
            Texture = AssetReferences.Assets.LaserTextures.SuperPrismRay.Asset.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Apply();
        TrailDrawer.Draw(points, GetTrailColor, GetTrailWidth, pass.Shader);
    }

    public void DrawToRenderTargets()
    {
        PixelationManager.QueuePrimitivesDrawAction(DrawPixelatedBeam, DrawLayer.OverPlayers);
        PixelationManager.QueueSpritebatchDrawAction(DrawRainbowFlare, DrawLayer.OverPlayers);

    }
}
