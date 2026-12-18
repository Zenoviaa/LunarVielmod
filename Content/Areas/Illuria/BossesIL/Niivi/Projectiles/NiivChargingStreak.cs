using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using System.IO;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi.Projectiles;

public class NiivChargingStreak : ModProjectile,
    IDrawToRenderTarget
{
    float _deathTimer;
    ref float Timer => ref Projectile.ai[0];
    Vector2 TargetPosition
    {
        get => new Vector2(Projectile.ai[1], Projectile.ai[2]);
        set
        {
            Projectile.ai[1] = value.X;
            Projectile.ai[2] = value.Y;
        }
    }
    float DeathTime => 30f;
    public override void SetStaticDefaults()
    {
        Projectile.SetTrailCacheLength(64);
    }

    public override string Texture => ModType.NoTexture;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.light = 0.4f;
        Projectile.timeLeft = 600;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.extraUpdates = 1;
    }
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.Write(_deathTimer);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _deathTimer = reader.ReadSingle();
    }

    public override void AI()
    {
        base.AI();
        //Basically it should slowly speed up to the velocity
        Timer++;

        //velocity based prob works best here?
        var targetVelocity = TargetPosition - Projectile.Center;
        var maxMoveAmount = MathHelper.Lerp(1f, 25f, EasingFunction.InOutSine(Timer / 60F));
        Projectile.velocity = Projectile.velocity.MoveTowards(targetVelocity, 1);

        var distance = Vector2.Distance(Projectile.Center, TargetPosition);
        if (distance <= 30 && Timer > 15)
        {
            _deathTimer++;
            if (_deathTimer >= DeathTime)
            {
                Projectile.Kill();
            }
        }
    }

    Color GetTrailColor(float ratio)
    {
        return Color.Lerp(Color.Transparent, Color.White, EasingFunction.QuadraticBump(ratio));
    }

    float GetTrailWidth(float ratio)
    {
        var width = MathHelper.SmoothStep(0, 24, EasingFunction.QuadraticBump(ratio));
        var inSine = EasingFunction.InOutSine(Timer / 15f);
        var outSine = MathHelper.Lerp(1f, 0f, EasingFunction.InOutSine(_deathTimer / 15f));
        return width * inSine * outSine;
    }

    void DrawChargingStreak(GraphicsDevice gDevice)
    {
        var windLineShader = BasicLaserAlphaShader.Instance;
        windLineShader.LaserTexture = AssetReferences.Assets.LaserTextures.Line.Asset;
        windLineShader.Time = 0;
        windLineShader.ApplyPasses();
        TrailDrawer.Draw(Projectile.oldPos, GetTrailColor, GetTrailWidth, windLineShader, Projectile.Size * 0.5f);
    }

    public void DrawToRenderTargets()
    {
        PixelationManager.QueuePrimitivesDrawAction(DrawChargingStreak, DrawLayer.OverNPCs);
    }
}
