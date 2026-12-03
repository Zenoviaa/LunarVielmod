using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static tModPorter.ProgressUpdate;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;

public class HarpisBowlingBall : ModProjectile
{
    Vector2 _startPoint;
    bool _playedSound = false;
    float _t;
    float _timer;
    float RotationSpeed => 0.24F;
    ref float ArcHeight => ref Projectile.ai[0];
    ref float Timer => ref Projectile.ai[1];
    ref float Speed => ref Projectile.ai[2];
    float NumSwarm => 32;
    float FeatherCount => 9;
    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisEgg.KEY;
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.Write(_t);
        writer.Write(_timer);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _t = reader.ReadSingle();
        _timer = reader.ReadSingle();
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 2;
        Projectile.SetTrailCacheLength(16);
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.timeLeft = 120;
        Projectile.light = 0.2f;
        Projectile.ignoreWater = true;
    }
    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override void AI()
    {
        base.AI();
        if(_t == 0)
        {
            _startPoint = Projectile.Center;
            _startPoint.Y -= 40;
        }
        _timer++;

        _t += MathHelper.Lerp(Speed * 0.5f, Speed, EasingFunction.InSine(_timer / 30f));
        var pos = HarpisCommon.GetArcPoint(_startPoint, Projectile.velocity, ArcHeight, _t);
        pos.Y -= MathHelper.Lerp(0, 128, EasingFunction.QuickOutSlowIn(_t / 0.2f));
        pos.Y -= 24;
        Projectile.Center = pos;

        if (!_playedSound && _t >= 0.2f)
        {
            HarpisCommon.PlayBowlingLandSound(Projectile.Center);
            _playedSound = true;
        }
        var dir = (Projectile.velocity.X < Projectile.Center.X) ? -1 : 1;
        Projectile.rotation += dir * RotationSpeed;
        Projectile.frame = 1;
        if(_t >= 1)
        {
            Projectile.Kill();
        }
    }
    public override bool PreDraw(ref Color lightColor)
    {
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.DarkOrange with { A = 0 }, Color.Transparent, 0.14f);
        var drawer = Projectile.Drawer;
        Main.spriteBatch.Draw(drawer);
        return false;
    }
    void BurstIntoBird()
    {
        SoundEngine.PlaySound(SoundID.DD2_WyvernHurt, Projectile.Center);
        for (var i = 0; i < 16; i++)
        {
            var pos = Projectile.Center + MRand.NextVector2Circular(64, 64);
            var vel = (pos - Projectile.Center) * 0.04f;
            HarpisCommon.MakeFeatherParticle(pos, vel);
        }

        HarpisCommon.PlayBirdSummonSound(Projectile.Center);

        if (this.OwnedByLocalClient())
        {
            var firer = ProjFirer.From<HarpisEggBird>(Projectile);
            firer.velocity = -Vector2.UnitY * 12;
            firer.velocity = firer.velocity.RotatedByRandom(1.5F);
            firer.New();
        }
    }
    void NineWayFeathers()
    {
        if (MultiplayerHelper.IsHost)
        {
            var speed = 8;
            var firer = ProjFirer.From<HarpisDeadlyFeather>(Projectile);
            firer.position.Y -= 24;
            for (var i = 0F; i < FeatherCount; i++)
            {
                var ratio = i / FeatherCount;
                firer.velocity = Vector2.UnitY.RotatedBy(MathHelper.TwoPi * ratio) * speed;

                firer.New();
            }

            firer = ProjFirer.From<HarpisEggBoom>(Projectile);
            firer.New();
        }
    }

    void MakeSwarm()
    {
        if (MultiplayerHelper.IsHost)
        {
            var p1 = HarpisCommon.GetArcPoint(_startPoint, Projectile.velocity, ArcHeight, 0.95F);
            var p2 = HarpisCommon.GetArcPoint(_startPoint, Projectile.velocity, ArcHeight, 1f);
            var dir = (p2 - p1);
            dir = dir.Resize(15);
            var firer = ProjFirer.From<HarpisEgg>(Projectile);
            firer.ai1 = 2;
            for (var n = 0F; n < NumSwarm; n++)
            {
                var vel = dir;
                vel.X *= MRand.NextFloat(-1.6f, 1.6f);
                firer.velocity = vel;
                firer.velocity.Y -= MRand.NextFloat(0f, 6F);
                firer.New();
            }
        }
    }

    void KillBall()
    {
        var t = ModContent.ProjectileType<HarpisBowlingAlley>();
        foreach(var proj in Main.ActiveProjectiles)
        {
            if(proj.type == t)
            {
                proj.ai[2] = 1;
            }
        }
    }
    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        BurstIntoBird();
        NineWayFeathers();
        KillBall();
        MakeSwarm();
        HarpisCommon.PlayBowlingHitSound(Projectile.Center);
        FXUtil.ShakeCamera(Projectile.Center, 1024, 24);
    }

}

public class HarpisBowlingAlley : ModProjectile
{
    float NumFeathers => 40;
    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisDeadlyFeather.KEY;
    ref float ArcHeight => ref Projectile.ai[0];
    ref float Timer => ref Projectile.ai[1];
    ref float NoBall => ref Projectile.ai[2];
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 2;
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.timeLeft = 240;
        Projectile.light = 0.2f;
        Projectile.ignoreWater = true;    
    }

    public override void AI()
    {
        base.AI();
        Timer++;
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        var drawer = Projectile.Drawer;
        var fadeOutEasing = EasingFunction.InOutSine((float)Projectile.timeLeft / 30F);
        for (var n = 0F; n < NumFeathers; n++)
        {
            var progress = n / NumFeathers;
            var t = Timer - n * 2;
            var tEasing = EasingFunction.InOutSine(t / 30F);
            tEasing *= fadeOutEasing;

            var pos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, progress);
            pos.Y += ExtraMath.Osc(-4f, 4f, 3, n);

            var nextPos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, progress + 0.01F);
            var rot = (nextPos - pos).ToRotation() + MathHelper.PiOver2;
            drawer.worldPosition = pos;
            drawer.rotation = rot + MathHelper.TwoPi * tEasing;
            drawer.scale = Vector2.Lerp(Vector2.Zero, Vector2.One, tEasing);
            Main.spriteBatch.Draw(drawer);
        }
        DrawEggAtEnd();
        return false;
        //return base.PreDraw(ref lightColor);
    }

    void DrawEggAtEnd()
    {
        if (NoBall == 1)
            return;
        var pos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, 1f);
        var drawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisEgg.Asset, pos);
        drawer.VerticalFrame(1, 2);
        drawer.CenterOrigin();
        drawer.rotation = ExtraMath.Osc(-0.1f, 0.1f, speed: 3);
        Main.spriteBatch.Draw(drawer);
    }
}
