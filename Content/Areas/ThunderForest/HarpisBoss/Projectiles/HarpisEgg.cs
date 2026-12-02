using Stellamod.Common;
using Stellamod.Common.Particles;
using Stellamod.Core.Pixelation;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
public class HarpisEggBoom : ModProjectile
{
    public override string Texture => ModType.NoTexture;
    ref float Timer => ref Projectile.ai[0];
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 164;
        Projectile.height = 164;
        Projectile.timeLeft = 36;
        Projectile.ignoreWater = true;
        Projectile.light = 0.4F;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if (Timer == 1)
        {
            var fx = FXUtil.GlowCircleBoom(Projectile.Center, Color.White, Color.SkyBlue, Color.DarkBlue, 20, 0.2f);
            fx.Scale *= 1.3f;
            var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, TriColorPalette.Moonly, new Vector2(4, 15));
            ParticleUtils.CreateSwirlingDustCircle(fac);
            for (var i = 0; i < 16; i++)
            {
                var pos = Projectile.Center + MRand.NextVector2Circular(64, 64);
                var vel = (pos - Projectile.Center).SafeNormalize(Vector2.Zero) * 6;
                HarpisCommon.MakeFeatherParticle(pos, vel);
            }
            HarpisCommon.PlayFeatherBoomSound(Projectile.Center);
        }
    }
}
public class HarpisEggBird : ModProjectile,
    IDrawToRenderTarget
{
    float AccelSpeed => 1;
    float ChaseSpeed => 16;
    float SqrExplodeDistance => 100 * 100;
    Player Target => Main.player[(int)Projectile.ai[0]];
    ref float Timer => ref Projectile.ai[1];
    ref float Explode => ref Projectile.ai[2];
    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisEggBird.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(8);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.penetrate = -1;
        Projectile.light = 0.5F;
        Projectile.tileCollide = false;
        Projectile.hostile = true;
        Projectile.timeLeft = 360;
        Projectile.ignoreWater = true;
    }
    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer % 15 == 0)
        {
            HarpisCommon.MakeFeatherParticle(Projectile.Center, MRand.NextVector2Circular(2, 2));
        }

        if (Timer < 60)
        {
            Projectile.velocity *= 0.96F;
            Projectile.rotation = Utils.AngleLerp(Projectile.rotation, Projectile.velocity.X * 0.05f, 0.1F);
        }
        else if (Explode == 0)
        {
            var velToTarget = (Target.Center - Projectile.Center);
            velToTarget = velToTarget.SafeNormalize(Vector2.Zero) * ChaseSpeed;
            Projectile.velocity = Projectile.velocity.MoveTowards(velToTarget, AccelSpeed);
            Projectile.rotation = Utils.AngleLerp(Projectile.rotation, Projectile.velocity.X * 0.05f, 0.1F);


            var sqrDistToTarget = Vector2.DistanceSquared(Projectile.Center, Target.Center);
            if (sqrDistToTarget < SqrExplodeDistance)
            {
                Explode = 1;
            }
        }
        else
        {
            Explode++;
            if (Explode >= 60)
            {
                if (this.OwnedByLocalClient())
                {
                    var proj = ProjFirer.From<HarpisEggBoom>(Projectile);
                    proj.New();
                }
                Projectile.Kill();
            }
        }
        DrawHelper.AnimateTopToBottom(Projectile, 5);
    }


    public override bool PreDraw(ref Color lightColor)
    {
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.White, Color.Transparent, 0.2f);
        var drawer = Projectile.Drawer;
        Main.spriteBatch.Draw(drawer);
        return false;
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

public class HarpisEgg : ModProjectile,
    IDrawToRenderTarget
{
    float SpinSpeed => 0.06F;
    float Gravity => 0.07F;
    ref float Timer => ref Projectile.ai[0];
    bool IsFake
    {
        get => Projectile.ai[1] == 1;
        set => Projectile.ai[1] = value ? 1 : 0;
    }
    int Frame
    {
        get => (int)Projectile.ai[2];
        set => Projectile.ai[2] = value;
    }

    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisEgg.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 4;
        Projectile.SetTrailCacheLength(8);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.penetrate = -1;
        Projectile.light = 0.5F;
        Projectile.tileCollide = false;
        Projectile.hostile = true;
        Projectile.timeLeft = 180;
        Projectile.ignoreWater = true;
    }

    bool IsCollidingWithAnyFriendlyProjectile()
    {
        var myRect = Projectile.getRect();
        foreach (var proj in Main.ActiveProjectiles)
        {
            if (!proj.friendly)
                continue;
            if (proj.type == Type)
                continue;
            if (proj.Colliding(proj.getRect(), myRect))
                return true;
        }
        return false;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if (Timer == 1 && this.OwnedByLocalClient())
        {
            if (IsFake)
            {
                Frame = 3;
            }
            else
            {
                Frame = Main.rand.Next(3);
            }
            Projectile.netUpdate = true;
        }
        Projectile.frame = Frame;
        if (MRand.NextBool(32))
        {
            HarpisCommon.MakeEggParticle(Projectile.Center + MRand.NextVector2Circular(32, 32), -Projectile.velocity.SafeNormalize(Vector2.Zero));
        }
        if (IsFake && IsCollidingWithAnyFriendlyProjectile())
        {
            BurstIntoBirds();
        }
        var spinDirection = MathF.Abs(Projectile.velocity.X);
        Projectile.rotation += spinDirection * SpinSpeed;
        Projectile.velocity.Y += Gravity;
    }

    void BurstIntoBirds()
    {
        HarpisCommon.PlayBirdSummonSound(Projectile.Center);
        HarpisCommon.MakeBirds(Projectile.Center, 3);
        Projectile.Kill();
    }

    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        HarpisCommon.PlayEggBreakSound(Projectile.Center);
        for (var i = 0; i < 4; i++)
        {
            var pos = Projectile.Center + MRand.NextVector2Circular(64, 64);
            var vel = (pos - Projectile.Center);
            vel = vel.SafeNormalize(Vector2.Zero) * MRand.NextFloat(4F, 12f);
            HarpisCommon.MakeEggShellParticle(pos, vel, IsFake);
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.White, Color.Transparent, 0.2f);
        var drawer = Projectile.Drawer;
        Main.spriteBatch.Draw(drawer);
        return false;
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
